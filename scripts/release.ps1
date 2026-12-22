[CmdletBinding(DefaultParameterSetName = 'Build')]
param(
    [Parameter(Mandatory, ParameterSetName = 'Validate')]
    [string]$ArtifactDirectory,
    [string]$ReleaseTag,
    [switch]$CheckRemote,
    [string]$Remote = 'origin',
    [string]$ReleaseBranch = 'master',
    [Parameter(ParameterSetName = 'Build')]
    [string]$DependencySource = 'https://api.nuget.org/v3/index.json'
)

$ErrorActionPreference = 'Stop'

function Invoke-DotNet {
    & dotnet @args | Out-Host
    if ($LASTEXITCODE -ne 0) { throw "dotnet failed ($LASTEXITCODE): $args" }
}

function Get-ProjectEvaluation($Project, $Framework) {
    $arguments = @(
        'msbuild', $Project, '-nologo', '-p:Configuration=Release',
        '-getProperty:IsPackable,PackageId,PackageVersion,TargetFramework,TargetFrameworks,TargetPlatformIdentifier,TargetPlatformVersion',
        '-getItem:PackageReference,PackageVersion,ProjectReference'
    )
    if ($Framework) { $arguments += "-p:TargetFramework=$Framework" }
    $output = & dotnet @arguments
    if ($LASTEXITCODE -ne 0) { throw "Cannot evaluate $Project" }
    ($output -join "`n") | ConvertFrom-Json
}

function Get-PackageCatalog($Version) {
    $projects = & dotnet sln Substrate.sln list
    if ($LASTEXITCODE -ne 0) { throw 'Cannot enumerate projects in Substrate.sln.' }
    $packages = @{}
    $byPath = @{}
    foreach ($project in $projects | Where-Object { $_ -match '\.(cs|fs|vb)proj\s*$' }) {
        $path = (Resolve-Path -LiteralPath $project.Trim()).Path
        $evaluation = Get-ProjectEvaluation $path
        $properties = $evaluation.Properties
        if ($properties.IsPackable -ne 'true') { continue }
        $id = $properties.PackageId
        if (!$id -or $properties.PackageVersion -cne $Version -or $packages.ContainsKey($id)) {
            throw "Invalid or duplicate package for $project. Expected central version $Version."
        }
        $targets = @($evaluation)
        if ($properties.TargetFrameworks) {
            $targets = @($properties.TargetFrameworks.Split(';') | ForEach-Object { Get-ProjectEvaluation $path $_ })
        }
        $packages[$id] = @{ Targets = $targets; Dependencies = @{} }
        $byPath[$path] = $id
    }
    $expected = @('Substrate.Core', 'Substrate.DependencyInjection', 'Substrate.DeveloperTools', 'Substrate.Logging', 'Substrate.PresentationFramework')
    if ($packages.Count -ne $expected.Count -or ($expected | Where-Object { $packages.Keys -cnotcontains $_ })) {
        throw "Unexpected packable projects. Expected $expected. Found $($packages.Keys)."
    }

    foreach ($package in $packages.Values) {
        foreach ($target in $package.Targets) {
            $tfm = $target.Properties.TargetFramework
            $platform = $target.Properties.TargetPlatformIdentifier
            if ($platform -and $tfm.EndsWith("-$platform", [StringComparison]::OrdinalIgnoreCase)) {
                $tfm += $target.Properties.TargetPlatformVersion
            }
            $dependencies = @{}
            foreach ($reference in $target.Items.ProjectReference | Where-Object { $_.PrivateAssets -ne 'all' }) {
                $id = $byPath[$reference.FullPath]
                if (!$id) { throw "Packable project references an unpackaged project: $($reference.FullPath)" }
                $dependencies.Add($id, $Version)
            }
            $central = @{}
            foreach ($entry in $target.Items.PackageVersion) { $central[$entry.Identity] = $entry.Version }
            foreach ($reference in $target.Items.PackageReference | Where-Object { $_.PrivateAssets -ne 'all' -and $_.IsImplicitlyDefined -ne 'true' }) {
                $requiredVersion = $reference.VersionOverride
                if (!$requiredVersion) { $requiredVersion = $reference.Version }
                if (!$requiredVersion) { $requiredVersion = $central[$reference.Identity] }
                if (!$requiredVersion) { throw "Missing dependency version for $($reference.Identity)." }
                $dependencies.Add($reference.Identity, $requiredVersion)
            }
            $package.Dependencies.Add($tfm, $dependencies)
        }
    }
    $packages
}

function Get-Nuspec($File) {
    Add-Type -AssemblyName System.IO.Compression.FileSystem
    $archive = [IO.Compression.ZipFile]::OpenRead($File.FullName)
    try {
        $entries = @($archive.Entries | Where-Object { $_.FullName -match '^[^/]+\.nuspec$' })
        if ($entries.Count -ne 1) { throw "Expected a single nuspec in $($File.Name)." }
        $reader = [IO.StreamReader]::new($entries[0].Open())
        try { [xml]($reader.ReadToEnd()) } finally { $reader.Dispose() }
    } finally {
        $archive.Dispose()
    }
}

function Assert-PackageContents($File, $Metadata, $Frameworks) {
    $id = [string]$Metadata.id
    if ($Metadata.repository.type -cne 'git' -or
        $Metadata.repository.url -cne 'https://github.com/rharrison891/Substrate.PresentationFramework' -or
        $Metadata.readme -cne 'README.md' -or !$Metadata.description -or !$Metadata.authors -or !$Metadata.projectUrl) {
        throw "Missing or incorrect package metadata for $id."
    }
    $licenses = $Metadata.SelectNodes("./*[local-name()='license']")
    if ($licenses.Count -ne 1 -or $licenses[0].GetAttribute('type') -cne 'expression' -or
        $licenses[0].InnerText -cne 'MIT') {
        throw "Expected the MIT licence expression in $id."
    }
    $required = @('_rels/.rels', '[Content_Types].xml', "$id.nuspec", 'README.md', 'LICENSE')
    foreach ($tfm in $Frameworks) {
        $required += "lib/$tfm/$id.dll", "lib/$tfm/$id.xml"
    }
    if ($id -ceq 'Substrate.PresentationFramework') {
        $required += 'licenses/Icons/Fonts/Apache-2.0.txt', 'licenses/Icons/Fonts/THIRD-PARTY-NOTICES.txt'
    }
    $archive = [IO.Compression.ZipFile]::OpenRead($File.FullName)
    try {
        $names = @($archive.Entries | ForEach-Object { $_.FullName })
        $properties = @($names | Where-Object { $_ -cmatch '^package/services/metadata/core-properties/[a-zA-Z0-9]+\.psmdcp$' })
        if ($properties.Count -ne 1 -or $names.Count -ne ($required.Count + 1)) {
            throw "Unexpected archive layout in $id."
        }
        foreach ($name in $required) {
            $entry = $archive.GetEntry($name)
            if (!$entry -or !$entry.Length) { throw "Missing or empty $name in $id." }
            $stream = $entry.Open()
            try {
                $memory = [IO.MemoryStream]::new()
                try { $stream.CopyTo($memory); $bytes = $memory.ToArray() } finally { $memory.Dispose() }
            } finally { $stream.Dispose() }
            $text = [Text.Encoding]::UTF8.GetString($bytes)
            if ($name -ceq 'LICENSE' -or $name.StartsWith('licenses/')) {
                $source = if ($name -ceq 'LICENSE') { 'LICENSE' } else {
                    Join-Path 'Substrate.PresentationFramework' $name.Substring('licenses/'.Length)
                }
                $original = [IO.File]::ReadAllText((Resolve-Path -LiteralPath $source).Path)
                if ($text.Replace("`r`n", "`n") -cne $original.Replace("`r`n", "`n")) {
                    throw "Packaged $name differs from the repository copy in $id."
                }
            }
            # Look for common absolute build paths and accidentally embedded configuration.
            if ($text -match '(?i)[A-Z]:[\\/](Users|a|agent|build|work)[\\/]|/(home|Users)/[^/]+/|-----BEGIN [A-Z ]*PRIVATE KEY-----|<packageSourceCredentials>' -or
                $text.Contains((Get-Location).Path)) {
                throw "Unexpected local path or private configuration in $id/$name."
            }
            if ($name.StartsWith('lib/') -and $name.EndsWith('.xml')) {
                [xml]$docs = $text.TrimStart([char]0xfeff)
                if ($docs.doc.assembly.name -cne $id -or !$docs.doc.members.member) {
                    throw "Invalid XML documentation in $id."
                }
            }
        }
    } finally { $archive.Dispose() }
}

function Get-VerifiedPackages($Directory, $Catalog, $Version, $Commit) {
    $files = @(Get-ChildItem -LiteralPath $Directory -Filter '*.nupkg' -File)
    if ($files.Count -ne $Catalog.Count) { throw "Expected $($Catalog.Count) packages in $Directory." }
    $remaining = @{}
    foreach ($file in $files) {
        $metadata = (Get-Nuspec $file).package.metadata
        $id = [string]$metadata.id
        if (!$id -or !$Catalog.ContainsKey($id) -or $metadata.version -cne $Version -or $file.Name -cne "$id.$Version.nupkg") {
            throw "Unexpected package identity, version or filename: $($file.Name)"
        }
        if ($metadata.repository.commit -cne $Commit) {
            throw "Package $id was built from a different repository revision."
        }
        $expectedGroups = $Catalog[$id].Dependencies
        Assert-PackageContents $file $metadata $expectedGroups.Keys
        $seenGroups = @{}
        $localDependencies = @()
        foreach ($group in $metadata.SelectNodes("./*[local-name()='dependencies']/*[local-name()='group']")) {
            $tfm = $group.GetAttribute('targetFramework') -replace '^\.NETStandard', 'netstandard'
            if (!$expectedGroups.ContainsKey($tfm) -or $seenGroups.ContainsKey($tfm)) {
                throw "Unexpected or duplicate framework $tfm in $id."
            }
            $seenGroups[$tfm] = $true
            $expected = $expectedGroups[$tfm]
            $actual = @{}
            foreach ($dependency in $group.SelectNodes("./*[local-name()='dependency']")) {
                $dependencyId = $dependency.GetAttribute('id')
                $dependencyVersion = $dependency.GetAttribute('version') -replace '\s'
                if (!$expected.ContainsKey($dependencyId) -or $actual.ContainsKey($dependencyId)) {
                    throw "Unexpected or duplicate dependency $dependencyId in $id ($tfm)."
                }
                $required = $expected[$dependencyId] -replace '\s'
                if ($dependencyVersion -cne $required -and
                    !($Catalog.ContainsKey($dependencyId) -and $dependencyVersion -ceq "[$required]")) {
                    throw "$id ($tfm) requires $dependencyId $dependencyVersion. Expected $required."
                }
                $actual[$dependencyId] = $true
                if ($Catalog.ContainsKey($dependencyId)) { $localDependencies += $dependencyId }
            }
            if ($actual.Count -ne $expected.Count) { throw "Missing dependencies in $id ($tfm)." }
        }
        $ungrouped = $metadata.SelectNodes("./*[local-name()='dependencies']/*[local-name()='dependency']")
        if ($ungrouped.Count -ne 0 -or $seenGroups.Count -ne $expectedGroups.Count) {
            throw "Package $id has missing framework groups or ungrouped dependencies."
        }
        $remaining.Add($id, @{
            Dependencies = $localDependencies
            Record = [pscustomobject]@{ Id = $id; File = $file.Name; SHA256 = (Get-FileHash -LiteralPath $file.FullName).Hash }
        })
    }
    while ($remaining.Count -gt 0) {
        $next = @($remaining.Keys | Sort-Object | Where-Object {
            @($remaining[$_].Dependencies | Where-Object { $remaining.ContainsKey($_) }).Count -eq 0
        })
        if ($next.Count -eq 0) { throw 'The package dependency graph contains a cycle.' }
        foreach ($id in $next) {
            $remaining[$id].Record
            $remaining.Remove($id)
        }
    }
}

function Assert-SynchronizedRef($Ref, $Commit) {
    $rows = @(& git ls-remote --exit-code $Remote $Ref)
    if ($LASTEXITCODE -ne 0) { throw "Cannot resolve $Remote $Ref. Check that the branch or tag exists remotely." }
    $hashes = @($rows | ForEach-Object {
        $hash, $name = $_ -split '\s+', 2
        if ($name -ceq $Ref) { $hash }
    })
    if ($hashes.Count -ne 1 -or $hashes[0] -cne $Commit) {
        throw "HEAD $Commit is out of sync with $Remote $Ref ($hashes)."
    }
}

function Assert-ReleaseSource($Commit) {
    $changes = @(git status --porcelain)
    if ($LASTEXITCODE -ne 0 -or $changes.Count -ne 0) { throw 'Release source must be a clean checkout.' }
    $branch = $ReleaseBranch
    if (!$ReleaseTag) {
        $branch = git symbolic-ref --quiet --short HEAD
        if ($LASTEXITCODE -ne 0) { throw 'A detached checkout requires -ReleaseTag to check the remote.' }
    }
    Assert-SynchronizedRef "refs/heads/$branch" $Commit
    if ($ReleaseTag) {
        $tagCommit = git rev-parse --verify "refs/tags/${ReleaseTag}^{commit}"
        if ($LASTEXITCODE -ne 0 -or $tagCommit -cne $Commit) { throw "Tag $ReleaseTag does not identify HEAD." }
        $remoteTags = @(& git ls-remote --exit-code $Remote "refs/tags/$ReleaseTag" "refs/tags/$ReleaseTag^{}")
        if ($LASTEXITCODE -ne 0) { throw "Cannot resolve $Remote tag $ReleaseTag." }
        $peeled = @($remoteTags | Where-Object { $_.EndsWith('^{}') })
        $tag = if ($peeled.Count -eq 1) { $peeled[0] } else { $remoteTags[0] }
        if (($tag -split '\s+', 2)[0] -cne $Commit) { throw "Remote tag $ReleaseTag does not identify HEAD." }
    }
}

function Assert-NewVersions($Packages, $Version) {
    foreach ($package in $Packages) {
        $id = $package.Id.ToLowerInvariant()
        $uri = "https://api.nuget.org/v3-flatcontainer/$id/index.json"
        try {
            $index = Invoke-RestMethod -Uri $uri -UseBasicParsing -TimeoutSec 30
            if ($null -eq $index.versions) { throw "Invalid version index for $id." }
        } catch {
            if ($_.Exception.Response -and [int]$_.Exception.Response.StatusCode -eq 404) { continue }
            throw
        }
        if ($index.versions -contains $Version) { throw "$id $Version already exists on NuGet.org." }
    }
}

function Test-PackageConsumer($Packages, $Version, $Catalog) {
    # WPF build targets can fail on paths beyond MAX_PATH even when NuGet extracts the files.
    $tempRoot = (Resolve-Path -LiteralPath ([IO.Path]::GetTempPath())).Path
    $stage = Join-Path $tempRoot "substrate-$([IO.Path]::GetRandomFileName())"
    $consumer = New-Item -ItemType Directory -Path $stage
    try {
        Copy-Item -Path 'tests/PackageConsumer/*.csproj', 'tests/PackageConsumer/*.cs', 'tests/PackageConsumer/*.xaml' -Destination $consumer
        $configPath = Join-Path $stage 'NuGet.Config'
        $localSource = [Security.SecurityElement]::Escape($Packages)
        $externalSource = [Security.SecurityElement]::Escape($DependencySource)
        $patterns = ($Catalog.Keys | Sort-Object | ForEach-Object { "<package pattern=`"$_`"/>" }) -join "`n"
        @"
<configuration>
  <packageSources>
    <clear />
    <add key="candidate" value="$localSource" />
    <add key="dependencies" value="$externalSource" />
  </packageSources>
  <packageSourceMapping>
    <packageSource key="candidate">$patterns</packageSource>
    <packageSource key="dependencies"><package pattern="*" /></packageSource>
  </packageSourceMapping>
</configuration>
"@ | Set-Content -LiteralPath $configPath -Encoding UTF8

        $cache = Join-Path $stage 'packages'
        $project = Join-Path $stage 'PackageConsumer.csproj'
        foreach ($configuration in @('Debug', 'Release')) {
            Write-Host "Testing installed packages in $configuration"
            Invoke-DotNet restore $project --configfile $configPath --packages $cache "-p:Configuration=$configuration" "-p:SubstratePackageVersion=$Version"
            $assets = Get-Content -LiteralPath (Join-Path $stage 'obj/project.assets.json') -Raw | ConvertFrom-Json
            foreach ($id in $Catalog.Keys) {
                $library = $assets.libraries.PSObject.Properties["$id/$Version"]
                if ($id -in @('Substrate.DeveloperTools', 'Substrate.Logging') -and $configuration -eq 'Release') {
                    if ($library) { throw "The Release consumer restored $id." }
                    continue
                }
                if (!$library) { throw "Missing exact dependency $id/$Version." }
                $restored = Join-Path $cache "$id/$Version/$id.$Version.nupkg".ToLowerInvariant()
                $candidate = Join-Path $Packages "$id.$Version.nupkg"
                if ((Get-FileHash -LiteralPath $restored).Hash -cne (Get-FileHash -LiteralPath $candidate).Hash) {
                    throw "The restored archive differs from $id/$Version."
                }
            }
            Invoke-DotNet msbuild $project '-m:1' '-t:Compile' '-p:DesignTimeBuild=true' '-p:BuildProjectReferences=false' "-p:Configuration=$configuration" "-p:SubstratePackageVersion=$Version"
            Invoke-DotNet run --project $project -c $configuration --no-restore "-p:SubstratePackageVersion=$Version"
        }
    } finally {
        $resolved = (Resolve-Path -LiteralPath $stage).Path
        if ($resolved -eq $stage -and (Split-Path $resolved -Parent) -eq $tempRoot) {
            Remove-Item -LiteralPath $resolved -Recurse -Force
        }
    }
}

Push-Location (Split-Path $PSScriptRoot -Parent)
try {
    [xml]$buildProps = Get-Content -LiteralPath Directory.Build.props -Raw
    $version = ([string]$buildProps.SelectSingleNode('/Project/PropertyGroup/VersionPrefix').InnerText).Trim()
    $suffix = ([string]$buildProps.SelectSingleNode('/Project/PropertyGroup/VersionSuffix').InnerText).Trim()
    if ($suffix) { $version += "-$suffix" }
    if (!$version -or ($ReleaseTag -and $ReleaseTag -cne "v$version")) {
        throw "Release tag must match the central version: v$version."
    }
    $commit = git rev-parse --verify HEAD
    if ($LASTEXITCODE -ne 0) { throw 'Cannot identify the source revision.' }
    if ($ArtifactDirectory -and !$ReleaseTag) { throw 'Publish verification requires -ReleaseTag.' }
    if ($CheckRemote -or $ArtifactDirectory) { Assert-ReleaseSource $commit }

    $catalog = Get-PackageCatalog $version
    if ($ArtifactDirectory) {
        $manifest = Get-Content -LiteralPath (Join-Path $ArtifactDirectory 'manifest.json') -Raw | ConvertFrom-Json
        if ($manifest.Commit -cne $commit -or $manifest.Version -cne $version -or $manifest.ReleaseTag -cne $ReleaseTag) {
            throw 'The artifact was not verified for this release tag, commit and version.'
        }
        $verified = @(Get-VerifiedPackages $ArtifactDirectory $catalog $version $commit)
        $actual = $verified | ConvertTo-Json -Compress
        $expected = $manifest.Packages | ConvertTo-Json -Compress
        if ($actual -cne $expected) { throw 'The artifact does not match the verified package manifest.' }
        Assert-NewVersions $verified $version
    } else {
        & (Join-Path $PSScriptRoot 'verify.ps1') -Configuration Release -Rebuild | Out-Host
        $stage = Join-Path (Get-Location).Path "artifacts/release/$([guid]::NewGuid().ToString('N'))"
        $packages = (New-Item -ItemType Directory -Path (Join-Path $stage 'packages') -Force).FullName
        Invoke-DotNet pack Substrate.sln '-m:1' -c Release --no-build --no-restore -o $packages
        $verified = @(Get-VerifiedPackages $packages $catalog $version $commit)
        Test-PackageConsumer $packages $version $catalog
        if ($CheckRemote) { Assert-ReleaseSource $commit }
        $verifiedTag = if ($CheckRemote -and $ReleaseTag) { $ReleaseTag } else { $null }
        [pscustomobject]@{ Commit = $commit; Version = $version; ReleaseTag = $verifiedTag; Packages = $verified } |
            ConvertTo-Json -Depth 4 | Set-Content -LiteralPath (Join-Path $packages 'manifest.json') -Encoding UTF8
        Write-Host "Verified $($verified.Count) packages at $version from $commit"
        $packages
    }
} finally {
    Pop-Location
}
