# LibraryERP.Infrastructure — .NET 8 / EF Core 8

SQL Server persistence implementation for the approved LibraryERP v0.4 schema. It references `LibraryERP.Domain`; Domain remains free of EF Core and SQL client packages.

## Included capabilities

- .NET 8 (`net8.0`) and C# 12.0.
- EF Core SQL Server provider `8.0.34`, centrally versioned.
- `LibraryErpDbContext` with 67 DbSet properties and configuration assembly scanning.
- 67 explicit `IEntityTypeConfiguration<T>` classes.
- 553 explicit SQL column mappings, including type, column name, nullability, string length/Unicode/fixed-length facets, decimal precision, and datetime precision.
- 67 primary keys, 26 non-nullable alternate keys and 117 relationship declarations.
- 109 CHECK constraints.
- 35 SQL UNIQUE rules represented as EF unique indexes plus 24 standalone SQL indexes: 59 EF indexes total.
- 81 SQL default expressions, 60 identity columns, eight `ValueGeneratedNever()` composite PK properties, seven rowversion fields, and 36 enum-to-byte conversions.
- Explicit `DeleteBehavior.NoAction` on all 117 relationships.
- `ForeignKeyIndexConvention` removed so EF does not synthesize 79 indexes absent from the reviewed SQL index design.
- Nullable unique indexes for Roles and FileAssets explicitly use `.HasFilter(null)`.
- Dependency-injection extension, design-time factory, and EF metadata verifier.

## Fulfillment enum compatibility

`Order.FulfillmentMethod` and `OrderFulfillment.FulfillmentType` use one CLR enum, `FulfillmentMethod`, because the SQL composite FK requires matching values and EF requires matching CLR key types. The child property/SQL column name `FulfillmentType` is preserved. No persisted numeric values changed. See `LibraryERP.Domain/docs/Fulfillment-Enum-Compatibility.md`.

## Special nullable FileAsset relationship

`files.FileAssets.TenantId` is nullable, so it cannot be part of an EF alternate key. The EF `VideoEvidenceClip.FileAsset` navigation uses globally unique `FileAssetId` -> `FileAssetId` primary key. The physical database must retain the stronger composite tenant FK `(TenantId, FileAssetId)` -> `(TenantId, FileAssetId)` through the documented custom migration operation. Read `docs/Migration-SQL-Exceptions.md` before migrations.

## Register in Web / composition root

```csharp
using LibraryERP.Infrastructure.DependencyInjection;

builder.Services.AddLibraryErpInfrastructure(
    builder.Configuration.GetConnectionString("LibraryERP")!);
```

Infrastructure does not load `appsettings.json` or store connection credentials. `LibraryERP.MigrationsHost` is a tooling-only project, not a fifth application layer.

## Build and validate

From the repository root, install the validator dependency, then run:

```powershell
python -m pip install --requirement .\requirements-ci.txt
.\build.ps1
```

The root build script checks the .NET 8 SDK, validates Domain and Infrastructure metadata, restores `dotnet-ef`, restores NuGet, builds Release, and runs the EF model verifier without opening a SQL connection.

## Migration status

No migration has been generated. EF Core 8 maps the 81 SQL default expressions but does not retain their source constraint names in model metadata. Align names manually using `docs/Sql-Defaults-Catalog.json`. The 35 SQL UNIQUE rules represented as EF indexes preserve uniqueness but can differ in SQL DDL object type; customize migrations if exact UNIQUE constraint type is a requirement. Never apply an initial migration directly to an existing v0.4 database without a controlled baseline.
