# Initial GitHub repository bootstrap report

## Repository intent

One private monorepo is prepared for `Mohammad-Reza006/LibraryERP`. It contains the four requested layer folders. Only Domain is currently implemented and included as an actual `.csproj` in `LibraryERP.sln`.

## Repository layout

- `LibraryERP.Domain/` — implemented; 67 entities, 553 scalar mappings, 36 enums, 117 foreign keys.
- `LibraryERP.Infrastructure/` — reserved README; no fake `.csproj`.
- `LibraryERP.Application/` — reserved README; no fake `.csproj`.
- `LibraryERP.Web/` — reserved README; no fake `.csproj`.

The root solution has exactly one project entry at this stage: `LibraryERP.Domain/LibraryERP.Domain.csproj`. The other layer projects will be added when their real implementations are ready.

## .NET 8 enforcement

- All existing project files target `net8.0`.
- `global.json` pins SDK `8.0.400` and rolls forward only within the .NET 8 feature band.
- `Directory.Build.targets` rejects non-`net8.0` targets and multi-targeting.
- `Directory.Packages.props` pins the planned EF Core family to `8.0.34`.
- PowerShell/Bash build scripts reject SDK versions outside the 8.x line.

## Validation results

- Repository structure validator: `PASS_REPOSITORY_STRUCTURE`.
- Domain validator: `PASS_DEEP_STATIC_SOURCE_CHECKS`.
- Domain entities: 67.
- SQL scalar columns: 553.
- Active foreign keys: 117.
- Dependent/inverse navigations: 234.
- Enums: 36.
- C# lexical errors: 0.
- EF Core dependencies in Domain: 0.
- Secret-pattern scan: no matching credentials found.
- Root solution/project path and project XML: verified.
- GitHub Actions YAML: parsed successfully.

## SQL provenance

`LibraryERP.Domain/docs/source/LibraryERP_v0.4_Create_All_Tables_Phase8.sql` SHA-256:

`7e037c765f75636bcef6134106824df00bfe968b38f9c47e0bd5ed29e689b535`

Matches the schema model's recorded source hash.

## Not yet executed

The build environment used to assemble this package has no .NET SDK. Therefore `dotnet restore` and `dotnet build` have not been executed. The GitHub Actions workflow will perform those checks after the first push, and the local publisher runs the .NET 8 build before committing.

## GitHub publication status

The authenticated GitHub account is `Mohammad-Reza006`; the connected account currently exposes no repositories. The available GitHub actions do not include repository creation or collaborator-invitation operations. Thus the remote repository has **not** been created or pushed by this package-generation process.

Create an empty private repository named `LibraryERP` at `https://github.com/new`, then run `publish-to-github.ps1` from this folder with the HTTPS clone URL. The script validates the package, builds with .NET 8, refuses a non-empty remote, initializes `main`, pushes without force, and checks that remote `main` matches local HEAD.

After first push, invite teammates with Write access and configure `main` branch protection to require PR approval and the `validate-and-build` CI check.
