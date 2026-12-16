[CmdletBinding()]
param(
    [ValidateSet('Debug', 'Release')]
    [string]$Configuration = 'Debug',
    [switch]$Rebuild
)

$ErrorActionPreference = 'Stop'
function Run-DotNet {
    & dotnet @args
    if ($LASTEXITCODE -ne 0) { throw "dotnet failed ($LASTEXITCODE): $args" }
}
Push-Location (Split-Path $PSScriptRoot -Parent)
try {
    $buildArguments = @('build', 'Substrate.sln', '-m:1', '-c', $Configuration)
    if ($Rebuild) { $buildArguments += '--no-incremental' }
    Run-DotNet @buildArguments
    Run-DotNet test Substrate.Core.Tests/Substrate.Core.Tests.csproj --no-build --no-restore -c $Configuration
    Run-DotNet run --no-build -c $Configuration --project Substrate.Tests -- .
    Run-DotNet run --no-build -c $Configuration --project Substrate.Tools.Console -- validate --build
    if ($IsWindows -or $env:OS -eq 'Windows_NT') {
        Run-DotNet run --no-build -c $Configuration --project Substrate.WpfTests
    } else {
        Write-Host 'Windows WPF runtime tests were not run: this host is not Windows.'
    }
} finally { Pop-Location }
