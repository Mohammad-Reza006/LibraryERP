# LibraryERP — shared .NET 8 solution

This is one monorepo for the four application layers. Domain and Infrastructure are implemented in this foundation package; Application and Web remain reserved for later development. A tooling-only MigrationsHost is included for EF CLI and model verification.

| Project/folder | State |
|---|---|
| `LibraryERP.Domain` | Implemented; persistence-independent |
| `LibraryERP.Infrastructure` | Implemented; EF Core 8 SQL Server persistence |
| `LibraryERP.Application` | Foundation for CQRS contracts, DTO conventions, and validation |
| `LibraryERP.Web` | ASP.NET Core API composition root with health and OpenAPI |
| `LibraryERP.MigrationsHost` | Tooling-only EF startup/verifier, not a fifth business layer |

## Fixed framework policy

- Every project targets `net8.0` only.
- C# language version 12.0.
- Root `global.json` selects .NET SDK 8.0.400 and rolls forward only within the .NET 8 feature band.
- EF Core SQL Server / Design / `dotnet-ef` are pinned to 8.0.34.
- `Directory.Build.targets` rejects non-net8 targets and multi-targeting.
- Package versions are centrally managed in `Directory.Packages.props`.

**Support notice:** .NET 8 reached end of support on November 10, 2026. This project remains on .NET 8 because it is the explicit team constraint; this creates security/servicing risk for production deployment. No upgrade has been made.

## Build and verification

Install .NET 8 SDK, Python 3 and the CI validation dependency. From the repository root run:

```powershell
python -m pip install --requirement .\requirements-ci.txt
.\build.ps1
```

The root build performs all static validators, local `dotnet-ef` tool restore, NuGet restore, Release compilation and runtime EF model verification without connecting to SQL Server.

## Approved v0.4 mapping inventory

67 tables/entities, 553 scalar properties, 67 primary keys, 117 SQL foreign keys, 26 EF alternate keys, 35 SQL UNIQUE-to-EF-index mappings, 24 standalone indexes (59 EF indexes total), 109 CHECK constraints, 81 SQL defaults, 60 identity columns, eight assigned composite-PK properties, seven rowversions and 36 enum-backed properties.

The fulfillment fields `Orders.FulfillmentMethod` and `OrderFulfillments.FulfillmentType` use the shared CLR enum `FulfillmentMethod`; the SQL column names and stored tinyint values are unchanged. The nullable FileAssets principal key is handled using a FileAssetId-based EF navigation while the database retains the stronger composite tenant FK. Read `LibraryERP.Infrastructure/docs/Migration-SQL-Exceptions.md` before migrations.

## Database/migration safety

No migration is included. EF Core 8 cannot retain names for 81 SQL default constraints in model metadata; migration names must be aligned with the SQL defaults catalog. The 35 unique-only SQL constraints are represented by EF unique indexes and may need custom DDL for object-type parity. Do not run `database update` or apply a fresh initial migration to the existing v0.4 database without a controlled baseline.
