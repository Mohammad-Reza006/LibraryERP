# Review notes — LibraryERP Infrastructure overlay

## Confirmed correction
- Removed the CI step that attempted to install `requirements-ci.txt`. That file is not present in this overlay, and the included Python validators use only Python standard-library modules.

## Important application instructions
- This is an OVERLAY, not a standalone full repository. It intentionally relies on pre-existing repository files, including `global.json`, `Directory.Build.props`, `Directory.Build.targets`, `Directory.Packages.props`, `requirements`/schema metadata, and numerous existing Domain source files.
- Do not copy this ZIP's contents into an empty folder and expect it to build.
- Merge into a clean, current checkout of the exact repository baseline used to generate this overlay. Review all modified files before accepting replacements.
- The overlay intentionally modifies Domain files as well as adding Infrastructure, a MigrationsHost, solution/build/CI files. It is not limited to the `LibraryERP.Infrastructure` directory.
- Application and Web are not implemented by this overlay. The repository validation metadata explicitly describes them as reserved/unimplemented.
- No EF migration is included. Do not run `dotnet ef database update` or apply a fresh Initial migration to an existing v0.4 database. Read `LibraryERP.Infrastructure/docs/Migration-SQL-Exceptions.md` first.

## Verification limitation
The supplied repository archive is RAR5. The current review environment has no RAR extraction executable, so its contents could not be unpacked for a file-by-file comparison. The overlay's own report claims 93 additions, 17 modifications, and zero deletions against that archive, but those claims could not be independently verified here.
The environment also has no .NET SDK, so a real `dotnet restore`, Release build, EF model verification, and runtime/database integration test were not performed. Static PASS reports included in the ZIP are supplied artifacts, not proof that this merged checkout builds in this environment.

## Required verification after merge
From the repository root, install .NET 8 SDK and Python 3, then run:
- `python scripts/validate-repository.py`
- `python LibraryERP.Domain/scripts/validate-domain.py`
- `python LibraryERP.Infrastructure/scripts/validate-fk-clr-types.py`
- `python LibraryERP.Infrastructure/scripts/validate-infrastructure.py`
- `python LibraryERP.Infrastructure/scripts/deep-audit-infrastructure.py`
- `dotnet tool restore`
- `dotnet restore LibraryERP.sln`
- `dotnet build LibraryERP.sln --configuration Release`
- `dotnet run --project LibraryERP.MigrationsHost/LibraryERP.MigrationsHost.csproj --configuration Release -- --verify-model`

Only after all checks pass should the branch be committed and pushed. Database migrations and deployment require a separate controlled review.
