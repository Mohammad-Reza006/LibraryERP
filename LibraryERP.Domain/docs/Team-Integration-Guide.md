# Team Integration Guide — LibraryERP Domain

## Shared repository layout

```text
LibraryERP/
├── LibraryERP.sln
├── LibraryERP.Domain/          # implemented
├── LibraryERP.Infrastructure/  # planned
├── LibraryERP.Application/     # planned
└── LibraryERP.Web/             # planned
```

This is one four-layer monorepo. `LibraryERP.Domain` is the only implemented project currently included in the root solution. The other three folders contain status/readme placeholders only; they are not fake project files.

## Dependency boundaries

- Domain has no project references.
- Application references Domain.
- Infrastructure references Domain and the Application abstractions that its adapters implement, once those contracts are designed.
- Web is the composition root and wires Application and Infrastructure together.

Do not add references prematurely. Create each actual project, agree on its contracts, add it to `LibraryERP.sln`, and verify it targets `net8.0`.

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
