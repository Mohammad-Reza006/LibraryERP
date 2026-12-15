# Migration exceptions — LibraryERP v0.4 / EF Core 8

This document records physical SQL metadata that EF Core 8 does not represent exactly in the current model. It is mandatory reading before generating or applying a migration.

## 1. `FK_VideoEvidence_FileTenant`: SQL composite FK, EF PK navigation

The source SQL defines:

- Dependent: `devices.VideoEvidenceClips(TenantId, FileAssetId)`
- Principal: `files.FileAssets(TenantId, FileAssetId)`
- Constraint: `FK_VideoEvidence_FileTenant`

`files.FileAssets.TenantId` is nullable because global/shared files are allowed. EF Core key properties must be non-nullable, so `(TenantId, FileAssetId)` cannot be an EF alternate key. The EF navigation therefore uses the globally unique `FileAssetId` primary key, while the approved database must retain the stronger composite tenant foreign key.

When scaffolding a migration, replace the generated one-column operation for `FK_VideoEvidence_FileTenant` with this composite operation (after the referenced unique candidate has been created):

```csharp
migrationBuilder.AddForeignKey(
    name: "FK_VideoEvidence_FileTenant",
    schema: "devices",
    table: "VideoEvidenceClips",
    columns: new[] { "TenantId", "FileAssetId" },
    principalSchema: "files",
    principalTable: "FileAssets",
    principalColumns: new[] { "TenantId", "FileAssetId" },
    onDelete: ReferentialAction.NoAction);
```

Do not create both a one-column FK and the composite FK. The model snapshot describes the PK-based navigation; preserve the physical composite FK as a deliberate custom migration operation. Never drop tenant equality enforcement.

## 2. Nullable SQL UNIQUE rules

The source SQL has two nullable unique rules:

- `security.Roles.UQ_Roles_Tenant_Code(TenantId, Code)`
- `files.FileAssets.UQ_FileAssets_Tenant_Id(TenantId, FileAssetId)`

Both EF unique indexes explicitly call `.HasFilter(null)`. The SQL Server provider conventionally adds an `IS NOT NULL` filter to unique indexes with nullable columns; that would alter uniqueness for NULL tenant values. Keep both null-filter overrides.

## 3. Named SQL DEFAULT constraints

The source SQL defines 81 named DEFAULT constraints. EF Core 8 maps the SQL expressions but does not retain those names in model metadata. The complete names and expressions are preserved in `docs/Sql-Defaults-Catalog.json` and the authoritative SQL. Align the names manually in migrations; do not use EF Core 10 named-default APIs in this .NET 8 project.

## 4. SQL UNIQUE constraints represented as EF indexes

The 61 SQL UNIQUE constraints are represented as 26 non-nullable EF alternate keys (where an EF relationship needs the key) and 35 EF unique indexes. The EF index preserves uniqueness and the database name but migration DDL can create a unique index rather than a SQL UNIQUE constraint object. Customize migration operations where exact object-type parity is a deployment requirement. The FileAssets unique candidate must exist before recreating the composite VideoEvidence FK.

## 5. Existing database baseline

Do not run an initial migration against a database already created by the complete v0.4 SQL script without a controlled migration baseline. Source upload and migration deployment are separate operations.
