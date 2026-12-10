# LibraryERP

**A single shared .NET 8 solution for the LibraryERP team.** The repository is organized into four application layers: Domain, Infrastructure, Application, and Web. The redesigned Domain project is the first implemented component; the other three folders are reserved for their later implementation.

## Repository status

| Layer | Status | Project in solution |
|---|---|---|
| `LibraryERP.Domain` | Implemented and statically reviewed | Yes |
| `LibraryERP.Infrastructure` | Planned; not yet implemented | No |
| `LibraryERP.Application` | Planned; not yet implemented | No |
| `LibraryERP.Web` | Planned; not yet implemented | No |

This is intentionally one monorepo. Teammates should clone this repository once and work in feature branches. Do not create a separate Domain repository and do not duplicate Domain entities in the other layers.

## Fixed technology baseline — .NET 8 only

- Target framework: `net8.0` only.
- C# language version: 12.0.
- SDK resolver: .NET SDK `8.0.400`, rolling forward only within the .NET 8 feature band.
- EF Core package family for the planned Infrastructure layer: centrally pinned to `8.0.34`.
- `Directory.Build.targets` rejects non-`net8.0` projects and multi-targeting.
- No project may silently upgrade to .NET 9 or .NET 10.

Install the .NET 8 SDK, Git, Python 3, and the small static-validation dependency. From the repository root, run:

```powershell
python -m pip install --requirement .\requirements-ci.txt
.\build.ps1
```

Or on Linux/macOS/WSL:

```bash
python3 -m pip install --requirement ./requirements-ci.txt
./build.sh
```

## Domain implementation

The Domain project contains:

- 67 entity classes for the approved v0.4 schema.
- 553 scalar properties.
- 36 byte-backed enums.
- 117 active SQL foreign-key relationships represented by 234 navigation properties.
- Four domain marker interfaces.
- SQL schema provenance, relationship matrix, mapping catalog, modeling decisions, and review reports.

Domain has **no EF Core, SQL Server, DbContext, migration, repository, DTO, or connection-string dependency**. Its project file has no NuGet package references.

Run the Domain-specific validator:

```powershell
python .\LibraryERP.Domain\scripts\validate-domain.py
```

## Repository build and validation

The root build scripts:

1. Resolve and verify the .NET 8 SDK using `global.json`.
2. Restore `LibraryERP.sln`.
3. Build the complete current solution in Release mode.
4. Run the static Domain/schema validator.

GitHub Actions runs these checks for pushes and pull requests to `main`.

## Team collaboration

1. `main` is the shared integration branch. Use feature branches for development.
2. Open pull requests for shared code changes; do not push directly to `main` after branch protection is enabled.
3. Domain entity, enum, or relationship changes require another team member's review.
4. Any SQL schema change must be accompanied by the corresponding Domain/Infrastructure updates and database migration review.
5. Do not change persisted enum numeric values without an approved versioned data migration.
6. Keep API DTOs in Application/Web, and EF Core mapping in Infrastructure—not Domain.

See [CONTRIBUTING.md](CONTRIBUTING.md) and [repository structure](docs/architecture/Repository-Structure.md).

## Create the GitHub repository

Recommended remote: **`Mohammad-Reza006/LibraryERP`**, private, default branch `main`. Create it empty (do not initialize it with a README, `.gitignore`, or license). Then publish this folder with:

```powershell
.\publish-to-github.ps1 -RemoteUrl "https://github.com/Mohammad-Reza006/LibraryERP.git"
```

The publishing script refuses to overwrite an existing local repository or push over an existing remote branch. GitHub repository creation and teammate access invitations are performed in GitHub's web interface; see `docs/github/Repository-Setup.md`.

## Lifecycle notice

This repository remains on .NET 8 because that is the team's fixed constraint. Microsoft ended .NET 8 support on November 10, 2026; the final patch is `8.0.34`. That means this baseline no longer receives Microsoft security or servicing updates. This risk is recorded, not overridden. Any future framework upgrade requires a separate explicit team decision.
