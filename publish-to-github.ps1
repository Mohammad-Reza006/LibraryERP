param(
    [Parameter(Mandatory = $true)]
    [string] $RemoteUrl
)

$ErrorActionPreference = 'Stop'
$root = $PSScriptRoot

if (-not (Get-Command git -ErrorAction SilentlyContinue)) {
    throw 'Git was not found. Install Git for Windows and rerun this script.'
}
try { $uri = [System.Uri]::new($RemoteUrl) } catch { throw 'RemoteUrl must be a valid HTTPS GitHub repository URL.' }
if ($uri.Scheme -ne 'https' -or $uri.Host -ne 'github.com' -or
    $uri.AbsolutePath.Trim('/') -notmatch '^[A-Za-z0-9_.-]+/[A-Za-z0-9_.-]+(?:\.git)?$') {
    throw 'RemoteUrl must look like https://github.com/OWNER/LibraryERP.git.'
}
if (Test-Path (Join-Path $root '.git')) {
    throw 'This folder already contains .git. The script refuses to alter an existing repository.'
}

Push-Location $root
try {
    $sdkVersion = (& dotnet --version).Trim()
    if ($LASTEXITCODE -ne 0 -or $sdkVersion -notmatch '^8\.') {
        throw "Wrong or unavailable .NET SDK '$sdkVersion'. The solution is locked to .NET 8."
    }

    $name = (& git config --global --get user.name 2>$null) -join ''
    $email = (& git config --global --get user.email 2>$null) -join ''
    if ([string]::IsNullOrWhiteSpace($name) -or [string]::IsNullOrWhiteSpace($email)) {
        throw 'Configure git config --global user.name and user.email before publishing.'
    }

    # Verify the package and compile the current solution before creating the initial commit.
    python -m pip install --requirement (Join-Path $root 'requirements-ci.txt')
    if ($LASTEXITCODE -ne 0) { throw 'Could not install the Python validation dependency.' }
    python (Join-Path $root 'scripts/validate-repository.py')
    if ($LASTEXITCODE -ne 0) { throw 'Repository validation failed.' }
    python (Join-Path $root 'LibraryERP.Domain/scripts/validate-domain.py')
    if ($LASTEXITCODE -ne 0) { throw 'Domain/schema validation failed.' }
    & (Join-Path $root 'build.ps1')

    # An empty GitHub repository is required to avoid merging unrelated initial histories.
    $remoteRefs = & git ls-remote $RemoteUrl 2>$null
    if ($LASTEXITCODE -ne 0) { throw 'Could not access the GitHub remote. Check the URL and GitHub authentication.' }
    if ($remoteRefs) { throw 'The GitHub repository is not empty. This script will not overwrite or force-push to an existing branch.' }

    & git init --initial-branch=main
    if ($LASTEXITCODE -ne 0) { throw 'git init failed.' }
    & git add --all
    if ($LASTEXITCODE -ne 0) { throw 'git add failed.' }
    & git diff --cached --quiet
    if ($LASTEXITCODE -eq 0) { throw 'No staged content found; refusing to create an empty commit.' }
    if ($LASTEXITCODE -gt 1) { throw 'git diff --cached failed.' }
    & git commit -m 'Initial commit: LibraryERP Domain on .NET 8'
    if ($LASTEXITCODE -ne 0) { throw 'Initial commit failed. Inspect the local repository and Git identity.' }
    & git remote add origin $RemoteUrl
    if ($LASTEXITCODE -ne 0) { throw 'Could not add origin.' }
    & git push --set-upstream origin main
    if ($LASTEXITCODE -ne 0) { throw 'Push failed. No force push was attempted; inspect git status and remote configuration.' }

    $localCommit = (& git rev-parse HEAD).Trim()
    $remoteMain = & git ls-remote $RemoteUrl 'refs/heads/main'
    if ($LASTEXITCODE -ne 0 -or -not $remoteMain) { throw 'Push returned successfully, but the remote main branch could not be verified.' }
    $remoteCommit = ($remoteMain -split '\s+')[0]
    if ($remoteCommit -ne $localCommit) { throw "Remote main ($remoteCommit) does not match local HEAD ($localCommit)." }

    Write-Host "Published and verified LibraryERP at $RemoteUrl (main: $localCommit)" -ForegroundColor Green
}
finally { Pop-Location }
