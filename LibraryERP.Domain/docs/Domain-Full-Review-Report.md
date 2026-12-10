# LibraryERP.Domain — Full Source Audit and Correction Report

**Review scope:** The complete generated `LibraryERP.Domain` project, all 67 entity files, all enum files, interfaces, project/solution configuration, schema snapshot, relationship matrix, and SQL persistence catalog.

**Source contract:** `LibraryERP_v0.4_Create_All_Tables_Phase8.sql` plus `LibraryERP_v0.4_Status_Type_Dictionary_Final.md`, preserved under `docs/source/`.

**Outcome:** No C# entity scalar mapping, relationship navigation, nullability, or enum-to-SQL-code mismatch was found in the reviewed source. One material defect was found in the persistence documentation and corrected. The static validator was also strengthened so it now checks actual navigation property types rather than only generated comment markers.

## 1. Executive result

| Area | Result |
|---|---|
| SQL tables represented | 67 / 67 |
| SQL scalar columns represented | 553 / 553 |
| Active SQL foreign keys represented | 117 / 117 |
| Dependent and inverse CLR navigation properties | 234 / 234, exact CLR types checked |
| Status/type enum files | 35, numeric values match dictionary and SQL CHECK constraints |
| Gender enum | Present and matches Phase 2 SQL CHECK |
| Tenant status | Correctly remains `byte`; semantic labels were not invented |
| Domain marker interfaces | 4; entity implementation matches SQL columns |
| EF Core dependencies/attributes | 0 |
| C# lexical error tokens | 0 |
| .NET SDK / Roslyn build | Not available in this environment; compilation remains unverified |

The deep static checker reports `PASS_DEEP_STATIC_SOURCE_CHECKS`.

## 2. Defect found and fixed

### 2.1 Primary-key catalog had empty column lists

The original `docs/Sql-Persistence-Catalog.json` contained 67 primary-key entries, but every entry had `"columns": []`. This was a documentation defect. It was especially important for composite primary keys such as `security.RolePermissions(RoleId, PermissionId)`, because Infrastructure developers rely on the catalog when configuring EF Core keys.

**Correction:** All 67 primary-key column lists were populated from the exact `primaryKey` properties in the source-derived `SqlSchemaModel.json`. The values were cross-checked against the 67 `CREATE TABLE` primary-key definitions in the source SQL.

The human-readable `Sql-Persistence-Catalog.md` now includes a complete Primary Keys section.

### 2.2 CHECK catalog lacked executable definitions and referenced columns

The previous persistence catalog listed 109 CHECK constraint names and table names, but did not include the CHECK expressions or referenced columns. That was incomplete for the Infrastructure handoff.

**Correction:** All 109 CHECK entries now contain:

- the exact constraint name;
- the table name;
- the referenced column names;
- the CHECK expression extracted from the source SQL.

The Markdown catalog now displays the definitions, making it more useful for EF Core mapping and review.

### 2.3 Static validator only checked navigation comment markers

The previous validator checked that a comment such as `Principal navigation for FK_...` appeared in an entity file. It did not confirm that the actual C# property existed with the correct parent entity type, nullability, or inverse collection type.

**Correction:** `scripts/validate-domain.py` now checks every dependent navigation and inverse collection property against the actual active FK metadata and verifies its exact CLR type. It also checks scalar property types/nullability, marker interfaces, enum-to-SQL CHECK agreement, project dependencies, and the persistence catalog.

## 3. C# source findings

### 3.1 Entity classes

- All 67 SQL tables have exactly one corresponding C# entity class.
- Every entity is in `LibraryERP.Domain.Entities.<Schema>`.
- All 553 SQL scalar fields are represented.
- SQL nullable value/reference columns map to nullable CLR types.
- SQL non-nullable value/reference columns map to non-nullable CLR types (required reference properties use `null!` for EF materialization compatibility).
- All primary-key component properties exist, including composite-key components.
- No duplicate public property names were detected within an entity.

### 3.2 Relationships

- All 117 active SQL FK records in the source-derived model have dependent navigation properties.
- All 117 have inverse collection navigation properties.
- All 234 navigation declarations were checked for their exact CLR target type and optionality.
- Composite FK local/principal column counts and SQL column types were checked.
- Multiple relationships between the same entity types use distinct navigation names. Examples include `OrderFulfillment.Order` versus `OrderFulfillment.OrderByFulfillmentMethod`, and `Loan.Branch` versus `Loan.ReturnedToBranch`.

Infrastructure must still configure each relationship explicitly using `HasForeignKey` and `HasPrincipalKey`. A correct CLR navigation does not configure EF Core by itself.

### 3.3 Enums

- All 35 dictionary enums are byte-backed.
- Their member names and numeric values match the final dictionary.
- Each enum's numeric set matches its corresponding SQL CHECK constraint.
- `Gender : byte` matches the approved `NotSpecified=0, Male=1, Female=2, Other=3` contract.
- `platform.Tenants.Status` remains `byte` because the source does not define the meanings of 1–4. This is intentional.

The 35 mappings were adopted from the v0.4 dictionary, not verified against your team's pre-existing API/frontend constants. That reconciliation is still required before release.

### 3.4 Domain interfaces

The four interfaces are correctly applied based on SQL columns:

- `ITenantOwned` for non-null TenantId;
- `IGlobalOrTenantScoped` for nullable TenantId;
- `ISoftDeletable` for IsDeleted;
- `IConcurrencyTracked` for RowVersion.

These are marker contracts. They do not implement tenant authorization, query filters, or concurrency policy. Those are Application/Infrastructure responsibilities.

## 4. Project and architecture checks

- Target framework is `net8.0`.
- Nullable reference types are enabled.
- Language version is C# 12.
- Implicit usings are enabled for `System` and generic collection types.
- The project has no EF Core, SQL Client, or other third-party package references.
- The solution points to the root `LibraryERP.Domain.csproj`.
- Domain contains no EF Core attributes or references to Application, Infrastructure, or Web.
- SQL defaults, fixed lengths, precision, indexes, CHECK constraints, alternate keys and rowversion configuration are correctly deferred to Infrastructure.

## 5. Intentionally not changed

No entity `.cs` source file required a correction in this review. The original generated model is consistent with its documented initial goal: persistence-independent, SQL-aligned POCO entities with navigation properties.

I did not invent aggregate roots, value objects, constructors or business workflows. Those require decisions about actual operations such as circulation checkout, refunds, stock movement, order processing, employee termination and incident review. Imposing guessed behavior would be a speculative redesign rather than a bug fix.

I also did not change enum values, property names, namespaces, SQL types, nullability, tenant markers, or relationships because the deeper checks found no mismatch.

## 6. Remaining limitations and required team actions

1. **Actual compilation not run:** the environment has no .NET SDK, `csc`, `mcs`, or MSBuild. Pygments lexical checks are not a C# compiler. Run the supplied build script with .NET 8 before merging.
2. **Existing enum contract reconciliation:** compare the 35 dictionary mappings with team API/frontend/seed-data definitions; do not renumber persisted values casually.
3. **Tenant status names:** confirm the meanings for `platform.Tenants.Status` values 1–4 before creating an enum.
4. **Infrastructure is not included here:** `DbContext`, Fluent API, EF conversions, explicit composite alternate-key mappings and migrations are the next implementation stage.
5. **SQL runtime confirmation:** the Domain project was generated from the v0.4 Phase 8 SQL source. This audit does not prove the final database creation script or migrations have been executed successfully on your SQL Server instance.

## 7. Reproducible validation

From the `LibraryERP.Domain` folder:

```powershell
python .\scripts\validate-domain.py
.\build.ps1
```

Expected static checker status:

`PASS_DEEP_STATIC_SOURCE_CHECKS`

The build script must report a successful .NET 8 restore and Release build before the project is considered compiler-verified.
