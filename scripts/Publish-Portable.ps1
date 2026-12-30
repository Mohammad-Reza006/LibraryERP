<#
.SYNOPSIS
    Publishes LibraryERP.Web (self-contained win-x64) into the unified folder's app\.

.DESCRIPTION
    Single-source-of-truth workflow:
      * The main LibraryERP project is the only place code is edited.
      * This script is invoked automatically after every successful build
        (see the PublishPortableAfterBuild target in LibraryERP.Web.csproj)
        and can also be run manually at any time.
      * It publishes to a fresh staging folder, verifies the staged output,
        then swaps it into app\ in this folder. The previous app folder
        is kept as a backup during the swap and restored if anything fails,
        so a failed publish never destroys the last working portable version.
      * Only the "app" folder is ever touched. Run-LibraryERP.bat,
        Prerequisites\SqlLocalDB.msi and the README files are never modified.
      * If no source file under src\ changed since the last automated
        publish, publishing is skipped.
      * The database is never touched by this script. LibraryERP_Dev keeps
        all data; the application applies EF Core migrations at startup.

.PARAMETER PortableRoot
    Override the deployment folder. Defaults to this repository root,
    publishing into "<root>\app".

.PARAMETER Force
    Publish even if the source fingerprint matches the last publish.
#>
[CmdletBinding()]
param(
    [string]$PortableRoot = "",
    [switch]$Force
)

$ErrorActionPreference = 'Stop'

function Write-Step([string]$Message) {
    Write-Host "[Publish-Portable] $Message"
}

# ---------------------------------------------------------------------------
# Resolve and validate paths (safety first: only PortableRoot\app is managed)
# ---------------------------------------------------------------------------
$RepoRoot = Split-Path -Parent $PSScriptRoot
if ([string]::IsNullOrWhiteSpace($PortableRoot)) {
    # Unified folder layout: publish into <repo root>\app.
    $PortableRoot = $RepoRoot
}
$PortableRoot = [IO.Path]::GetFullPath($PortableRoot)
$AppDir = Join-Path $PortableRoot "app"
$SrcRoot = Join-Path $RepoRoot "src"
$WebProject = Join-Path $SrcRoot "LibraryERP.Web\LibraryERP.Web.csproj"
$StateFileName = ".auto-publish-state.json"

if ((Split-Path -Leaf $AppDir) -ne "app") {
    throw "Safety check failed: expected app folder 'app', got '$AppDir'. Aborting."
}
if (-not (Test-Path -LiteralPath $PortableRoot)) {
    throw "Portable deployment folder not found: $PortableRoot"
}
if (-not (Test-Path -LiteralPath $WebProject)) {
    throw "Web project not found: $WebProject"
}

# ---------------------------------------------------------------------------
# Fingerprint of publish inputs (source files only, bin/obj excluded)
# ---------------------------------------------------------------------------
function Get-SourceFingerprint([string]$Root) {
    $extensions = @(".cs", ".cshtml", ".csproj", ".json", ".css", ".js", ".config")
    $files = Get-ChildItem -LiteralPath $Root -Recurse -File |
        Where-Object { $_.Extension -in $extensions -and $_.FullName -notmatch '\\(bin|obj)\\' } |
        Sort-Object FullName
    $lines = foreach ($file in $files) {
        $relative = $file.FullName.Substring($Root.Length).TrimStart('\')
        $hash = (Get-FileHash -LiteralPath $file.FullName -Algorithm SHA256).Hash
        "$relative=$hash"
    }
    $joined = [string]::Join("`n", $lines)
    $sha = [Security.Cryptography.SHA256]::Create()
    try {
        ([BitConverter]::ToString($sha.ComputeHash([Text.Encoding]::UTF8.GetBytes($joined))) -replace '-', '')
    }
    finally {
        $sha.Dispose()
    }
}

$fingerprint = Get-SourceFingerprint $SrcRoot
$statePath = Join-Path $AppDir $StateFileName

if (-not $Force -and (Test-Path -LiteralPath $statePath)) {
    try {
        $state = Get-Content -LiteralPath $statePath -Raw | ConvertFrom-Json
        if ($state.fingerprint -eq $fingerprint) {
            Write-Step "No source changes since the last automated publish. Skipping publish."
            exit 0
        }
    }
    catch {
        Write-Step "Existing publish state could not be read ($($_.Exception.Message)); republishing."
    }
}

# ---------------------------------------------------------------------------
# Verify a published output folder looks like a working LibraryERP build
# ---------------------------------------------------------------------------
function Assert-PublishOutput([string]$Dir) {
    foreach ($required in @("LibraryERP.Web.exe", "LibraryERP.Web.dll", "LibraryERP.Web.deps.json", "appsettings.json")) {
        if (-not (Test-Path -LiteralPath (Join-Path $Dir $required))) {
            throw "Published output is missing required file: $required"
        }
    }
    $config = Get-Content -LiteralPath (Join-Path $Dir "appsettings.json") -Raw
    if ($config -notmatch "LibraryERP_Dev") {
        throw "Published appsettings.json does not contain the LibraryERP_Dev SQL Server connection."
    }
    if ($config -match "Sqlite") {
        throw "Published appsettings.json references SQLite, which is forbidden. Aborting."
    }
}

# ---------------------------------------------------------------------------
# Publish to staging, verify, then swap into place (last-good preserved)
# ---------------------------------------------------------------------------
$staging = Join-Path $env:TEMP ("LibraryERP-Staging-" + [Guid]::NewGuid().ToString("N"))
$backupDir = $null
$swapped = $false

try {
    New-Item -ItemType Directory -Path $staging | Out-Null

    # Prevent the AfterBuild hook from recursing into this publish.
    $previousGuard = $env:LIBRARYERP_PUBLISHING
    try {
        $env:LIBRARYERP_PUBLISHING = "1"
        Write-Step "Publishing self-contained win-x64 build to staging folder..."
        & dotnet publish $WebProject -c Release -r win-x64 --self-contained true -o $staging
        if ($LASTEXITCODE -ne 0) {
            throw "dotnet publish failed with exit code $LASTEXITCODE."
        }
    }
    finally {
        if ($null -eq $previousGuard) {
            Remove-Item Env:LIBRARYERP_PUBLISHING -ErrorAction SilentlyContinue
        }
        else {
            $env:LIBRARYERP_PUBLISHING = $previousGuard
        }
    }

    Assert-PublishOutput $staging
    Write-Step "Staged publish verified."

    if (Test-Path -LiteralPath $AppDir) {
        $backupDir = Join-Path $PortableRoot ("app.old-" + (Get-Date -Format "yyyyMMddHHmmss"))
        Rename-Item -LiteralPath $AppDir -NewName (Split-Path -Leaf $backupDir)
        Write-Step "Previous portable app set aside as $(Split-Path -Leaf $backupDir) during swap."
    }

    Move-Item -LiteralPath $staging -Destination $AppDir
    $swapped = $true
    Assert-PublishOutput $AppDir

    $state = [ordered]@{
        fingerprint    = $fingerprint
        publishedAtUtc = [DateTime]::UtcNow.ToString("o")
        webDllSha256   = (Get-FileHash -LiteralPath (Join-Path $AppDir "LibraryERP.Web.dll") -Algorithm SHA256).Hash
        source         = "scripts\Publish-Portable.ps1"
    }
    $state | ConvertTo-Json | Set-Content -LiteralPath (Join-Path $AppDir $StateFileName) -Encoding UTF8

    if ($backupDir -and (Test-Path -LiteralPath $backupDir)) {
        try {
            Remove-Item -LiteralPath $backupDir -Recurse -Force
        }
        catch {
            Write-Step "Warning: could not remove temporary backup '$backupDir' ($($_.Exception.Message)). It is safe to delete manually."
        }
    }

    Write-Step "Portable app updated successfully: $AppDir"
    exit 0
}
catch {
    # Restore the last working portable version if the swap had begun.
    if ($backupDir -and (Test-Path -LiteralPath $backupDir)) {
        if (Test-Path -LiteralPath $AppDir) {
            Remove-Item -LiteralPath $AppDir -Recurse -Force -ErrorAction SilentlyContinue
        }
        Rename-Item -LiteralPath $backupDir -NewName "app" -ErrorAction SilentlyContinue
        Write-Step "Previous portable version restored."
    }
    throw "Portable publish failed; the last working portable version was preserved. $($_.Exception.Message) If the portable app is currently running, close it and build again."
}
finally {
    # Clean staging only if it is still our staging folder under %TEMP%.
    if (-not $swapped -and (Test-Path -LiteralPath $staging)) {
        $stagingFull = [IO.Path]::GetFullPath($staging)
        $tempFull = [IO.Path]::GetFullPath($env:TEMP)
        if ($stagingFull.StartsWith($tempFull) -and (Split-Path -Leaf $stagingFull) -like "LibraryERP-Staging-*") {
            Remove-Item -LiteralPath $stagingFull -Recurse -Force -ErrorAction SilentlyContinue
        }
    }
}
