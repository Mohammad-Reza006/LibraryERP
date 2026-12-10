# Contributing to LibraryERP

This repository contains the shared four-layer LibraryERP solution. Domain is implemented first; Infrastructure, Application, and Web will be added as real projects in the same repository.

## Branch model

- `main`: protected integration branch; keep it buildable.
- `feature/<area>/<short-description>`: features and new layer implementation.
- `fix/<area>/<short-description>`: corrections.

Do not commit directly to `main` once branch protection is enabled. Open a pull request and wait for required CI checks and review.

## Before opening a pull request

1. Keep every project at `net8.0`; do not multi-target or upgrade frameworks.
2. Keep C# at language version 12.0 unless the team explicitly approves a repository-wide change.
3. Do not add EF Core, SQL client, persistence annotations, migrations, repositories, or connection strings to Domain.
4. Do not duplicate Domain entities/enums/contracts in Infrastructure, Application, or Web.
5. Do not change persisted enum numeric values without an approved, versioned database/data migration.
6. When changing Domain mappings, update the entity inventory, relationship matrix, SQL-to-C# type mapping, persistence catalog, and validation evidence.
7. When changing the database schema, coordinate the SQL source, Domain model, Infrastructure Fluent API, and migration as one reviewed change.
8. Keep pull requests focused and include why the change is needed, the affected SQL/business contract, and validation results.

## Local checks

From the repository root, using the .NET 8 SDK and Python 3:

```powershell
python -m pip install --requirement .\requirements-ci.txt
python .\scripts\validate-repository.py
python .\LibraryERP.Domain\scripts\validate-domain.py
dotnet restore .\LibraryERP.sln
dotnet build .\LibraryERP.sln --configuration Release --no-restore
```

Or run `./build.ps1` / `./build.sh`.

## Review expectations

- Changes to shared entities, enums, tenant ownership, or relationships require at least one other team member's review.
- Reviewers must check SQL/schema alignment and backwards compatibility, not only C# syntax.
- Do not merge when CI fails or when a schema-affecting change lacks its migration/database review.
