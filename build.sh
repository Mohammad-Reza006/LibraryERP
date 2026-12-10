#!/usr/bin/env bash
set -euo pipefail
ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
command -v dotnet >/dev/null 2>&1 || { echo 'Install the .NET 8 SDK first.' >&2; exit 127; }
command -v python >/dev/null 2>&1 || { echo 'Python 3 is required for static validation.' >&2; exit 127; }
cd "$ROOT" # global.json must control SDK resolution.
SDK_VERSION="$(dotnet --version)"
[[ "$SDK_VERSION" == 8.* ]] || { echo "Wrong SDK '$SDK_VERSION'. LibraryERP accepts only the .NET 8 SDK line." >&2; exit 2; }
python scripts/validate-repository.py
python LibraryERP.Domain/scripts/validate-domain.py
dotnet restore ./LibraryERP.sln
dotnet build ./LibraryERP.sln --configuration Release --no-restore
echo "LibraryERP solution build succeeded using .NET SDK $SDK_VERSION."
