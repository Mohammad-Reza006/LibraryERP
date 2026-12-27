# Phase 2 — EF Core Migration Baseline Audit

**Audit type:** Read-only source, project, tooling, and model audit.  
**Database access:** None. No SQL was executed against a database; no migrations were created or applied.

## 1. Repository state

- Repository root: `C:\Users\2025\Documents\GitHub\LibraryERP`
- Current branch: `feature/phase-01-foundation-corrections`
- HEAD: `e2b71c823bfe3b8842cd4f01b45d17d48a8b00c9` (`origin/main`)
- Intended implementation branch: `feature/phase-02-ef-migration-baseline`
- That remote branch currently points to `af594685c046c24df57f12bbc11c30c180393abc`, an earlier foundation commit.
- The current branch is not the intended Phase 2 branch. No branch switch was performed.

The worktree was already dirty before this audit. There were no staged changes. It contained 13 modified tracked files from the preceding Phase 1 correction work and one pre-existing untracked file, `docs/Phase-2-Migration-Architecture-Report.md`. This audit created only this file, `docs/Phase-2-Migration-Baseline-Audit.md`; all other changes were preserved.

The current checkout is the Phase 1 solution with seven projects. The Phase 2 branch ref is older and must be reconciled by the project lead before implementation. Do not copy or merge files based on this audit.

## 2. Existing migration architecture

### Projects, references, and migration location

- `LibraryERP.Infrastructure` owns `LibraryErpDbContext` and references Domain plus EF Core SQL Server.
- `InfrastructureServiceCollectionExtensions` sets the migrations assembly to the DbContext assembly, which is Infrastructure.
- `LibraryERP.MigrationsHost` references Infrastructure and EF Design and is the existing tooling/startup project.
- `LibraryERP.Infrastructure/Migrations/` currently contains only `README.md`. There are no generated migration classes, designer files, or model snapshot.
- The solution's tooling version is pinned to `dotnet-ef` 8.0.34 in `.config/dotnet-tools.json`; central package management pins the EF packages, including SQL Server and Design, to 8.0.34.

**Assessment:** Infrastructure is the correct migrations owner under the current configuration; MigrationsHost is a suitable CLI startup project. A second migrations project is not justified.

### Design-time context factory and build verification

`LibraryErpDesignTimeDbContextFactory` requires `LIBRARYERP_DESIGN_TIME_CONNECTION`, configures SQL Server, and selects the Infrastructure migrations assembly. The factory only constructs options/context; the reviewed code does not open a connection. EF `migrations add` can therefore generate a migration without a running SQL Server, provided the required environment variable is set and the design-time project builds. That environment variable is a construction prerequisite, not evidence that the database is reachable or safe.

`LibraryERP.MigrationsHost --verify-model` builds the design-time model with a placeholder SQL Server connection string. Its code does not call `OpenConnection`, issue SQL, or connect to a server. It validates counts and selected invariants, not equivalence to a live database.

`build.ps1` restores the local tool and solution, runs repository/Domain/FK/Infrastructure validators, builds Release, runs tests, and invokes the model verifier. This pipeline does not apply migrations.

### Framework and package policy

- `global.json` selects .NET SDK 8.0.400, allows latest-feature roll-forward within the .NET 8 line, and disallows prereleases. The installed SDK observed was 8.0.428.
- `Directory.Build.props` sets `net8.0` and C# 12; `Directory.Build.targets` rejects other target frameworks and multi-targeting.
- EF Core packages and `dotnet-ef` are pinned to 8.0.34.

These policies remained intact during the audit.

## 3. Approved v0.4 SQL inventory

The authoritative checked-in source is [`LibraryERP_v0.4_Create_All_Tables_Phase8.sql`](../LibraryERP.Domain/docs/source/LibraryERP_v0.4_Create_All_Tables_Phase8.sql). Its header explicitly says it is for a **new, empty database only**, not a data-preserving migration. The checked-in SQL audit and persistence catalog document:

| SQL object / feature | Inventory |
|---|---:|
| Application schemas | 18 |
| Tables | 67 |
| Columns | 553 |
| Primary keys | 67 |
| Foreign keys | 117 |
| SQL UNIQUE constraints | 61 |
| CHECK constraints | 109 |
| Standalone indexes (not PK/UQ backing indexes) | 24 |
| Named DEFAULT constraints | 81 |
| `IDENTITY(1,1)` columns | 60 |
| `rowversion` columns | 7 |
| `tinyint` columns | 37 |
| Computed columns | 0 in the schema model/source review |

The 553 columns use 35 SQL type declarations. Their detailed per-table definitions are in `SqlSchemaModel.json`; the Domain validator maps every declared SQL type to the corresponding CLR scalar type and checks nullability. The 37 `tinyint` columns comprise 36 enum-backed fields plus `platform.Tenants.Status`, which remains a byte rather than an invented enum.

No `CREATE TRIGGER`, `CREATE VIEW`, or `CREATE SEQUENCE` was found in the approved SQL source. The schema does have SQL-specific named defaults, CHECK expressions, unique constraints, filtered/covering indexes, identity behavior, rowversion, and composite foreign keys that require migration-specific handling.

Inventory numbers above come from checked-in audit/model/catalog metadata and validators. Naive regex counting of the consolidated dynamic SQL source is not a reliable independent inventory: DDL text is embedded in `sp_executesql` strings and repeated in related statements/comments. No SQL parser or SQL Server execution was used here.

## 4. EF Core model inventory

The runtime verifier passed with:

| EF model item | Runtime count |
|---|---:|
| Entity types / tables | 67 |
| Scalar properties | 553 |
| Primary keys | 67 |
| Alternate keys | 26 |
| Relationships / foreign keys | 117 |
| EF indexes | 59 |
| Unique EF indexes | 45 |
| CHECK constraints | 109 |
| SQL default expressions | 81 |
| Identity properties | 60 |
| RowVersion properties | 7 |
| Enum-to-byte conversions | 36 |
| Shadow properties | 0 |

All 117 dependent/principal CLR FK component types matched in the runtime verifier. The fulfillment pair also matched. The model verifier confirms model construction, not physical SQL DDL equality.

## 5. SQL-to-EF comparison

The comparison below is against the checked-in approved source and its metadata catalogs, reinforced by existing static validators. It is **not** a comparison to a deployed SQL Server database.

| Area | Finding |
|---|---|
| Tables/entities and columns | Exact counts: 67 and 553. Domain static validation checks each modeled scalar property, CLR type derived from SQL type, nullable wrapper, and entity/table inventory. Infrastructure deep audit checks each explicit column name, SQL type, and requiredness. |
| SQL column type / CLR mapping | The Domain validator recognizes SQL-to-CLR mappings including `uniqueidentifier`→`Guid`, `bigint`→`long`, `tinyint`→`byte`/enum, `datetime2`→`DateTime`, `date`→`DateOnly`, and `rowversion`→`byte[]`. Infrastructure explicitly maps all 553 SQL column names and types. No type mismatch was reported by the existing validators. |
| Primary keys | All 67 names and ordered property sets are explicitly configured and checked against the catalog. |
| Foreign keys | 117 configured relationships, named and `DeleteBehavior.NoAction`; all FK CLR types pass. The Infrastructure deep audit reports 116 exact SQL component-set matches plus the single documented FileAsset exception. |
| Alternate keys | 26 non-nullable EF alternate keys are checked against unique SQL principal candidates and ordered columns. |
| Unique constraints | All 61 SQL uniqueness rules are represented: 26 as EF alternate keys and 35 as unique EF indexes. Uniqueness is represented, but the physical SQL object type of the 35 index-mapped rules may differ from a SQL `UNIQUE` constraint after migration scaffolding. |
| Standalone indexes | All 24 are included in the 59-index EF inventory. The deep audit compares names, columns/order, uniqueness, filter, sort direction, and INCLUDE columns to the catalog. |
| CHECK constraints | All 109 names/definitions are checked against the source catalog by the deep Infrastructure audit. |
| Defaults | All 81 SQL expressions are represented in EF configuration and compared by the deep audit. EF Core 8 model metadata does not preserve the source DEFAULT constraint names. |
| Identity | All 60 configured identities use `(1,1)`; the deep audit checks the SQL identity seed/increment inventory. |
| RowVersion | Seven SQL rowversion fields are mapped with `.IsRowVersion()`. |
| Enum storage | 36 enum fields use `.HasConversion<byte>()` and SQL `tinyint`. The 37th `tinyint` is `platform.Tenants.Status` as `byte`. |
| Delete actions | All 117 EF relationships explicitly use `DeleteBehavior.NoAction`. This matches SQL Server's default `NO ACTION` behavior where the DDL omits an action; verify any explicit action in the full SQL source when constructing migration operations. |
| Computed columns | None are listed in the schema model; no computed-column mapping requirement was identified. |
| Other SQL objects | The reviewed source contains no trigger/view/sequence requirement. SQL Server schema creation, named constraints, filters, INCLUDE columns, and object kinds still need catalog parity validation after creating a test database. |

### Known physical/model differences (not silent fixes)

1. **`FK_VideoEvidence_FileTenant`:** physical SQL FK is `(TenantId, FileAssetId)` → `(TenantId, FileAssetId)`. EF navigation uses `FileAssetId` → `FileAssetId`, because principal `FileAssets.TenantId` is nullable and cannot be an EF key member. The migration must restore the physical composite FK explicitly; the EF navigation mapping is not a license to weaken tenant equality.
2. **35 SQL UNIQUE object types:** EF represents the uniqueness rules as unique indexes. Exact SQL `UNIQUE` constraint object-type parity is not guaranteed by the generated migration and requires manual migration customization.
3. **81 named defaults:** expressions are represented but default constraint names are not retained by EF Core 8 model metadata. Names must be emitted explicitly in the migration.
4. **Nullable unique-index filters:** `security.Roles.UQ_Roles_Tenant_Code` and `files.FileAssets.UQ_FileAssets_Tenant_Id` explicitly use `.HasFilter(null)`. Retain the unfiltered semantics; do not let provider conventions add `IS NOT NULL`.
5. **Current project status:** no generated migration/snapshot exists, so there is no migration-generated SQL to compare with the current source catalog. No actual database was queried.

## 6. Discrepancy register and severity

| Severity | Discrepancy / risk | Evidence and consequence | Required disposition |
|---|---|---|---|
| **Critical** | Current branch is not `feature/phase-02-ef-migration-baseline`; that branch ref is at an older base. Current branch has pre-existing uncommitted Phase 1 corrections. | Git refs/status recorded in §1. Starting migration work here risks implementing on an unapproved base or mixing work. | Project lead must select/synchronize the intended Phase 2 base and decide how to preserve or land the existing Phase 1 changes. Do not proceed on this checkout state. |
| **High** | EF model cannot exactly express certain physical SQL details by itself. | 81 named defaults, 35 unique object types, and one composite physical FK differ from generated EF metadata/operations as described above. | Customize and review the initial migration and later diffs; add SQL Server catalog parity tests before adoption or deployment. |
| **Medium** | Duplicate Infrastructure `SqlSchemaModel.json` is stale relative to Domain metadata. | Its `shop.OrderFulfillments.FulfillmentType` enum entry names the CLR enum `FulfillmentType`; Domain's copy says `FulfillmentMethod`, with the same values `Pickup=1`, `Delivery=2`. The current Domain property and EF config use `FulfillmentMethod`, retain SQL column `FulfillmentType`, and runtime fulfillment type verification passes. The Infrastructure model also carries a status-dictionary SHA-256 that differs from the Domain model and actual source dictionary. | Reconcile/regenerate the duplicate metadata and its provenance hash before using it as migration input. This audit did not edit it. |
| **Medium** | No live schema/history state is known. | The audit intentionally did not connect to SQL Server; there is no evidence about deployed tables, data, `__EFMigrationsHistory`, enabled/trusted constraints, or drift. | Require a target-specific, fail-closed preflight; never infer schema parity from a history row or source catalogs alone. |
| **Low** | EF's model verifier uses a placeholder SQL Server connection string and only validates EF metadata. | It does not connect, but it does not establish that a database exists or that SQL objects match. | Keep model verification separate from the SQL Server integration/preflight tests. |

No CLR FK mismatch, configuration-level column/type/nullability mismatch, missing catalogued CHECK, default expression, identity, or rowversion mapping was reported by the existing validators. These are source-validator conclusions, not proof about a deployed database.

## 7. Existing database adoption strategy

An existing v0.4 database must not receive the initial migration's schema-creation operations. The initial migration can be the baseline identity for the schema, but adopting it safely requires independent verification first.

Recommended workflow for future implementation:

1. Use an explicit, separately authorized adoption operation; do not run ordinary `database update`/`Migrate` against an existing v0.4 database before baseline adoption.
2. Identify and confirm the exact SQL Server/database target without logging credentials. Refuse system databases and unexpected/empty targets.
3. Read SQL Server catalog metadata and compare all expected schemas, tables, columns/facets, 67 PKs, 61 SQL UNIQUE constraints (including object type), 117 FKs (including `FK_VideoEvidence_FileTenant`), 109 CHECKs/definitions/trust, 24 standalone indexes and options, all 81 named defaults/expressions, 60 identity seeds/increments, and 7 rowversions.
4. Check data-integrity preconditions and that existing constraints are enabled/trusted. Schema shape alone does not prove that old rows satisfy a constraint that was disabled or untrusted.
5. Inspect `__EFMigrationsHistory`. Reject unknown or contradictory rows; do not replace or erase history.
6. Only after a complete match and explicit operator approval, record the exact initial migration ID and EF product version in the standard history table (creating only that history table if absent). This step must not execute the initial migration's `Up`.
7. Recheck schema and history. Abort with actionable discrepancies if any check is incomplete or differs.
8. Apply later reviewed incremental migrations normally.

EF migration history is bookkeeping, not a schema fingerprint. A matching row by itself proves only that a row was recorded. No adoption command or history operation was created or performed in this audit.

## 8. New database creation strategy

1. Provision an isolated, empty SQL Server database.
2. Apply the reviewed C# `InitialV04` migration through EF Core using Infrastructure as migrations assembly and MigrationsHost as startup project.
3. Customize the migration for the 81 source default names, exact SQL UNIQUE constraint object types, and `FK_VideoEvidence_FileTenant`; verify all remaining physical objects.
4. Compare the resulting SQL Server catalog against the source catalog and all special-case requirements; assert standard migration history is correct.
5. Apply a later test migration and assess safe rollback/recovery behavior.

The consolidated v0.4 SQL script is documented as a fresh-deployment script, not a future SQL-first migration mechanism. It can be a controlled fixture/reference in isolated parity tests, but must never be run against the real project database or a populated database.

## 9. Recommended migration architecture

- Migrations and model snapshot: `LibraryERP.Infrastructure/Migrations/`.
- EF CLI startup project: `LibraryERP.MigrationsHost`.
- Context: existing `LibraryErpDbContext`.
- Design-time creation: existing `LibraryErpDesignTimeDbContextFactory`; continue requiring `LIBRARYERP_DESIGN_TIME_CONNECTION`, with no committed secret.
- Tool/package version: keep `dotnet-ef`, EF Design, and SQL Server provider at 8.0.34.
- Database-independent generation: `dotnet ef migrations add` builds the context/model and does not require a running SQL Server for this factory. Do not confuse this with migration application.
- Migration verification: retain `--verify-model` as a model check; add separate disposable SQL Server integration tests and a live-target schema preflight before adoption.
- Do not auto-run migrations from Web startup.
- Do not add a separate migrations project unless later evidence shows the existing assembly arrangement cannot meet a required deployment need.

## 10. Required implementation steps

1. Resolve the branch/worktree blocker and confirm the approved Phase 2 base.
2. Reconcile the stale Infrastructure schema model enum name and status dictionary hash; rerun the source validators after that metadata-only correction.
3. Scaffold an initial C# migration and snapshot in Infrastructure; do not apply it to any database.
4. Review every generated operation and snapshot against the SQL source/catalog, correcting named defaults, unique object types, and the composite FileAsset FK.
5. Add SQL Server integration tests for fresh creation, catalog parity, special exceptions, history, and later incremental changes using an isolated/free SQL Server environment.
6. Design a separate explicit schema-verification/baseline adoption operation. Fail closed on any mismatch or unknown metadata and never execute baseline `Up` during adoption.
7. Test baseline preflight refusal, no schema/data mutation before approval, and correct history only after equivalence confirmation in a disposable database.
8. Obtain project lead approval before any adoption or deployment against a real database.

No package change is indicated by the current migration architecture. Do not add a provider or upgrade EF/.NET to implement this plan.

## 11. Risks and unresolved questions

- Which exact commit should be the Phase 2 branch base, and how should current uncommitted Phase 1 changes be handled?
- Is there a deployed v0.4 database to adopt, and who will approve its connection target and baseline event? No actual database or migration history was inspected.
- Should the baseline preflight/history recording live in MigrationsHost or an external release tool? MigrationsHost is the minimal existing option, but needs explicit security/approval controls.
- Confirm that physical SQL `UNIQUE` constraint object-type parity is required for all 35 unique index mappings. The v0.4 requirement and mapping documentation favor preserving exact physical types.
- Confirm the free isolated SQL Server test environment (Developer/Express/local container) and its availability to CI.
- The source SQL final audit says the script was not runtime-tested against SQL Server in its own recorded environment. This audit likewise does not establish script execution or live schema parity.
- The old migration branch may not contain the Phase 1 app/test projects or the latest correction work; merging the report/source into that branch without deliberate reconciliation risks loss or duplication.

## 12. Commands executed and results

All commands ran from the authoritative Documents checkout, except reads which used absolute paths there:

| Command / inspection | Result |
|---|---|
| `git rev-parse --show-toplevel`, `git branch --show-current`, `git rev-parse HEAD`, `git status --short --branch`, staged/unstaged/untracked listings | Root and current branch/HEAD recorded in §1; no staged changes; 13 tracked modifications and pre-existing untracked report found. |
| `git rev-parse origin/main`, `git rev-parse origin/feature/phase-02-ef-migration-baseline` | `origin/main=e2b71c8…`; intended Phase 2 remote ref=`af59468…`; mismatch confirmed. |
| File inventory for migration/project/config/build/validator paths and targeted `Select-String` | Infrastructure is migrations owner; only Migrations README exists; no connection string in Web settings; Web registers Infrastructure only when `ConnectionStrings:LibraryERP` is supplied. |
| Reads of SQL final audit, both `SqlSchemaModel.json` files, schema mapping docs/catalog, all existing validator/build scripts, DbContext, project files, design-time factory, MigrationsHost program and migration docs | Evidence used for inventories, ownership, exceptions, and comparison. |
| Python JSON/hash comparison of Domain and Infrastructure schema models, source SQL and status dictionary | Entities (67) and FKs (117) equal; only enum entry and `statusDictionarySha256` differ. SQL source hash matches both models; Domain model dictionary hash matches actual source, Infrastructure model hash does not. |
| Targeted search for SQL computed columns, triggers, views, and sequences | No computed columns/triggers/views/sequences found in the reviewed SQL source/model; source DDL uses dynamic batches, so raw regex object counts were not treated as authoritative. |
| `powershell.exe -NoProfile -ExecutionPolicy Bypass -File '.\build.ps1'` | **Exit 0.** All five validators passed; dotnet-ef 8.0.34 restore passed; solution restore passed; Release solution build passed with 0 warnings/0 errors; Application tests 10/10; Web tests 8/8; EF model verification passed (67 entities, 553 scalar properties, 117 FKs, zero shadow properties, fulfillment/FK CLR type checks pass). |
| `git status` and protected-file diff checks | Confirms existing Phase 1 changes remain; this audit added only this report. Domain entities/enums, Infrastructure entity configurations, both schema JSON files, package versions, `global.json`, migration directory, and DbContext have no diff from HEAD. |

The build pipeline's model verification is database-independent. No `dotnet ef migrations add`, `dotnet ef database update`, SQL execution, database connection, database history write, or schema operation was performed.

## 13. Go / no-go recommendation

**NO-GO for migration implementation on the current checkout.** The current branch is not the intended Phase 2 branch; the intended branch ref is stale relative to the Phase 1 checkout, and the worktree contains uncommitted Phase 1 changes. Additionally, the duplicate Infrastructure schema model has a confirmed stale enum label and dictionary hash, while the initial migration must manually preserve physical SQL details EF Core 8 does not fully represent.

The underlying Infrastructure mappings and MigrationsHost are a viable foundation. Phase 2 implementation can begin after the technical lead resolves the branch/worktree state, the metadata discrepancy is reconciled, and the SQL Server parity/adoption test plan is approved. No Phase 2 implementation was started.
