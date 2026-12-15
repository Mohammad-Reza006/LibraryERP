#!/usr/bin/env bash
set -euo pipefail
ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
command -v dotnet >/dev/null 2>&1 || { echo 'Install the .NET 8 SDK first.' >&2; exit 127; }
command -v python3 >/dev/null 2>&1 || { echo 'Python 3 is required for validation.' >&2; exit 127; }
cd "$ROOT" # global.json must control SDK resolution.
SDK_VERSION="$(dotnet --version)"
[[ "$SDK_VERSION" == 8.* ]] || { echo "Wrong SDK '$SDK_VERSION'. LibraryERP accepts only the .NET 8 SDK line." >&2; exit 2; }
python3 scripts/validate-repository.py
python3 LibraryERP.Domain/scripts/validate-domain.py
python3 LibraryERP.Infrastructure/scripts/validate-fk-clr-types.py
python3 LibraryERP.Infrastructure/scripts/validate-infrastructure.py
python3 LibraryERP.Infrastructure/scripts/deep-audit-infrastructure.py
dotnet tool restore
dotnet restore ./LibraryERP.sln
dotnet build ./LibraryERP.sln --configuration Release --no-restore
dotnet run --project ./LibraryERP.MigrationsHost/LibraryERP.MigrationsHost.csproj --configuration Release --no-build -- --verify-model
echo "LibraryERP Domain + Infrastructure build and EF model verification succeeded using .NET SDK $SDK_VERSION."
