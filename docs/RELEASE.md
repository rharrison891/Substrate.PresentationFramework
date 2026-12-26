# Verify, pack and publish Substrate

Run the verification and release scripts on Windows with the .NET 10 SDK.
The WPF checks create and exercise real windows.

## Version sources

- `Directory.Build.props` defines the package train through `VersionPrefix`
  and `VersionSuffix`. Set the next version in one place and review the
  release notes before preparing a release.
- `Directory.Packages.props` pins external dependencies. The solution's
  project references supply dependencies between Substrate packages.
- `Directory.Build.props` sets `PackageLicenseExpression` to `MIT` and packs
  the repository [LICENSE](../LICENSE) at the root of each archive.

## Local verification

```powershell
./scripts/verify.ps1
./scripts/release.ps1
```

The first command builds in Debug and runs the Core MSTests, portable
regressions, staged generation and WPF checks. The second rebuilds in Release,
runs the same checks, and packs solution projects whose evaluated `IsPackable`
is true. The packable set must be exactly Core, DependencyInjection,
DeveloperTools and PresentationFramework. The release script inspects
each archive's package ID, version, target frameworks, dependencies, repository,
README, assembly and XML documentation layout and bundled font notices.
Verification requires a single `<license type="expression">MIT</license>`
in each nuspec. It compares the packaged licence text against the repository
copy and checks the Apache 2.0 licence and attribution for Material Symbols
in the PresentationFramework package.
Unexpected entries, empty required files, common local build paths and
private configuration markers fail verification. Release builds normalize
compiler paths. The candidate ships compiled libraries with XML documentation.
There is no source or symbol package in this release workflow.
The script restores a standalone WPF app in Debug and Release against the
candidate feed with a fresh package cache. It compares restored archive
hashes, runs an MSBuild design-time compile, then runs the WPF consumer.
The consumer edits a source in a native editor and checks direct and
transitive computed bindings, including two targets for the same getter.
It also checks the displayed conditional content before adding an item,
after adding it and after removing it through a getter-only collection.
This does not open the interactive Visual Studio designer.
Use `-DependencySource` with an
absolute path or feed URL if external dependencies must come from another
source.

Each successful run puts the current packages and a SHA-256 manifest under
`artifacts/release/<run-id>/packages`. Failed runs do not write the manifest.
The local path supports uncommitted changes. In that case, the manifest's
commit identifies the base checkout. The manifest records a verified release
tag only when the build runs with the remote check and a matching tag.

```powershell
./scripts/release.ps1 -CheckRemote
```

This requires a clean checkout and compares HEAD with the live ref for the
current branch on `origin`. An unpushed, behind or diverged branch fails the
check. For a release tag, pass `-ReleaseTag` and, if needed, `-ReleaseBranch`.
The tag must be named `v<package-version>` and the local tag, remote tag and
remote release-branch tip must all identify the same commit. `-Remote`
defaults to `origin`.

## Approved publication

1. Obtain explicit approval before pushing the candidate changes or creating
   and pushing the release tag. Verify the approved commit with the remote
   check. The release scripts never mutate Git refs.
2. Check the **Publish Substrate** dry run for the tag. A tag push and a
   manual run with `publish=false` both produce artifacts for inspection.
3. Obtain explicit approval to publish that version. Dispatch
   `publish.yml` against the approved tag with `publish=true`. On the
   GitHub CLI, `--ref` accepts a tag. [GitHub CLI workflow dispatch](https://cli.github.com/manual/gh_workflow_run).
4. Approve the `nuget` environment job. It verifies the still-current tag
   and release branch, validates the manifest and package hashes, and checks
   NuGet.org for an existing version of each package before requesting
   credentials. It publishes in dependency order. [NuGet package version index](https://learn.microsoft.com/en-us/nuget/api/package-base-address-resource).

Keep the NuGet trusted publisher policy for `publish.yml` and the `nuget`
environment, configure required reviewers on that environment, and keep the
NuGet profile name in `NUGET_USER`. The publish job uses
`NuGet/login@v1` and `id-token: write` for a short-lived key.
[NuGet trusted publishing](https://learn.microsoft.com/nuget/nuget-org/trusted-publishing).

Packages are immutable on NuGet.org. If publication is interrupted after
some packages upload, inspect the feed and agree on recovery before any
further publication. The workflow blocks a train that contains an existing
package version.
