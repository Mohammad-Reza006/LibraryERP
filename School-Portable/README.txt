LibraryERP — Unified Development + Portable Folder
==================================================

WHAT THIS IS
------------
This single folder is both the complete editable development project AND the
runnable portable deployment. Edit the source code here, build, and the
portable application in "app\" updates automatically. No Visual Studio, Rider,
.NET SDK, or .NET Runtime is needed on a machine that only runs the app — the
runtime is included in "app\".

DAILY WORKFLOW
--------------
1. Open/edit this folder's "src\" project (LibraryERP.sln) — the only place
   code is edited. Never edit files inside "app\"; it is generated output.
2. Build the solution (Visual Studio / Rider / `dotnet build`).
   - Successful build  -> scripts\Publish-Portable.ps1 automatically refreshes
     "app\" if sources changed (unchanged builds skip publishing).
   - Failed build/publish -> the last working "app\" is preserved untouched.
3. Double-click  Run-LibraryERP.bat  in this folder to run the website.

HOW TO RUN (this folder or a copied deployment on another PC)
-------------------------------------------------------------
1. Double-click  Run-LibraryERP.bat
2. The launcher will:
   - Check for SQL Server LocalDB; install it if missing (see Prerequisites).
   - Start the LocalDB instance.
   - Start the application (it creates the LibraryERP_Dev database and applies
     EF Core migrations on first run — existing data is never deleted).
   - Open the website in your default browser at http://localhost:5096

To run on another Windows computer, copy this whole folder there (the runtime
travels inside "app\"; no .NET install is required on the target).

SYSTEM REQUIREMENTS
-------------------
- Windows 10 or Windows 11, 64-bit (x64) only. 32-bit Windows and ARM64
  Windows are NOT supported (the app and LocalDB installer are x64).
- Administrator rights are needed only if LocalDB must be installed; the
  launcher requests elevation automatically and shows Persian messages.
- LocalDB stores its per-user instance under the user's profile folder, so
  the Windows account needs a writable, non-temporary profile.
- Port 5096 on localhost must be free. Localhost connections need no firewall
  changes; no internet connection is required after copying this folder.
- Windows in S mode cannot install the bundled MSI and is not supported.
- If antivirus/Controlled Folder Access blocks the first LocalDB install or
  the app start, allow SqlLocalDB.msi / LibraryERP.Web.exe and retry.

SQL SERVER LOCALDB
------------------
LibraryERP uses SQL Server LocalDB (database name: LibraryERP_Dev).
- If LocalDB is already installed on the target PC, nothing else is needed.
- If it is missing, the launcher installs it from the bundled offline
  installer in the "Prerequisites" folder (SqlLocalDB.msi — Microsoft SQL
  Server 2022 LocalDB, included). Installing requires administrator rights;
  Windows will prompt for approval (UAC). If you cancel, run the launcher
  again and approve the prompt.
- See Prerequisites\README.txt for installer details.

FOLDER CONTENTS
---------------
src\                 Editable application source code (the only place to edit)
scripts\             Publishing automation (Publish-Portable.ps1)
LibraryERP.sln       Solution file
app\                 Self-contained published application (generated; do not edit)
Prerequisites\       Bundled offline LocalDB installer + note
Run-LibraryERP.bat   Launcher — run the portable app from here
README.txt           This file

NOTES
-----
- The application listens on http://localhost:5096.
- Data is stored in the local SQL Server database "LibraryERP_Dev" on the
  machine running the app; publishing or rebuilding never deletes data.
- Do not rename/move the exe out of the "app" folder by itself; keep the
  folder together.
- The central shared database is NOT connected by this deployment.
- A previous separate deployment folder (LibraryERP_Portable) is retained on
  the development machine as a frozen copy; this unified folder is now the
  only active location.
