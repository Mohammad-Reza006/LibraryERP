# LibraryERP.Domain — .NET 8

The shared, persistence-independent Domain class library for the LibraryERP solution. This project is one of four application layers and is the first layer implemented in the shared repository.

## Current implementation

- 67 C# entity classes matching the 67 approved v0.4 SQL tables.
- 553 mapped scalar columns with SQL-compatible CLR types and nullability.
- 36 byte-backed enums: 35 status/type enums from the final v0.4 dictionary plus the approved CRM `Gender` enum.
- 117 active SQL foreign-key relationships represented by dependent and inverse CLR navigation properties.
- Four small domain marker interfaces: `ITenantOwned`, `IGlobalOrTenantScoped`, `ISoftDeletable`, and `IConcurrencyTracked`.
- Entity inventory, relationship matrix, SQL-to-C# type mapping, persistence catalog, schema snapshot, review reports, and Infrastructure handoff.
- No EF Core dependency, persistence annotations, DbContext, migrations, repositories, DTOs, or database connections.

## Build from the repository root

Requires the **.NET 8 SDK**. From the `LibraryERP` repository root:

```powershell
python .\LibraryERP.Domain\scripts\validate-domain.py
dotnet restore .\LibraryERP.sln
dotnet build .\LibraryERP.sln --configuration Release --no-restore
```

The repository-root `global.json`, `Directory.Build.props`, and `Directory.Build.targets` enforce the `net8.0` target. Use the root `build.ps1` or `build.sh` to run the full repository checks.

## Architecture boundaries

- **Domain** contains business entities, fixed-code enums, and domain contracts. It has no project references.
- **Application** will contain use cases, commands/queries, authorization orchestration, and workflow coordination.
- **Infrastructure** will contain EF Core 8 mappings, DbContext, migrations, SQL Server integration, and technical implementations.
- **Web** will contain ASP.NET Core endpoints and application composition.

The three latter projects are not implemented yet. Do not duplicate Domain entities inside them. Their project references will be added when each layer is implemented and reviewed.

## Important modeling notes

- SQL defaults, precision/scale, max lengths, fixed-length CHAR columns, identity generation, GUID defaults, CHECK constraints, filtered indexes, and rowversion behavior belong in Infrastructure Fluent API, not in Domain property initializers.
- Configure all relationships explicitly from `docs/Entity-Relationship-Matrix.md`; do not rely only on EF Core conventions. The schema contains composite alternate-key relationships and multiple relationships between the same entity types.
- Keep API DTOs separate from Domain entities. Do not serialize entity navigation graphs directly from Web endpoints.
- Validate state transitions in Domain/Application; SQL CHECK constraints only validate allowed persisted values.
- `DateTime` fields suffixed `Utc` must be handled as UTC by Application/Infrastructure. SQL Server does not persist `DateTime.Kind`.
- Seven `rowversion` properties implement `IConcurrencyTracked`; Infrastructure must configure `.IsRowVersion()`.
- `platform.Tenants.Status` remains `byte` because the names for SQL values 1–4 were not supplied in the final dictionary. Do not invent a `TenantStatus` enum.
- The 35 dictionary-based enum mappings were adopted for v0.4 but were not reconciled against any pre-existing API/frontend/C# constants. Compare them before production deployment; do not silently renumber values.
- Aggregate roots and value objects are not assigned speculatively. Their boundaries require workflow-level design and should not be inferred simply from tables.

## Source provenance

Generated from the exact v0.4 SQL and dictionary files in `docs/source/`. Their SHA-256 hashes, counts, and static validation results are recorded in `docs/Static-Validation-Report.json`.

Fulfillment note: `Order.FulfillmentMethod` and `OrderFulfillment.FulfillmentType` share the `FulfillmentMethod` CLR enum to satisfy their composite EF foreign key. The SQL column remains named `FulfillmentType` and the persisted `tinyint` values remain 1/2. See `docs/Fulfillment-Enum-Compatibility.md`.
