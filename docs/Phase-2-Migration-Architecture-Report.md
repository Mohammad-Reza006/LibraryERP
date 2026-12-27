# Phase 2 — EF Core Migration Baseline Architecture Audit

**Status:** Read-only architecture audit; no migrations or database operations were performed.

## 1. Executive summary

The existing persistence architecture is a suitable starting point for EF Core migrations: `LibraryERP.Infrastructure` owns `LibraryErpDbContext` and is already configured as the migrations assembly, while `LibraryERP.MigrationsHost` is the EF tooling/startup project. The design-time factory reads `LIBRARYERP_DESIGN_TIME_CONNECTION`, and the existing model verifier constructs the EF model without connecting to SQL Server. EF Core, its SQL Server provider, EF Design, and `dotnet-ef` are pinned to 8.0.34.

There are no generated migrations. A first, reviewed C# migration can serve both as the complete v0.4 schema creation for fresh databases and as the migration-history baseline for adopted databases—but the migration's `Up` operations must **not** be executed against a populated v0.4 database. Adoption requires a separate fail-closed schema-equivalence preflight followed by recording that baseline migration as applied.

**Phase 2-B is not ready to begin on the current checkout.** The current branch, `feature/phase-02-ef-migration-baseline`, is at `af594685c046c24df57f12bbc11c30c180393abc`; `origin/main` is at `e2b71c823bfe3b8842cd4f01b45d17d48a8b00c9`. The current branch is an ancestor of `origin/main` and is one commit behind it. Its solution has only three projects and does not include Phase 1's Application, Web, or test projects. The technical lead must approve/synchronize the intended Phase 1 base before implementation; this audit did not switch or update branches.

No live database state, migration history table, or deployed schema was inspected. The schema parity plan below is a design, not a claim that any database has been verified.

## 2. Existing migration inventory

- `LibraryERP.Infrastructure/Migrations/` contains only `README.md`; no C# migration, designer file, or model snapshot exists.
- The infrastructure documentation records 67 tables/entities, 553 scalar columns, 67 primary keys, 117 foreign keys, 61 SQL UNIQUE constraints, 109 CHECK constraints, 24 standalone indexes, 81 SQL defaults, 60 identity columns, and 7 rowversion properties.
- `Sql-Defaults-Catalog.json` contains 81 entries with 81 distinct constraint names.
- `Sql-Persistence-Catalog.json` records 67 primary keys, 61 unique constraints, 109 check constraints, 117 foreign keys, and 24 standalone indexes.
- No source references were found for `Database.Migrate`, `MigrateAsync`, `EnsureCreated`, `EnsureDeleted`, or `__EFMigrationsHistory` in the checked Infrastructure/MigrationsHost source and scripts.
- The existing migration README documents the CLI command for scaffolding `InitialV04` and warns against applying it to an existing v0.4 database without a controlled baseline and metadata comparison.

The counts above describe checked-in schema metadata and EF mappings only. They do not prove that a particular SQL Server database currently has that schema.

## 3. Existing architecture assessment

### Projects and ownership

The current checkout's solution contains only:

- `LibraryERP.Domain`
- `LibraryERP.Infrastructure`
- `LibraryERP.MigrationsHost`

`LibraryERP.Infrastructure` references Domain and the SQL Server EF provider. `LibraryERP.MigrationsHost` references Infrastructure and EF Design. The other four projects expected after Phase 1—Application, Web, Application.Tests, and Web.Tests—are absent from this branch's solution.

`InfrastructureServiceCollectionExtensions` configures `MigrationsAssembly` to the assembly containing `LibraryErpDbContext`. This is `LibraryERP.Infrastructure`, so migrations should remain in that project unless the technical lead approves an architecture change. The MigrationsHost is already an appropriate startup/tooling project; it is not an additional business layer.

### Context creation and model verification

`LibraryErpDesignTimeDbContextFactory` creates `LibraryErpDbContext` for EF CLI operations and requires `LIBRARYERP_DESIGN_TIME_CONNECTION`. It does not itself verify that the supplied connection is safe for the requested operation.

`LibraryERP.MigrationsHost --verify-model` builds the design-time EF model using a placeholder SQL Server connection string. Its code states that it does not open a SQL connection and checks the approved model counts and special mappings. It is a model verifier, not a migration executor or an existing-database schema comparator.

### Framework and tooling

- `global.json` selects SDK `8.0.400`, allows roll-forward within the latest feature band, and disallows prereleases. The installed SDK observed during this audit was `8.0.428`, which is within the selected .NET 8 policy.
- `Directory.Build.props` sets `net8.0`, C# 12, nullable, and implicit usings.
- `Directory.Build.targets` rejects non-`net8.0` and multi-targeted builds.
- Central package management pins the EF Core packages to `8.0.34`; `.config/dotnet-tools.json` pins `dotnet-ef` to `8.0.34` with no roll-forward.
- No migration package or version change is needed for the proposed ownership/discovery design.

## 4. Recommended migration architecture

1. Keep generated migrations and the model snapshot in `LibraryERP.Infrastructure/Migrations`.
2. Use `LibraryERP.MigrationsHost` as both the EF CLI startup project and the location for explicit operational commands such as schema preflight and baseline adoption.
3. Keep `LibraryErpDesignTimeDbContextFactory` as the EF CLI factory. Continue requiring a local environment variable; do not put connection strings in source, settings files, logs, or command-line arguments.
4. Scaffold migrations from the Infrastructure project with MigrationsHost as startup project, for example:

   ```powershell
   dotnet ef migrations add InitialV04 --project .\LibraryERP.Infrastructure\LibraryERP.Infrastructure.csproj --startup-project .\LibraryERP.MigrationsHost\LibraryERP.MigrationsHost.csproj --output-dir Migrations
   ```

5. Review and hand-correct the generated migration before accepting it. The model snapshot describes EF metadata and cannot, by itself, represent all physical SQL object details in the approved schema.
6. For later incremental changes, scaffold named C# migrations using the same project/startup selection, inspect `Up`, `Down`, and the snapshot, then test on isolated SQL Server databases before release.
7. Apply a migration only through a deliberate deployment process after selecting and verifying the target database. Do not have the Web host automatically migrate on startup.

The existing design-time factory and migrations assembly selection are sufficient for ordinary EF migration discovery/scaffolding. They are **not sufficient** for safely adopting an existing database; that requires an explicit preflight/adoption workflow.

## 5. Existing database baseline strategy

### Required behavior

The initial migration must contain the complete v0.4 schema in `Up` so an empty database can be created. For an existing v0.4 database, its schema-creation operations must never run. Once the deployed schema has been proven equivalent, record the initial migration ID in `__EFMigrationsHistory` so later migrations are incremental.

EF Core does not provide a public “mark this migration applied without running `Up`” operation. Therefore Phase 2-B should provide a separate, explicit baseline-adoption command in MigrationsHost. It must not be the default action of `Migrate`, `database update`, model verification, or application startup.

### Proposed fail-closed adoption flow

1. Require an explicit adoption command and a separately named target connection setting (proposed: `LIBRARYERP_BASELINE_CONNECTION`). Do not reuse the design-time connection variable as implicit authorization to adopt.
2. Connect only after explicit invocation. Identify the target server and database in a confirmation/preflight output, and refuse unexpected system databases or an empty/new database.
3. Read SQL Server catalog metadata and compare the live database to the approved v0.4 inventory before writing anything. A mismatch, incomplete inspection, unsupported object, or unverifiable definition must stop adoption with a clear error.
4. Confirm the full baseline's data-level prerequisites: existing rows satisfy all required keys, unique constraints, checks, and foreign keys, and the relevant constraints are enabled and trusted. Do not silently repair or alter data.
5. Confirm that migration history is either absent or consistent. If a history table already exists, reject unexpected migration IDs or versions; do not overwrite or delete history.
6. Only after explicit confirmation and a successful comparison, create the standard EF history table if it is absent and insert the exact initial migration ID and EF product version, in a transaction. This is migration bookkeeping only; it must not issue schema-creation operations from the initial migration.
7. Re-read history and the schema metadata, then report that the baseline is recorded. Any failure must leave the target schema and history unchanged or roll back the history bookkeeping transaction.
8. Subsequent migrations may then be applied normally, after review and target verification.

The baseline command is a future implementation proposal, not an operation performed in this audit. Its history-table DDL/row insertion is not a substitute for schema migration and must be narrowly scoped to EF history metadata.

### Schema-equivalence checklist

The preflight comparator must inspect, in component order and with exact names where present:

- Schemas, tables, columns, SQL types, lengths, precision/scale, nullability, collation/facets where specified, computed definitions, and generated/value-generation behavior.
- All 67 primary keys and their ordered columns.
- All 61 named SQL UNIQUE constraints, their ordered columns, and their actual SQL object types.
- All 117 foreign keys, including dependent/principal object, ordered columns, names, referential actions, enabled/trusted state, and the documented physical composite FK.
- All 109 CHECK constraints, names, definitions, and enabled/trusted state.
- All 24 standalone indexes, including names, uniqueness, key order/direction, INCLUDE columns, and filter definitions.
- All 81 named DEFAULT constraints, exact names and expressions from `Sql-Defaults-Catalog.json`.
- Identity seeds/increments, rowversion columns, and any other generated-column metadata in the approved v0.4 schema.
- Data integrity preconditions that SQL catalog metadata alone cannot establish, such as duplicate candidate keys or orphaned rows where constraints are absent/untrusted.

String/SQL-expression comparison must normalize only harmless formatting differences. It must not discard meaningful operators, casts, literals, order, filters, or constraint names. A human-reviewable mismatch report is required; unknown differences fail closed.

No SQL Server connection or schema inspection was made during this audit.

## 6. Fresh database creation strategy

1. Create a fresh, isolated SQL Server database.
2. Apply the reviewed `InitialV04` C# migration through EF Core migrations. The migration must create all v0.4 objects and EF migration history from scratch.
3. Compare the resulting SQL catalog to the approved v0.4 source inventory and migration exception catalog. Require exact parity for object names, types, definitions, order, and relevant options.
4. Seed only test data required to verify key constraints and tenant boundaries; do not use production data.
5. Test applying a subsequent C# migration and rolling it back where rollback is safe and supported.

This keeps EF C# migrations as the schema-evolution mechanism. Custom SQL may be used inside reviewed C# migration operations where EF Core 8 cannot express the exact physical SQL object, but no SQL-first replacement schema workflow should be introduced.

## 7. Detailed handling of documented SQL exceptions

### 81 named DEFAULT constraints

EF Core 8 retains the 81 SQL expressions in model configuration but does not retain the 81 source constraint names in model metadata. Preserve both the exact expression and name from `Sql-Defaults-Catalog.json`.

For the initial migration, remove generated unnamed/defaulted column operations as necessary and add each named default with a reviewed migration operation (typically `migrationBuilder.Sql` containing `ALTER TABLE ... ADD CONSTRAINT ... DEFAULT ... FOR ...`). The name and expression must be taken from the catalog, not reconstructed from memory. Review `Down` so it removes the matching named defaults. Do not use EF Core 10 named-default APIs.

For later migrations, apply the same rule whenever adding, changing, or dropping a default. A schema comparator must check the actual name and definition.

### 61 SQL UNIQUE constraints, including 35 EF unique indexes

The checked-in mapping documents 26 non-nullable alternate keys and 35 SQL UNIQUE rules represented as EF unique indexes. Generated DDL for those 35 may create unique indexes rather than SQL UNIQUE constraint objects. The approved SQL catalog distinguishes the 61 unique constraints from 24 standalone indexes; preserve the required object types and names, not merely uniqueness semantics.

Where the generated initial migration emits `CreateIndex` for one of the 35 catalogued SQL UNIQUE constraints, replace it with a named unique-constraint operation (or explicit reviewed SQL where provider operations cannot reproduce the source object exactly). Keep model snapshot metadata aligned with the actual EF model; document the physical SQL difference it cannot express. Review matching `Down` operations and future migration diffs because EF may scaffold index-oriented operations for model indexes whose physical SQL object is a constraint.

Do not convert the 24 standalone indexes into constraints. Preserve their exact catalogued index definitions, filters, include columns, key order, and direction.

### Composite `FK_VideoEvidence_FileTenant`

The physical SQL relationship must remain:

`devices.VideoEvidenceClips(TenantId, FileAssetId)` → `files.FileAssets(TenantId, FileAssetId)`

with constraint name `FK_VideoEvidence_FileTenant`. The EF navigation intentionally uses `FileAssetId` to `FileAssetId` because the principal `TenantId` is nullable and cannot be part of an EF alternate key. Replace any generated one-column FK operation with the documented composite migration operation, after creating the corresponding unique principal candidate. Do not keep both constraints or weaken tenant equality.

### Nullable unique rules and `.HasFilter(null)`

Keep the explicit unfiltered EF unique index mappings for:

- `security.Roles.UQ_Roles_Tenant_Code(TenantId, Code)`
- `files.FileAssets.UQ_FileAssets_Tenant_Id(TenantId, FileAssetId)`

The corresponding physical SQL uniqueness must not gain an `IS NOT NULL` filter. If exact physical object type requires these to be unique constraints, implement and test the appropriate unfiltered SQL unique constraints while retaining the approved EF model mapping. Verify SQL Server behavior and object metadata; do not infer parity only from EF's `HasFilter(null)`.

### Other schema guarantees

The initial and later migrations must preserve all PKs, remaining alternate/unique keys, FK column ordering and names, CHECK definitions, standalone indexes, SQL types, defaults, identity settings, enum-to-byte/tinyint mappings, rowversion behavior, and zero-shadow-property / tenant-isolation invariants. The existing model verifier and static validators are useful model/source checks but do not replace SQL Server catalog parity tests.

## 8. Migration history strategy

- Use EF's standard `__EFMigrationsHistory` table unless a project-wide decision explicitly requires another schema/table name.
- Fresh databases receive the initial migration history row as part of normal migration application.
- Adopted v0.4 databases receive the same baseline migration ID and EF product version only through the verified, explicit adoption workflow. Never execute the baseline migration's `Up` against them.
- Future deployment must inspect history before applying anything. Unknown, missing, duplicate, or out-of-order history is a stop condition—not an invitation to repair automatically.
- Keep backups and a tested recovery plan before applying production migrations. Do not use `EnsureCreated` for databases managed by migrations.
- Keep migration IDs immutable after deployment and retain the generated source, snapshot, and release evidence.

## 9. Testing strategy

Use an isolated SQL Server Developer/Express instance or a disposable local SQL Server Developer container. These are free development/testing options; no paid service is required. SQL Server is necessary for provider-specific behavior. EF InMemory and SQLite are not substitutes for validating SQL Server constraints, defaults, filtered/unfiltered indexes, identities, or migration DDL.

1. **Fresh install:** create a uniquely named empty test database; apply `InitialV04`; compare catalog metadata with the approved inventory; assert migration history contains the initial ID.
2. **Existing baseline adoption:** create an isolated database representing an already deployed v0.4 schema using the approved v0.4 deployment fixture, include representative data, then run the adoption preflight/command. Assert that only EF history metadata is added and the baseline `Up` schema operations did not run.
3. **Mismatch safety:** test missing/extra tables, altered columns/defaults, wrong constraint/index types, untrusted or disabled constraints, bad history, wrong target, and data-integrity violations. Assert the command refuses and leaves schema, data, and migration history unchanged.
4. **No recreation:** after adoption, apply a subsequent test migration and prove existing table identities, data, and v0.4 schema objects remain; inspect generated operation sequences for any unintended create/drop/recreate.
5. **No destructive operations:** review migration `Up`/`Down` operations and compare before/after catalog/data snapshots. Destructive operations require explicit approval and a recovery plan.
6. **Schema parity:** verify all 67 PKs, 61 unique constraints, 117 FKs, 109 checks, 24 standalone indexes, 81 named defaults, 60 identities, and 7 rowversions, including exact names/order/filters/expressions and special exceptions.
7. **Migration history:** test clean install, correct adoption, rerun/idempotency refusal, wrong product/migration versions, and future incremental migration sequencing.
8. **Incremental generation:** make a test-only model change, scaffold a C# migration, inspect it and the snapshot, apply it to a disposable database, and verify `Down` only where it is safe.
9. Run the existing static validators and `--verify-model` before and after migration work. They must pass, but they are not evidence of live SQL Server parity.

The existing v0.4 SQL source may be used only as a fixture to reproduce a previously deployed schema in a disposable integration-test database; it must not become the ongoing schema-authoring workflow or be run against the project database.

## 10. Security and data-loss risks

- **Wrong target:** an accidental connection-string selection could apply a fresh schema or alter a live database. Separate explicit adoption/apply commands, target identity display, environment-based secret handling, and fail-closed checks are required.
- **Initial migration against existing schema:** can fail partway or collide with existing objects/data. Never invoke `database update` before baseline adoption on an existing v0.4 database.
- **False equivalence:** a partial comparison may overlook changed defaults, disabled/untrusted constraints, filters, sort/include metadata, or tenant FK components. The comparator must cover the complete inventory and reject unknowns.
- **Data divergence:** a schema may look correct while data violates constraints that were disabled or untrusted. Check data and constraint trust before adoption; do not silently clean data.
- **Constraint/index type drift:** EF model metadata alone does not capture all physical SQL object types. Review catalog state and generated operations.
- **Rollback/data loss:** a generated `Down` operation may drop columns/tables or data. Treat rollback as a reviewed recovery path, not a guarantee; back up and test restore.
- **Secrets:** never commit connection strings, credentials, or real database names. Do not print secret-bearing connection strings.
- **Tenant isolation:** never replace the composite physical VideoEvidence/FileAsset FK with the weaker one-column relation; verify tenant-aware constraints after each migration.

No database was connected to, modified, migrated, or otherwise queried during this audit.

## 11. Exact proposed files to create or modify in Phase 2-B

These are proposals, not changes made by this report:

1. `LibraryERP.Infrastructure/Migrations/<timestamp>_InitialV04.cs` — full fresh-schema migration, manually customized for catalogued SQL exceptions.
2. `LibraryERP.Infrastructure/Migrations/<timestamp>_InitialV04.Designer.cs` — generated migration metadata.
3. `LibraryERP.Infrastructure/Migrations/LibraryErpDbContextModelSnapshot.cs` — generated EF model snapshot.
4. `LibraryERP.MigrationsHost/Program.cs` — add separately gated schema-preflight/adoption command dispatch; keep `--verify-model` non-connecting.
5. `LibraryERP.MigrationsHost/V04SchemaBaselineVerifier.cs` — compare live SQL Server catalog/data integrity with approved metadata and return actionable mismatches without making schema changes.
6. `LibraryERP.MigrationsHost/V04BaselineAdoption.cs` — explicit, transactional, fail-closed EF history-table baseline recording after successful verification; never invoke initial migration `Up`.
7. `LibraryERP.Infrastructure.Tests/LibraryERP.Infrastructure.Tests.csproj` — proposed SQL Server integration-test project, added to the solution only after resolving the branch-base issue and checking for an existing test project on the approved base.
8. `LibraryERP.Infrastructure.Tests/Migrations/FreshDatabaseMigrationTests.cs` — fresh creation, catalog parity, exception, and history tests.
9. `LibraryERP.Infrastructure.Tests/Migrations/ExistingV04BaselineTests.cs` — isolated existing-schema adoption, no-recreation/data-preservation, mismatch refusal, and history tests.
10. `LibraryERP.Infrastructure/Migrations/README.md` — replace current “no generated migration” instructions with reviewed scaffold, verification, fresh deployment, and safe adoption instructions.
11. `LibraryERP.Infrastructure/docs/Migration-SQL-Exceptions.md` — update only where implementation details or validated object handling differ from the current documented requirements.
12. `Directory.Packages.props` — change only if the approved test project requires centrally managed test packages; do not change any EF Core version.
13. `LibraryERP.sln` — include only the approved migration integration-test project if needed.

Before creating test files, confirm the approved Phase 1 base and whether an appropriate test project already exists. This list is not permission to change architecture or add redundant abstractions.

## 12. Required NuGet packages

No new EF Core package is required by the proposed architecture:

- `Microsoft.EntityFrameworkCore.SqlServer`: existing centrally managed `8.0.34`.
- `Microsoft.EntityFrameworkCore.Design`: existing centrally managed `8.0.34`.
- `dotnet-ef`: existing local tool `8.0.34`.

Do not add another provider or use EF Core 9/10. The optional proposed integration-test project may need a test runner and SQL Server test orchestration. The current Phase 2 branch has no test project or test-package baseline, so exact test-package IDs/versions must be selected only after the Phase 1 base is synchronized and its existing test conventions are inspected. No new test dependency is installed or proposed as mandatory by this audit.

## 13. Implementation sequence

1. Have the technical lead resolve the Phase 2 branch's missing Phase 1 merge/base. Do not implement on this pre-Phase-1 snapshot.
2. Reconfirm seven-project solution, branch cleanliness, .NET 8 / EF Core 8.0.34 policy, and existing tests on the approved base.
3. Re-run repository, Domain, Infrastructure, and FK CLR-type validators; run Release build and the non-connecting EF model verifier.
4. Scaffold the initial C# migration to Infrastructure using MigrationsHost as startup project; do not apply it to any database.
5. Review the migration and snapshot against the source SQL and metadata catalogs. Customize 81 defaults, 35 unique constraints, the composite FileAssets FK, and any other exact SQL differences.
6. Add the explicit read-only schema preflight and separately gated history adoption path. Prove it performs no migration `Up` operations and refuses all mismatch cases.
7. Run isolated SQL Server tests for a fresh database and an existing-v0.4 fixture. Verify complete schema parity, tenant invariants, data preservation, and history behavior.
8. Review all migration operations, recovery/backup plans, secrets handling, and deployment documentation with the technical lead.
9. Only after approval, deploy to a controlled non-production database first; production adoption/application requires a separate deployment approval.

## 14. Acceptance criteria

Phase 2-B is acceptable only when:

- Work is on the approved branch containing the merged Phase 1 implementation; all seven expected projects remain present.
- All projects target only `net8.0`, C# remains 12, EF Core packages and `dotnet-ef` remain at 8.0.34, and build guards remain effective.
- A complete reviewed C# initial migration creates the exact v0.4 schema in a fresh SQL Server database.
- An existing v0.4 database is never sent through the initial migration's schema-creation operations.
- Existing-database adoption performs full schema/data preflight, fails closed, records only the expected baseline history metadata, and preserves all pre-existing schema and data.
- Exact SQL parity is demonstrated for 81 named defaults, 61 unique constraints (including the 35 model-index representations), 117 FKs, 109 checks, 24 standalone indexes, PKs, SQL types, identity/rowversion settings, filters, and all documented special cases.
- `FK_VideoEvidence_FileTenant` remains physically composite and tenant equality is preserved.
- Both nullable unique rules remain unfiltered; no accidental `IS NOT NULL` filters are introduced.
- No shadow properties, unexpected schema changes, destructive operations, or unreviewed migrations remain.
- Static validators, Release build, EF model verification, and isolated SQL Server integration tests all pass; actual commands and results are recorded.
- No real project database was used for development testing; deployment and baseline adoption are separately approved.

## 15. Unresolved questions and blockers

1. **Blocking branch/base issue:** should this branch be rebased or otherwise synchronized with the Phase 1 squash-merge commit `e2b71c823bfe3b8842cd4f01b45d17d48a8b00c9` before Phase 2-B? The audit did not alter Git state.
2. Is there a specific existing v0.4 SQL Server database to adopt, and who will approve its target identity and baseline operation? No live database was inspected.
3. What is the approved source of truth for the deployed schema: the checked-in SQL script plus catalogs, a separately reviewed database snapshot, or both? The actual deployed database may differ.
4. Should the existing-v0.4 preflight/adoption command live in MigrationsHost, or does the technical lead require an external release/deployment tool? MigrationsHost is recommended to minimize architecture.
5. Confirm that exact physical SQL UNIQUE constraint object-type parity is mandatory for all 35 EF-index representations, including the two nullable unfiltered cases. This report recommends exact parity per the stated requirements.
6. Confirm the approved disposable SQL Server integration-test environment and test project conventions after the branch contains Phase 1. SQLite/InMemory is not adequate for SQL Server parity.
7. How should the one-time adoption approval be captured and audited in deployment practice? The adoption command must not infer approval from the presence of a connection string.

**Conclusion:** the migration ownership, tooling, framework policy, and model metadata provide a sound basis. Phase 2-B should wait until the branch-base blocker is resolved and the technical lead approves the baseline-adoption control and SQL Server test environment. No migrations, source changes, database connections, history writes, or deployment scripts were produced by this audit.
