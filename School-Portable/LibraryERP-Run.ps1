param(
  [Parameter(Mandatory=$true)][string]$AppFolder,
  [Parameter(Mandatory=$true)][string]$LogDir
)

$ErrorActionPreference = 'Stop'
New-Item -ItemType Directory -Path $LogDir -Force | Out-Null

$startPort = 5096
$endPort   = 5199

function Test-PortFree {
  param([string]$Address, [int]$Port)
  $listener = $null
  try {
    $ip = [System.Net.IPAddress]::Parse($Address)
    $listener = New-Object System.Net.Sockets.TcpListener -ArgumentList $ip, $Port
    $listener.Start()
    return $true
  } catch {
    return $false
  } finally {
    if ($listener) { $listener.Stop() }
  }
}

function Start-AppAndWait {
  param([string]$Url, [string]$AppFolder, [string]$LogDir, [int]$TimeoutSeconds = 10)

  $outLog = Join-Path $LogDir 'app-run.log'
  $errLog = Join-Path $LogDir 'app-run.err.log'
  Remove-Item -LiteralPath $outLog, $errLog -ErrorAction SilentlyContinue

  $app = Join-Path $AppFolder 'LibraryERP.Web.exe'
  if (-not (Test-Path -LiteralPath $app)) {
    Write-Output "ERROR: Application executable not found: $app"
    return 1
  }

  $env:ASPNETCORE_URLS = $Url
  $env:ASPNETCORE_CONTENTROOT = $AppFolder

  $portNum = ([Uri]$Url).Port
  Write-Output "   Trying port $portNum ..."
  $appProc = Start-Process -FilePath $app -WorkingDirectory $AppFolder -RedirectStandardOutput $outLog -RedirectStandardError $errLog -PassThru

  $ready = $false
  $endTime = (Get-Date).AddSeconds($TimeoutSeconds)
  while ((Get-Date) -lt $endTime) {
    Start-Sleep -Seconds 1
    if ($appProc.HasExited) { break }
    try {
      $response = Invoke-WebRequest -Uri $Url -UseBasicParsing -TimeoutSec 2
      if ($response.StatusCode -eq 200) { $ready = $true; break }
    } catch { }
  }

  if (-not $ready) {
    if (-not $appProc.HasExited) {
      $appProc.Kill()
      try { $appProc.WaitForExit(5000) } catch { }
    }
    return 2
  }

  Write-Output "OK: LibraryERP is responding at $Url"
  Start-Process $Url
  Write-Output ("LibraryERP is running at: " + $Url)
  Wait-Process -Id $appProc.Id -ErrorAction SilentlyContinue
  return $appProc.ExitCode
}

$selectedUrl = $null

for ($port = $startPort; $port -le $endPort; $port++) {
  $url = "http://localhost:$port/"

  $v4Free = Test-PortFree -Address '127.0.0.1' -Port $port
  $v6Free = Test-PortFree -Address '::1' -Port $port

  if (-not ($v4Free -and $v6Free)) {
    continue
  }

  $result = Start-AppAndWait -Url $url -AppFolder $AppFolder -LogDir $LogDir -TimeoutSeconds 10

  if ($result -eq 0) {
    $selectedUrl = $url
    break
  }

  continue
}

if (-not $selectedUrl) {
  Write-Output ""
  Write-Output "[خطا] هیچ پورت خالی در محدوده 5096 تا 5199 یافت نشد."
  Write-Output "لطفاً برنامه‌هایی که از این پورت‌ها استفاده می‌کنند را ببندید و دوباره اجرا کنید."
  exit 1
}

exit 0
