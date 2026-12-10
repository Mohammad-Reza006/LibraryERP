# Phase 9 — LibraryERP.Domain implementation and validation report

## Result

A complete persistence-independent `LibraryERP.Domain` .NET 8 class-library baseline has been generated from the final LibraryERP v0.4 SQL source and final status/type dictionary.

## Source provenance

| Source | SHA-256 |
|---|---|
| `LibraryERP_v0.4_Create_All_Tables_Phase8.sql` | `7e037c765f75636bcef6134106824df00bfe968b38f9c47e0bd5ed29e689b535` |
| `LibraryERP_v0.4_Status_Type_Dictionary_Final.md` | `febe30127a0e84271234478af36ccdad72bfb0b7ea86632dfd24e0b59688f72e` |
| `LibraryERP_v0.4_Final_Database_Audit_Report.md` | `e445eda5e3105ea87467ab43afb6a29da5dd134c0b701c9b6459ef09023ae47c` |

Exact source copies are included under `docs/source/`.

## Generated deliverable

| Artifact | Count / value |
|---|---:|
| Entity classes | 67 |
| SQL scalar columns mapped | 553 |
| Active SQL foreign keys | 117 |
| Dependent and inverse navigation declarations | 234 |
| Byte-backed enums from final dictionary | 35 |
| Gender enum | 1 |
| Total enum files | 36 |
| Common domain marker interfaces | 4 |
| Target framework | `net8.0` |
| EF Core package references in Domain | 0 |

### Common interfaces

- `ITenantOwned`
- `IGlobalOrTenantScoped`
- `ISoftDeletable`
- `IConcurrencyTracked`

### C# mappings

- `uniqueidentifier` → `Guid`
- `bigint` → `long`
- `int` → `int`
- `smallint` → `short`
- `tinyint` → `byte` or the explicit byte-backed enum
- `bit` → `bool`
- `decimal(p,s)` → `decimal`
- `datetime2(3)` → `DateTime`
- `date` → `DateOnly`
- `rowversion` → `byte[]`
- `char`/`nchar`/`varchar`/`nvarchar` → `string`

The `platform.Tenants.Status` field intentionally remains `byte` because the final dictionary does not define the names for values 1–4. The 35 dictionary enums are the adopted v0.4 mappings, but must be reconciled with existing team API/frontend/C# definitions before production use.

## Static validation completed

The included `scripts/validate-domain.py` ran successfully and verified:

- 67 entity classes exist and each maps to one SQL table.
- 553 SQL columns have corresponding C# properties with expected CLR type and nullability.
- All 117 active FK names have dependent and inverse navigation markers.
- No duplicate public property names were detected.
- All 36 enum files exist, are `byte`-backed, and match the dictionary's numeric values.
- Marker interfaces match tenant scope, soft-delete and rowversion columns.
- The project targets `net8.0` and has no EF Core dependency.
- The solution references the root-level `LibraryERP.Domain.csproj` correctly.
- Pygments C# lexical scan reported zero lexical error tokens.

The static validation report is `docs/Static-Validation-Report.json`.

## Build limitation

The environment used to generate this package does not have the .NET SDK (`dotnet`) installed. Therefore **`dotnet restore` and `dotnet build` were not executed here**. Lexical/static checks do not prove Roslyn compilation. Run `build.ps1` on Windows or `build.sh` on Linux/macOS/WSL with the .NET 8 SDK installed. Treat the build as pending until it succeeds on a developer machine or CI.

## Architecture boundary

This package contains the Domain project only. EF Core mappings, DbContext, migrations, SQL defaults, precision, indexes, CHECK constraints and SQL Server specifics belong to `LibraryERP.Infrastructure`. Use `docs/Infrastructure-Handoff.md`, `docs/Entity-Relationship-Matrix.md`, and `docs/Sql-Persistence-Catalog.md` as implementation inputs. The SQL source remains authoritative.

No aggregate roots or value objects were guessed. Their boundaries require workflow-level design rather than a table-by-table conversion.

## Database runtime verification caveat

This C# model is generated from the final v0.4 SQL script. It does not independently prove that the final SQL script has been executed and verified by SQL Server. Complete SQL Server metadata/behavior verification remains a separate database acceptance step.
