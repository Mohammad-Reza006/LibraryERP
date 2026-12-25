$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot
$solution = Join-Path $root 'LibraryERP.sln'
$hostProject = Join-Path $root 'LibraryERP.MigrationsHost/LibraryERP.MigrationsHost.csproj'

if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    throw 'The .NET 8 SDK was not found. Install the .NET 8 SDK and reopen PowerShell.'
}
if (-not (Get-Command python -ErrorAction SilentlyContinue)) {
    throw 'Python 3 is required for the repository/schema validators.'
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
    python (Join-Path $root 'LibraryERP.Infrastructure/scripts/validate-fk-clr-types.py')
    if ($LASTEXITCODE -ne 0) { throw 'Foreign-key CLR type validation failed.' }
    python (Join-Path $root 'LibraryERP.Infrastructure/scripts/validate-infrastructure.py')
    if ($LASTEXITCODE -ne 0) { throw 'Infrastructure validation failed.' }
    python (Join-Path $root 'LibraryERP.Infrastructure/scripts/deep-audit-infrastructure.py')
    if ($LASTEXITCODE -ne 0) { throw 'Infrastructure deep audit failed.' }

    dotnet tool restore
    if ($LASTEXITCODE -ne 0) { throw "dotnet tool restore failed: $LASTEXITCODE" }
    dotnet restore $solution
    if ($LASTEXITCODE -ne 0) { throw "dotnet restore failed: $LASTEXITCODE" }
    dotnet build $solution --configuration Release --no-restore
    if ($LASTEXITCODE -ne 0) { throw "dotnet build failed: $LASTEXITCODE" }

    dotnet test $solution --configuration Release --no-build
    if ($LASTEXITCODE -ne 0) { throw "Application/Web tests failed: $LASTEXITCODE" }

    dotnet run --project $hostProject --configuration Release --no-build -- --verify-model
    if ($LASTEXITCODE -ne 0) { throw "EF model verification failed: $LASTEXITCODE" }

    Write-Host "LibraryERP Domain + Infrastructure build and EF model verification succeeded using .NET SDK $sdkVersion." -ForegroundColor Green
}
finally {
    Pop-Location
}
