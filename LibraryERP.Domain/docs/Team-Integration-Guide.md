# Team Integration Guide — LibraryERP Domain

## Shared repository layout

```text
LibraryERP/
├── LibraryERP.sln
├── LibraryERP.Domain/
├── LibraryERP.Application/
├── LibraryERP.Infrastructure/
├── LibraryERP.Web/
├── LibraryERP.MigrationsHost/
├── LibraryERP.Application.Tests/
└── LibraryERP.Web.Tests/
```

This is one monorepo. All seven projects are included in the root solution.

## Dependency boundaries

- Domain has no project references.
- Application references Domain.
- Infrastructure references Domain only.
- Web is the composition root and wires Application and Infrastructure together.
- MigrationsHost references Infrastructure; each test project references its corresponding production project.

The repository validator enforces this graph and the `net8.0` target for each project.

## Team collaboration rules

1. Do not generate duplicate entities or enums in Application, Infrastructure, or Web.
2. Changes to shared Domain entities, enums, tenant ownership, or relationships require another teammate's review.
3. A schema-affecting change must include the corresponding SQL design, Domain changes if needed, Infrastructure mappings, and a reviewed migration.
4. Do not change persisted enum numeric values without an explicit versioned data migration.
5. Do not add EF Core packages, persistence attributes, DbContext, migrations, repositories, DTOs, or connection strings to Domain.
6. Do not return Domain entity graphs directly from Web endpoints; use Application DTOs/contracts.
7. Never bypass tenant authorization merely because an entity implements `ITenantOwned`.
8. Configure composite and multiple FKs explicitly in Infrastructure; do not allow accidental shadow FK properties.
9. Keep the root solution target at .NET 8 only. Do not multi-target.

## Build and validate

From the repository root, using the .NET 8 SDK and Python 3:

```powershell
python .\scripts\validate-repository.py
python .\LibraryERP.Domain\scripts\validate-domain.py
dotnet restore .\LibraryERP.sln
dotnet build .\LibraryERP.sln --configuration Release --no-restore
```

Or run `./build.ps1` / `./build.sh` from the repository root.
