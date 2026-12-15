# LibraryERP.MigrationsHost

Tooling-only executable used as the EF CLI startup assembly until the ASP.NET Core Web host is implemented. It is not a fifth application layer.

It provides:

- `LibraryErpDesignTimeDbContextFactory`, which reads `LIBRARYERP_DESIGN_TIME_CONNECTION` for `dotnet ef` commands. The connection string is never committed.
- `--verify-model`, a runtime EF metadata check that builds `DbContext.Model` but does not connect to SQL Server.

From the repository root:

```powershell
dotnet run --project .\LibraryERP.MigrationsHost\LibraryERP.MigrationsHost.csproj --configuration Release -- --verify-model
```

Expected verified model: 67 entities, 553 scalar properties, 67 primary keys, 26 alternate keys, 117 relationships, 59 indexes, 45 unique indexes, 109 CHECK constraints, 81 SQL defaults, 60 identity columns, seven rowversions, 36 enum properties and zero shadow properties. Special checks cover fulfillment key CLR compatibility, the nullable FileAsset unique index, Role nullable unique index, and the FileAsset PK-based navigation.
