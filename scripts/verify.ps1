$ErrorActionPreference = 'Stop'
function Run-DotNet {
    & dotnet @args
    if ($LASTEXITCODE -ne 0) { throw "dotnet failed ($LASTEXITCODE): $args" }
}
Push-Location (Split-Path $PSScriptRoot -Parent)
try {
    Run-DotNet build Substrate.sln "-maxcpucount:1"
    Run-DotNet run --no-build --project Substrate.Tests -- .
    Run-DotNet run --no-build --project Substrate.Tools.Console -- validate --build
    if ($IsWindows -or $env:OS -eq 'Windows_NT') {
        Run-DotNet run --no-build --project Substrate.WpfTests
    } else {
        Write-Host 'Windows WPF runtime tests were not run: this host is not Windows.'
    }
} finally { Pop-Location }
