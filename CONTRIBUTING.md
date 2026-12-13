# Contributing to Substrate

For a bug, include the package version, Windows and .NET versions, expected
behaviour and a minimal reproduction. Follow [the security policy](SECURITY.md)
for vulnerabilities.

## Before opening a pull request

1. On Windows, install the .NET 10 SDK and use PowerShell from the repository
   root. The repository uses NuGet.org for dependencies.
2. Keep changes focused and add regression coverage. Use synthetic examples
   and include only material you have permission to contribute under the
   [project licence](LICENSE). Preserve third-party notices.
3. Run `./scripts/verify.ps1` and `./scripts/release.ps1`. The second command
   builds and checks local packages without publishing. For window behaviour,
   also run the [desktop checks](README.md#build-and-verify).
4. Describe the change, compatibility impact and test results. Omit local
   paths, private data, credentials and build artifacts.

Request maintainer review for workflow, packaging, release or licensing
changes. Keep action references pinned to upstream commit SHAs. Leave
release tags and publication to release maintainers.
