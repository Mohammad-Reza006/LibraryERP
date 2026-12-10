$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot
$solution = Join-Path $root 'LibraryERP.sln'

if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    throw 'The .NET 8 SDK was not found. Install the .NET 8 SDK and reopen PowerShell.'
}

Push-Location $root
try {
    $sdkVersion = (& dotnet --version).Trim()
    if ($LASTEXITCODE -ne 0 -or $sdkVersion -notmatch '^8\.') {
        throw "Wrong or unavailable SDK '$sdkVersion'. LibraryERP accepts only the .NET 8 SDK line."
    }

    python (Join-Path $root 'scripts/validate-repository.py')
    if ($LASTEXITCODE -ne 0) { throw 'Repository structure validation failed.' }
    python (Join-Path $root 'LibraryERP.Domain/scripts/validate-domain.py')
    if ($LASTEXITCODE -ne 0) { throw 'Domain/schema validation failed.' }

    dotnet restore $solution
    if ($LASTEXITCODE -ne 0) { throw "dotnet restore failed: $LASTEXITCODE" }
    dotnet build $solution --configuration Release --no-restore
    if ($LASTEXITCODE -ne 0) { throw "dotnet build failed: $LASTEXITCODE" }

    Write-Host "LibraryERP solution build succeeded using .NET SDK $sdkVersion." -ForegroundColor Green
}
finally {
    Pop-Location
}
