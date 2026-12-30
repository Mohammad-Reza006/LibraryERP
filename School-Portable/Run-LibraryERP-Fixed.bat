@echo off
setlocal EnableExtensions EnableDelayedExpansion
chcp 65001 >nul
title LibraryERP

set "APP_FOLDER=%~dp0app"
set "APP_EXE=%APP_FOLDER%\LibraryERP.Web.exe"
set "PREREQ_DIR=%~dp0Prerequisites"

echo ============================================================
echo  LibraryERP - راه‌انداز نسخه قابل‌حمل
echo ============================================================
echo.

REM ----------------------------------------------------------
REM Step 1: Locate SqlLocalDB.exe (LocalDB already installed?)
REM ----------------------------------------------------------
set "LOCALDB_EXE="
where sqllocaldb >nul 2>&1
if not errorlevel 1 set "LOCALDB_EXE=sqllocaldb"

if not defined LOCALDB_EXE (
    for %%V in (170 160 150 140 130 120) do (
        if exist "%ProgramFiles%\Microsoft SQL Server\%%V\Tools\Binn\SqlLocalDB.exe" (
            set "LOCALDB_EXE=%ProgramFiles%\Microsoft SQL Server\%%V\Tools\Binn\SqlLocalDB.exe"
        )
    )
)

if defined LOCALDB_EXE goto :localdb_found

REM ----------------------------------------------------------
REM LocalDB is missing: install it from the bundled installer.
REM ----------------------------------------------------------
echo [اطلاعات] SQL Server LocalDB روی این رایانه یافت نشد.
echo        از نصاب آفلاین موجود در این پوشه نصب می‌شود:
echo        %PREREQ_DIR%
echo.

set "INSTALLER_MSI="
set "INSTALLER_EXE="
if exist "%PREREQ_DIR%\SqlLocalDB.msi" set "INSTALLER_MSI=%PREREQ_DIR%\SqlLocalDB.msi"
for %%F in ("%PREREQ_DIR%\SQLEXPR*.exe") do set "INSTALLER_EXE=%%~fF"

if not defined INSTALLER_MSI if not defined INSTALLER_EXE (
    echo [خطا] نصاب آفلاین LocalDB در پوشه Prerequisites یافت نشد.
    echo.
    echo         برای اجرای آفلاین روی این رایانه یکی از این کارها را انجام دهید:
    echo           ۱. فایل SqlLocalDB.msi یا SQLEXPR_x64_ENU.exe را در این پوشه کپی کنید:
    echo                 %PREREQ_DIR%
    echo              سپس این راه‌انداز را دوباره اجرا کنید؛ یا
    echo           ۲. SQL Server Express LocalDB را یک‌بار از نشانی زیر دریافت و نصب کنید:
    echo                 https://www.microsoft.com/en-us/sql-server/sql-server-downloads
    echo              سپس این راه‌انداز را دوباره اجرا کنید.
    echo.
    echo         بدون SQL Server LocalDB برنامه LibraryERP اجرا نمی‌شود.
    pause
    exit /b 1
)

REM Installing requires administrator rights. Relaunch elevated if needed.
net session >nul 2>&1
if errorlevel 1 (
    echo [اطلاعات] برای نصب SQL Server LocalDB دسترسی مدیر لازم است.
    echo        یک پیام تأیید ویندوز ظاهر می‌شود؛ لطفاً آن را تأیید کنید.
    echo        اگر پیام را لغو کنید، راه‌انداز را دوباره اجرا و تأیید کنید.
    echo.
    powershell -NoProfile -ExecutionPolicy Bypass -Command "Start-Process -FilePath '%~f0' -Verb RunAs"
    exit /b 0
)

echo [اطلاعات] در حال نصب SQL Server LocalDB ... چند دقیقه طول می‌کشد.
if defined INSTALLER_MSI (
    msiexec /i "!INSTALLER_MSI!" IACCEPTSQLLOCALDBLICENSETERMS=YES /quiet /norestart /log "%~dp0localdb-install.log"
) else (
    "!INSTALLER_EXE!" /ACTION=Install /FEATURES=SQLEngine /IACCEPTSQLSERVERLICENSETERMS /QUIET /NORestart
)
set "INSTALL_RC=%ERRORLEVEL%"
if "!INSTALL_RC!"=="3010" (
    echo [اطلاعات] نصب با موفقیت انجام شد؛ راه‌اندازی مجدد ویندوز در آینده توصیه می‌شود و ادامه می‌دهیم.
)
if not "!INSTALL_RC!"=="0" if not "!INSTALL_RC!"=="3010" (
    echo [خطا] نصب SQL Server LocalDB با کد خروجی !INSTALL_RC! ناموفق بود.
    echo         گزارش نصب در این نشانی بررسی شود:
    echo         "%~dp0localdb-install.log"
    echo         و گزارش‌های نصب SQL Server در پوشه %TEMP% بررسی شود.
    pause
    exit /b 1
)
echo [اطلاعات] SQL Server LocalDB نصب شد.

REM Re-locate SqlLocalDB.exe after install.
set "LOCALDB_EXE="
where sqllocaldb >nul 2>&1
if not errorlevel 1 set "LOCALDB_EXE=sqllocaldb"
if not defined LOCALDB_EXE (
    for %%V in (170 160 150 140 130 120) do (
        if exist "%ProgramFiles%\Microsoft SQL Server\%%V\Tools\Binn\SqlLocalDB.exe" (
            set "LOCALDB_EXE=%ProgramFiles%\Microsoft SQL Server\%%V\Tools\Binn\SqlLocalDB.exe"
        )
    )
)
if not defined LOCALDB_EXE (
    echo [خطا] پس از نصب، SqlLocalDB.exe هنوز یافت نشد.
    echo         لطفاً این راه‌انداز را دوباره اجرا کنید.
    pause
    exit /b 1
)

:localdb_found
echo [اطلاعات] SQL Server LocalDB یافت شد.

REM ----------------------------------------------------------
REM Step 2: Start the LocalDB instance.
REM ----------------------------------------------------------
echo [اطلاعات] در حال شروع نمونه MSSQLLocalDB ...
"%LOCALDB_EXE%" start MSSQLLocalDB >nul 2>&1
if errorlevel 1 (
    echo [اطلاعات] نمونه هنوز شروع نشده است؛ در حال ساخت و شروع آن...
    "%LOCALDB_EXE%" create MSSQLLocalDB >nul 2>&1
    "%LOCALDB_EXE%" start MSSQLLocalDB >nul 2>&1
)
"%LOCALDB_EXE%" info MSSQLLocalDB | findstr /I "State:" | findstr /I "Running" >nul
if errorlevel 1 (
    echo [خطا] شروع نمونه SQL Server LocalDB ناموفق بود.
    pause
    exit /b 1
)
echo [اطلاعات] SQL Server LocalDB در حال اجراست.

REM ----------------------------------------------------------
REM Step 3: Verify the application files exist.
REM ----------------------------------------------------------
if not exist "%APP_EXE%" (
    echo [خطا] فایل اجرایی برنامه یافت نشد:
    echo           %APP_EXE%
    echo         لطفاً پوشه کامل برنامه را دوباره و به‌صورت کامل کپی کنید.
    pause
    exit /b 1
)

REM ----------------------------------------------------------
REM Step 4: Find an available port (5096-5199) and start the app.
REM The PowerShell script checks each port on IPv4/IPv6 loopback,
REM starts the app, waits for HTTP 200, opens the browser, and
REM waits for the app to exit. If a port is taken between the
REM check and the bind, it retries with the next port.
REM ----------------------------------------------------------
echo [INFO] Finding an available port and starting LibraryERP ...
if not defined LOG_DIR set "LOG_DIR=%LOCALAPPDATA%\LibraryERP\logs"
set "LibraryERPLogDir=%LOG_DIR%"
powershell -NoProfile -ExecutionPolicy Bypass -File "%~dp0LibraryERP-Run.ps1" "%APP_FOLDER%" "%LOG_DIR%"
set "LAUNCH_RC=%ERRORLEVEL%"
if not "%LAUNCH_RC%"=="0" (
    echo [خطا] LibraryERP could not start on any available port (5096-5199).
    echo         Check the logs: %LOG_DIR%\app-run.log and %LOG_DIR%\app-run.err.log
    pause
    exit /b 1
)
echo.
echo ============================================================
echo  LibraryERP is running. The browser has been opened to the selected URL.
echo  Close this window or the app window to stop it.
echo ============================================================
exit /b 0