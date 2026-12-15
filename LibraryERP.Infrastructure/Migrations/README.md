# EF Core 8 migrations — LibraryERP v0.4

No generated migration is committed. This package provides the DbContext, EF Core 8 configurations, design-time factory and metadata verifier; migrations must be scaffolded and reviewed locally with the .NET 8 SDK.

## Build and verify first

From the repository root:

```powershell
python -m pip install --requirement .\requirements-ci.txt
dotnet tool restore
dotnet restore .\LibraryERP.sln
dotnet build .\LibraryERP.sln --configuration Release --no-restore
dotnet run --project .\LibraryERP.MigrationsHost\LibraryERP.MigrationsHost.csproj --configuration Release --no-build -- --verify-model
```

The verifier does not connect to SQL Server. Require it to pass before scaffolding migrations.

## Design-time connection

Set a local environment variable; never commit a connection string or password:

```powershell
$env:LIBRARYERP_DESIGN_TIME_CONNECTION = "<your-local-SQL-Server-connection-string>"
dotnet ef migrations add InitialV04 --project .\LibraryERP.Infrastructure\LibraryERP.Infrastructure.csproj --startup-project .\LibraryERP.MigrationsHost\LibraryERP.MigrationsHost.csproj --output-dir Migrations
```

## Required SQL/EF migration exceptions

Read `../docs/Migration-SQL-Exceptions.md` before accepting a generated migration.

1. `FK_VideoEvidence_FileTenant` is physically composite in SQL: `(TenantId, FileAssetId)` -> `(TenantId, FileAssetId)`. EF navigation metadata uses `FileAssetId` -> `FileAssetId` because principal `FileAssets.TenantId` is nullable and cannot be an EF alternate-key member. Replace the scaffolded one-column FK operation with the exact composite SQL FK. Do not leave both constraints.
2. EF Core 8 maps all 81 SQL default expressions but does not keep source default constraint names in model metadata. Align the names in generated migration operations using `docs/Sql-Defaults-Catalog.json`.
3. The 35 non-principal SQL UNIQUE constraints are represented by EF unique indexes. Uniqueness is enforced, but generated DDL object type differs; customize if exact SQL UNIQUE constraint object type is required.
4. The nullable unique indexes `UQ_Roles_Tenant_Code` and `UQ_FileAssets_Tenant_Id` must remain unfiltered (`HasFilter(null)`).

## Existing database safety

The approved SQL script is a fresh-deployment script. Do not apply a fresh Initial migration to a database already created from that SQL script without a deliberate migration baseline and an exact metadata comparison. Do not run `database update` as part of the infrastructure source upload.
