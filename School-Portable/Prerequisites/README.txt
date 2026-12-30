SQL Server LocalDB — offline installer (INCLUDED)
==================================================

This folder now contains the official offline installer:

  SqlLocalDB.msi
    Microsoft SQL Server 2022 LocalDB, version 16.0.1000.6 (x64)
    Downloaded from the official Microsoft Download CDN (download.microsoft.com)
    Authenticode signature: Valid — Microsoft Corporation
    SHA256: 224D483992EF60368DAC70CEA174DCFAF43A3CA06ADA331C67DC6119A26490F6

How it is used
--------------
You do not need to run it manually. Run-LibraryERP.bat checks whether SQL
Server LocalDB is already installed on the computer:

  * If LocalDB is found, the installer is ignored and the app starts directly.
  * If LocalDB is missing, the launcher asks for administrator permission
    (Windows UAC prompt), installs SqlLocalDB.msi silently
    (IACCEPTSQLLOCALDBLICENSETERMS=YES, log written to localdb-install.log
    next to the launcher), then starts the app.

Keeping SqlLocalDB.msi in this folder is required for fully offline setup on
a computer without LocalDB. Do not delete it. An alternative
SQLEXPR*.exe (SQL Server Express bootstrapper) placed here is also supported
by the launcher, but SqlLocalDB.msi is preferred.
