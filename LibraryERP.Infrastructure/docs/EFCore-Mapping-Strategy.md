# EF Core 8 mapping strategy — LibraryERP v0.4

## Framework and packages

- Target framework: `net8.0` only.
- C# language version: 12.0.
- SQL Server EF Core provider: `8.0.34`.
- EF Core Design: `8.0.34` (private to MigrationsHost).
- Local `dotnet-ef`: `8.0.34`.
- Package versions are centrally pinned in the repository-root `Directory.Packages.props`.

## Model inventory

| Item | Count |
|---|---:|
| Tables / entity configurations | 67 |
| Scalar SQL columns | 553 |
| Primary keys | 67 |
| SQL foreign keys / EF relationships | 117 |
| Non-nullable EF alternate keys | 26 |
| SQL UNIQUE rules represented as EF unique indexes | 35 |
| Standalone SQL indexes | 24 |
| EF model indexes total | 59 |
| CHECK constraints | 109 |
| SQL default expressions | 81 |
| IDENTITY columns | 60 |
| Application-assigned numeric PK properties | 8 |
| RowVersion tokens | 7 |
| Enum-to-byte conversions | 36 fields / 35 distinct CLR enum types |

## Keys and relationships

- All 67 primary keys preserve source component order and PK constraint names.
- 26 non-nullable SQL UNIQUE candidates used as EF relationship principal keys are mapped as alternate keys.
- 35 remaining SQL UNIQUE constraints are mapped as EF unique indexes.
- All 117 relationships have explicit navigations, inverse collections, FK/principal-key declarations, constraint names and `DeleteBehavior.NoAction`.
- 116 relationships use the exact SQL dependent/principal column sets. One documented override (`FK_VideoEvidence_FileTenant`) is required because `files.FileAssets.TenantId` is nullable and EF keys cannot contain nullable properties. EF navigation uses the globally unique `FileAssetId` primary key; SQL retains the physical composite tenant FK. See `Migration-SQL-Exceptions.md`.
- No shadow FK properties are intended; the runtime verifier requires zero shadow properties.

## Nullable SQL UNIQUE behavior

`security.Roles.UQ_Roles_Tenant_Code(TenantId, Code)` and `files.FileAssets.UQ_FileAssets_Tenant_Id(TenantId, FileAssetId)` contain nullable tenant IDs. Both EF unique indexes explicitly use `.HasFilter(null)` so the SQL Server provider does not add an `IS NOT NULL` filter that would change the approved uniqueness behavior.

## Index convention

The 59 reviewed EF indexes comprise 35 unique indexes representing SQL UNIQUE rules and 24 standalone SQL indexes. The SQL schema does not index every FK. EF's `ForeignKeyIndexConvention` would add 79 unreviewed index candidates, so the context removes this convention. Future FK indexes must be added explicitly after workload/query-plan review.

All 24 standalone SQL indexes preserve name, key column order, ASC/DESC direction, uniqueness, filter predicate and INCLUDE columns.

## Column mapping and value generation

- All 553 scalar properties explicitly map SQL column names and types.
- Nullability and requiredness are explicitly configured.
- String maximum length, Unicode/fixed-length facets, decimal precision and `datetime2(3)` precision are preserved.
- 36 enum-backed columns are explicitly converted to SQL `tinyint` via `.HasConversion<byte>()`; `platform.Tenants.Status` remains `byte` rather than an invented enum.
- 60 IDENTITY properties use `.UseIdentityColumn(1, 1)`.
- Eight non-identity numeric composite PK properties use `.ValueGeneratedNever()`.
- Seven rowversion fields use `.IsRowVersion()`.
- All 81 SQL defaults use EF Core 8 `.HasDefaultValueSql(expression)`.

## EF Core 8 limitations / migration requirements

- EF Core 8 does not retain named SQL DEFAULT constraint names in model metadata. The 81 names and expressions are retained in `Sql-Defaults-Catalog.json`; align names manually in migrations.
- 35 SQL UNIQUE constraints are EF unique indexes. Unique enforcement is retained but DDL object type can differ; customize migrations if the SQL object type must be exactly `UNIQUE` constraint.
- The FileAsset composite tenant FK must be restored by a custom migration operation.
- No migrations, tenant/soft-delete global filters, repository abstractions, retry policies or speculative domain workflows are added here.
