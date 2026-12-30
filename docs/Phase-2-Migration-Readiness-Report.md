# Phase 2 Migration Readiness Report

**Repository:** `C:\Users\2025\Documents\GitHub\LibraryERP`
**Audit date:** 2026-12-27
**Scope:** Readiness corrections only; no migration was generated or applied.

## 1. Executive summary

Phase 2 is structurally ready for a future EF Core 8 migration-baseline implementation, subject to independent review and approval.

The repository record associated with this report identifies the expected rebased branch as `feature/phase-02-ef-migration-baseline-rebased` and HEAD as `fcd74f83f7a7e129838ecbd5fd7777c2ed094ba3`. The corrected Phase 1 foundation is present.

The only metadata correction made in this phase was to [`LibraryERP.Infrastructure/docs/SqlSchemaModel.json`](../LibraryERP.Infrastructure/docs/SqlSchemaModel.json):

- The status-dictionary SHA-256 was corrected to `7012f48e0f6c29f0a574b7f432b86f617b9a4720de02450b589a4688e4e2c81f`.
- The fulfillment enum label was reconciled to `FulfillmentMethod`.
- The physical column name remains `FulfillmentType`.

No Domain entity, enum, SQL source, Infrastructure entity mapping, package version, framework target, migration history, or database object was changed.

The readiness inventories confirm:

- 67 tables/entities and 553 SQL columns.
- 67 primary keys.
- 117 foreign keys.
- 61 SQL UNIQUE constraints.
- 26 EF alternate keys.
- 35 EF unique-index representations for SQL UNIQUE objects.
- 24 standalone SQL indexes.
- 109 CHECK constraints.
- 81 named SQL DEFAULT constraints.
- 60 identity columns.
- 7 rowversion columns.
- 36 enum-backed tinyint properties.

**Recommendation:** **CONDITIONAL GO** for Phase 2-C migration-baseline implementation after independent review approves the initial-migration customizations and database-adoption procedure.

## 2. Repository and Git state

### State recorded during the original readiness audit

The original audit record states branch `feature/phase-02-ef-migration-baseline-rebased`, HEAD `fcd74f83f7a7e129838ecbd5fd7777c2ed094ba3`, and synchronized `main`/`origin/main` values. Those values cannot be independently re-established as the exact pre-audit worktree state from this report alone.

The original audit record also states that both earlier Phase 2 reports were committed. This report does not independently prove that Git fact.

### State observed during this remediation

- Repository root: `C:\Users\2025\Documents\GitHub\LibraryERP`
- Branch: `feature/phase-02-ef-migration-baseline-rebased`
- HEAD: `fcd74f83f7a7e129838ecbd5fd7777c2ed094ba3`
- Staged changes: none
- Modified tracked file: `LibraryERP.Infrastructure/docs/SqlSchemaModel.json`
- Untracked approval document: `docs/Phase-2-Migration-Baseline-Approval.md`
- Untracked readiness report: `docs/Phase-2-Migration-Readiness-Report.md`
- Worktree: not clean

The approval document and readiness report are currently untracked. They must not be described as committed.

The rebased branch includes the Phase 1 Application/Web foundation corrections and all Phase 2 audit findings.

No branch switch, commit, push, merge, reset, force-push, branch deletion, or history rewrite was performed.

## 3. Corrections made

Only one source file was corrected:

| File | Change |
|---|---|
| `LibraryERP.Infrastructure/docs/SqlSchemaModel.json` | Updated `statusDictionarySha256` to the actual Domain and source dictionary SHA-256; changed `shop.OrderFulfillments.FulfillmentType` enum name from `FulfillmentType` to canonical `FulfillmentMethod`; restored the physical entity column name to `FulfillmentType`. |

No SQL source file was modified. No Domain class or enum was modified. No Infrastructure entity configuration was changed.

## 4. Schema metadata reconciliation

The authoritative SQL source is:

- `LibraryERP.Domain/docs/source/LibraryERP_v0.4_Create_All_Tables_Phase8.sql`
- SHA-256: `7e037c765f75636bcef6134106824df00bfe968b38f9c47e0bd5ed29e689b535`

The authoritative status/type dictionary is:

- `LibraryERP.Domain/docs/source/LibraryERP_v0.4_Status_Type_Dictionary_Final.md`
- SHA-256: `7012f48e0f6c29f0a574b7f432b86f617b9a4720de02450b589a4688e4e2c81f`

The Domain working copy, Infrastructure source copy, and Domain source copy all have this same SHA-256.

The two schema models now have:

- Equal entity lists: 67.
- Equal enum lists: 36.
- Equal foreign-key lists: 117.
- Equal status-dictionary hash.
- Canonical fulfillment enum `FulfillmentMethod` on both model copies.
- Physical `FulfillmentType` SQL/CLR property column name retained in both model copies.

The actual Domain CLR property is `FulfillmentMethod FulfillmentType`, and actual Infrastructure configuration retains `.HasColumnName("FulfillmentType")`, `.HasConversion<byte>()`, and the composite FK principal `FulfillmentMethod`.

## 5. EF Core 8 and SQL Server default constraints

EF Core 8.0.34 exposes default-value model metadata through operations such as `PropertyBuilder.HasDefaultValueSql(string)` and generated migration `AddColumn`/`AlterColumn` operations. EF Core 8 model metadata does not retain SQL Server named DEFAULT constraint names. It may generate a default expression, but it does not preserve `DF_ConstraintName` in the migration snapshot as a first-class named-object name.

This means a migration may need explicit migration SQL to preserve all 81 names and expressions exactly.

Recommended implementation strategy:

1. Express approved expressions through EF model `.HasDefaultValueSql(...)` wherever that can preserve the column association.
2. For the initial migration, also generate explicit `ALTER TABLE ... ADD CONSTRAINT ... DEFAULT ... FOR ...` SQL operations for every named default.
3. Keep a source artifact such as `Sql-Defaults-Catalog.json` or generated C# helper lists as the reviewable catalog. The catalog is evidence, not an EF 10 API.
4. In future migrations, add or replace defaults through a helper that accepts schema, table, column, name, and expression. Review the generated SQL rather than relying on EF object-name metadata.
5. Add an isolated SQL Server test that queries `sys.default_constraints` and verifies name, parent table, parent column, and exact expression.

`MigrationBuilder.Sql()` preserves the exact DDL but bypasses provider diff metadata. This is appropriate for these named-object exceptions. It must include matching `Down` SQL for rollback.

### Complete 81-default mapping

| # | Schema | Table | Column | Constraint name | Expression | Proposed preservation |
|---:|---|---|---|---|---|---|
| 1 | platform | Tenants | TenantId | DF_Tenants_Id | NEWSEQUENTIALID() | EF model default plus custom migration SQL |
| 2 | platform | Tenants | DefaultCurrency | DF_Tenants_Currency | 'IRR' | Custom named-constraint SQL |
| 3 | platform | Tenants | DefaultTimeZoneId | DF_Tenants_TimeZone | 'Asia/Tehran' | Custom named-constraint SQL |
| 4 | platform | Tenants | Status | DF_Tenants_Status | 1 | Custom named-constraint SQL |
| 5 | platform | Tenants | CreatedAtUtc | DF_Tenants_Created | SYSUTCDATETIME() | Custom named-constraint SQL |
| 6 | platform | Tenants | IsDeleted | DF_Tenants_Deleted | 0 | Custom named-constraint SQL |
| 7 | platform | PlatformPlans | IsActive | DF_PlatformPlans_Active | 1 | Custom named-constraint SQL |
| 8 | platform | TenantSubscriptions | CreatedAtUtc | DF_TenantSubs_Created | SYSUTCDATETIME() | Custom named-constraint SQL |
| 9 | organization | Branches | BranchId | DF_Branches_Id | NEWSEQUENTIALID() | EF model default plus custom migration SQL |
| 10 | organization | Branches | IsPublic | DF_Branches_Public | 0 | Custom named-constraint SQL |
| 11 | organization | Branches | IsActive | DF_Branches_Active | 1 | Custom named-constraint SQL |
| 12 | organization | Branches | CreatedAtUtc | DF_Branches_Created | SYSUTCDATETIME() | Custom named-constraint SQL |
| 13 | organization | TenantSettings | UpdatedAtUtc | DF_TenantSettings_Updated | SYSUTCDATETIME() | Custom named-constraint SQL |
| 14 | organization | BranchServices | IsEnabled | DF_BranchServices_Enabled | 1 | Custom named-constraint SQL |
| 15 | identity | Users | UserId | DF_Users_Id | NEWSEQUENTIALID() | EF model default plus custom migration SQL |
| 16 | identity | Users | EmailConfirmed | DF_Users_EmailConfirmed | 0 | Custom named-constraint SQL |
| 17 | identity | Users | PhoneConfirmed | DF_Users_PhoneConfirmed | 0 | Custom named-constraint SQL |
| 18 | identity | Users | IsActive | DF_Users_Active | 1 | Custom named-constraint SQL |
| 19 | identity | Users | CreatedAtUtc | DF_Users_Created | SYSUTCDATETIME() | Custom named-constraint SQL |
| 20 | security | Roles | IsSystemRole | DF_Roles_System | 0 | Custom named-constraint SQL |
| 21 | security | UserTenantAccess | IsActive | DF_UserTenantAccess_Active | 1 | Custom named-constraint SQL |
| 22 | security | UserTenantAccess | JoinedAtUtc | DF_UserTenantAccess_Joined | SYSUTCDATETIME() | Custom named-constraint SQL |
| 23 | security | UserRoleAssignments | AssignedAtUtc | DF_UserRoleAssignments_Assigned | SYSUTCDATETIME() | Custom named-constraint SQL |
| 24 | staff | EmployeeProfiles | EmploymentStatus | DF_EmployeeProfiles_Status | 1 | Custom named-constraint SQL |
| 25 | staff | EmployeeProfiles | CreatedAtUtc | DF_EmployeeProfiles_Created | SYSUTCDATETIME() | Custom named-constraint SQL |
| 26 | staff | EmployeeBranchAssignments | IsPrimary | DF_EmployeeBranch_Primary | 0 | Custom named-constraint SQL |
| 27 | crm | CustomerProfiles | Status | DF_CustomerProfiles_Status | 1 | Custom named-constraint SQL |
| 28 | crm | CustomerProfiles | CreatedAtUtc | DF_CustomerProfiles_Created | SYSUTCDATETIME() | Custom named-constraint SQL |
| 29 | crm | CustomerProfiles | IsDeleted | DF_CustomerProfiles_Deleted | 0 | Custom named-constraint SQL |
| 30 | crm | CustomerContacts | IsPrimary | DF_CustomerContacts_Primary | 0 | Custom named-constraint SQL |
| 31 | crm | CustomerContacts | IsVerified | DF_CustomerContacts_Verified | 0 | Custom named-constraint SQL |
| 32 | crm | CustomerAddresses | IsDefault | DF_CustomerAddresses_Default | 0 | Custom named-constraint SQL |
| 33 | crm | CustomerInteractions | OccurredAtUtc | DF_CustomerInteractions_Occurred | SYSUTCDATETIME() | Custom named-constraint SQL |
| 34 | crm | ServiceRequests | Priority | DF_ServiceRequests_Priority | 2 | Custom named-constraint SQL |
| 35 | crm | ServiceRequests | Status | DF_ServiceRequests_Status | 1 | Custom named-constraint SQL |
| 36 | crm | ServiceRequests | CreatedAtUtc | DF_ServiceRequests_Created | SYSUTCDATETIME() | Custom named-constraint SQL |
| 37 | catalog | BookWorks | CreatedAtUtc | DF_BookWorks_Created | SYSUTCDATETIME() | Custom named-constraint SQL |
| 38 | catalog | BookWorkAuthors | AuthorOrder | DF_BookWorkAuthors_Order | 1 | Custom named-constraint SQL |
| 39 | circulation | BookCopies | ConditionStatus | DF_BookCopies_Condition | 1 | Custom named-constraint SQL |
| 40 | circulation | BookCopies | CirculationStatus | DF_BookCopies_Status | 1 | Custom named-constraint SQL |
| 41 | circulation | BookCopies | IsDeleted | DF_BookCopies_Deleted | 0 | Custom named-constraint SQL |
| 42 | membership | MembershipPlans | IsActive | DF_MembershipPlans_Active | 1 | Custom named-constraint SQL |
| 43 | membership | CustomerMemberships | CreatedAtUtc | DF_CustomerMemberships_Created | SYSUTCDATETIME() | Custom named-constraint SQL |
| 44 | circulation | BorrowingRules | MaxRenewals | DF_BorrowingRules_Renewals | 0 | Custom named-constraint SQL |
| 45 | circulation | BorrowingRules | FinePerDay | DF_BorrowingRules_Fine | 0 | Custom named-constraint SQL |
| 46 | circulation | BorrowingRules | IsActive | DF_BorrowingRules_Active | 1 | Custom named-constraint SQL |
| 47 | circulation | BookReservations | RequestedAtUtc | DF_BookReservations_Requested | SYSUTCDATETIME() | Custom named-constraint SQL |
| 48 | inventory | Products | IsActive | DF_Products_Active | 1 | Custom named-constraint SQL |
| 49 | inventory | Warehouses | IsActive | DF_Warehouses_Active | 1 | Custom named-constraint SQL |
| 50 | inventory | StockBalances | QuantityOnHand | DF_StockBalances_Qty | 0 | Custom named-constraint SQL |
| 51 | inventory | StockBalances | QuantityReserved | DF_StockBalances_Reserved | 0 | Custom named-constraint SQL |
| 52 | inventory | StockMovements | OccurredAtUtc | DF_StockMovements_Occurred | SYSUTCDATETIME() | Custom named-constraint SQL |
| 53 | inventory | Suppliers | IsActive | DF_Suppliers_Active | 1 | Custom named-constraint SQL |
| 54 | shop | Storefronts | IsActive | DF_Storefronts_Active | 1 | Custom named-constraint SQL |
| 55 | shop | ProductListings | IsPublished | DF_ProductListings_Published | 0 | Custom named-constraint SQL |
| 56 | shop | Carts | CreatedAtUtc | DF_Carts_Created | SYSUTCDATETIME() | Custom named-constraint SQL |
| 57 | shop | Orders | DiscountTotal | DF_Orders_Discount | 0 | Custom named-constraint SQL |
| 58 | shop | Orders | ShippingTotal | DF_Orders_Shipping | 0 | Custom named-constraint SQL |
| 59 | shop | Orders | CreatedAtUtc | DF_Orders_Created | SYSUTCDATETIME() | Custom named-constraint SQL |
| 60 | finance | Invoices | TaxTotal | DF_Invoices_Tax | 0 | Custom named-constraint SQL |
| 61 | finance | Payments | CreatedAtUtc | DF_Payments_Created | SYSUTCDATETIME() | Custom named-constraint SQL |
| 62 | finance | Refunds | RequestedAtUtc | DF_Refunds_Requested | SYSUTCDATETIME() | Custom named-constraint SQL |
| 63 | finance | Expenses | RecordedAtUtc | DF_Expenses_Recorded | SYSUTCDATETIME() | Custom named-constraint SQL |
| 64 | finance | PayrollPeriods | CreatedAtUtc | DF_PayrollPeriods_Created | SYSUTCDATETIME() | Custom named-constraint SQL |
| 65 | finance | EmployeeSalaryRecords | CreatedAtUtc | DF_EmployeeSalary_Created | SYSUTCDATETIME() | Custom named-constraint SQL |
| 66 | messaging | Conversations | CreatedAtUtc | DF_Conversations_Created | SYSUTCDATETIME() | Custom named-constraint SQL |
| 67 | messaging | Conversations | IsClosed | DF_Conversations_Closed | 0 | Custom named-constraint SQL |
| 68 | messaging | ConversationParticipants | JoinedAtUtc | DF_ConversationParticipants_Joined | SYSUTCDATETIME() | Custom named-constraint SQL |
| 69 | messaging | Messages | SentAtUtc | DF_Messages_Sent | SYSUTCDATETIME() | Custom named-constraint SQL |
| 70 | notifications | UserNotifications | CreatedAtUtc | DF_UserNotifications_Created | SYSUTCDATETIME() | Custom named-constraint SQL |
| 71 | files | FileAssets | CreatedAtUtc | DF_FileAssets_Created | SYSUTCDATETIME() | Custom named-constraint SQL |
| 72 | files | FileAssets | IsDeleted | DF_FileAssets_Deleted | 0 | Custom named-constraint SQL |
| 73 | devices | Cameras | IsRecordingEnabled | DF_Cameras_Recording | 0 | Custom named-constraint SQL |
| 74 | devices | DeviceCommands | RequestedAtUtc | DF_DeviceCommands_Requested | SYSUTCDATETIME() | Custom named-constraint SQL |
| 75 | devices | VideoEvidenceClips | LegalHold | DF_VideoEvidence_LegalHold | 0 | Custom named-constraint SQL |
| 76 | devices | VideoEvidenceClips | CreatedAtUtc | DF_VideoEvidence_Created | SYSUTCDATETIME() | Custom named-constraint SQL |
| 77 | facilities | Resources | IsReservable | DF_Resources_Reservable | 1 | Custom named-constraint SQL |
| 78 | facilities | Resources | IsActive | DF_Resources_Active | 1 | Custom named-constraint SQL |
| 79 | facilities | ResourceReservations | CreatedAtUtc | DF_ResourceReservations_Created | SYSUTCDATETIME() | Custom named-constraint SQL |
| 80 | audit | ActivityEvents | OccurredAtUtc | DF_ActivityEvents_Occurred | SYSUTCDATETIME() | Custom named-constraint SQL |
| 81 | crm | CustomerProfiles | Gender | DF_CustomerProfiles_Gender | (0) | Custom named-constraint SQL |

## 6. SQL Server UNIQUE objects and EF mappings

The source catalog contains 61 SQL UNIQUE constraints.

- 26 are represented as EF alternate keys because they are non-nullable and needed as FK principal candidates.
- 35 are represented as EF unique indexes and must remain identifiable as source SQL UNIQUE constraints for migration parity.

EF Core 8 distinguishes:

- `HasAlternateKey()`: EF key metadata used as a principal key.
- `HasIndex(...).IsUnique()`: EF index metadata enforcing uniqueness but not a model key.
- A SQL `UNIQUE` constraint and a unique index both enforce uniqueness but differ in SQL object metadata and EF migration generation. The source object names and definitions remain authoritative.

### 26 alternate keys

| Table | Alternate key | Ordered columns |
|---|---|---|
| organization.Branches | UQ_Branches_Tenant_Branch | TenantId, BranchId |
| security.UserTenantAccess | UQ_UserTenantAccess | UserId, TenantId |
| staff.EmployeeProfiles | UQ_EmployeeProfiles_Tenant_Id | TenantId, EmployeeProfileId |
| crm.CustomerProfiles | UQ_CustomerProfiles_Tenant_Id | TenantId, CustomerProfileId |
| circulation.BookCopies | UQ_BookCopies_Tenant_Id | TenantId, BookCopyId |
| membership.MembershipPlans | UQ_MembershipPlans_Tenant_Id | TenantId, MembershipPlanId |
| inventory.Products | UQ_Products_Tenant_Id | TenantId, ProductId |
| inventory.Warehouses | UQ_Warehouses_Tenant_Id | TenantId, WarehouseId |
| shop.Storefronts | UQ_Storefronts_Tenant_Id | TenantId, StorefrontId |
| shop.ProductListings | UQ_ProductListings_Tenant_Id | TenantId, ProductListingId |
| shop.Orders | UQ_Orders_Tenant_Id | TenantId, OrderId |
| messaging.ConversationParticipants | UQ_ConversationParticipants | ConversationId, UserId |
| devices.Devices | UQ_Devices_Tenant_Id | TenantId, DeviceId |
| facilities.Resources | UQ_Resources_Tenant_Id | TenantId, ResourceId |
| messaging.Conversations | UQ_Conversations_Tenant_Id | TenantId, ConversationId |
| crm.CustomerTags | UQ_CustomerTags_Tenant_Id | TenantId, CustomerTagId |
| finance.PayrollPeriods | UQ_PayrollPeriods_Tenant_Id | TenantId, PayrollPeriodId |
| devices.Devices | UQ_Devices_Tenant_Device_Branch | TenantId, DeviceId, BranchId |
| devices.Cameras | UQ_Cameras_Tenant_Branch_Id | TenantId, BranchId, CameraId |
| devices.SecurityIncidents | UQ_SecurityIncidents_Tenant_Id | TenantId, SecurityIncidentId |
| shop.ProductListings | UQ_ProductListings_Tenant_Storefront_Currency | TenantId, StorefrontId, ProductListingId, CurrencyCode |
| shop.Carts | UQ_Carts_Tenant_Storefront_Currency | TenantId, StorefrontId, CartId, CurrencyCode |
| shop.Orders | UQ_Orders_Tenant_Storefront_Currency | TenantId, StorefrontId, OrderId, CurrencyCode |
| finance.Invoices | UQ_Invoices_Tenant_Id_Currency | TenantId, InvoiceId, CurrencyCode |
| finance.Payments | UQ_Payments_Tenant_Id_Currency | TenantId, PaymentId, CurrencyCode |
| shop.Orders | UQ_Orders_Tenant_Order_FulfillmentMethod | TenantId, OrderId, FulfillmentMethod |

### Complete 35 unique-index mapping

These source objects must remain actual SQL Server `UNIQUE` constraints unless future independent SQL parity review approves an object-type difference. EF should retain each as a unique index for model purposes and migration SQL should create the named SQL constraint for exact parity.

| Table | Constraint name | Ordered columns | EF implementation | Migration approach |
|---|---|---|---|---|
| platform.Tenants | UQ_Tenants_Code | TenantCode | HasIndex().IsUnique() | Custom named UNIQUE SQL |
| platform.PlatformPlans | UQ_PlatformPlans_Code | Code | HasIndex().IsUnique() | Custom named UNIQUE SQL |
| platform.TenantSubscriptions | UQ_TenantSubs_TenantId | TenantId, TenantSubscriptionId | HasIndex().IsUnique() | Custom named UNIQUE SQL |
| organization.Branches | UQ_Branches_Code | TenantId, BranchCode | HasIndex().IsUnique() | Custom named UNIQUE SQL |
| organization.TenantSettings | UQ_TenantSettings_Key | TenantId, SettingKey | HasIndex().IsUnique() | Custom named UNIQUE SQL |
| organization.BranchServices | UQ_BranchServices | TenantId, BranchId, ServiceCode | HasIndex().IsUnique() | Custom named UNIQUE SQL |
| identity.Users | UQ_Users_UserName | UserName | HasIndex().IsUnique() | Custom named UNIQUE SQL |
| security.Roles | UQ_Roles_Tenant_Code | TenantId, Code | HasIndex().IsUnique().HasFilter(null) | Custom unfiltered named UNIQUE SQL |
| security.Permissions | UQ_Permissions_Code | Code | HasIndex().IsUnique() | Custom named UNIQUE SQL |
| staff.EmployeeProfiles | UQ_EmployeeProfiles_Number | TenantId, EmployeeNumber | HasIndex().IsUnique() | Custom named UNIQUE SQL |
| staff.EmployeeProfiles | UQ_EmployeeProfiles_User | TenantId, UserId | HasIndex().IsUnique() | Custom named UNIQUE SQL |
| crm.CustomerProfiles | UQ_CustomerProfiles_Number | TenantId, CustomerNumber | HasIndex().IsUnique() | Custom named UNIQUE SQL |
| crm.CustomerTags | UQ_CustomerTags | TenantId, Name | HasIndex().IsUnique() | Custom named UNIQUE SQL |
| crm.ServiceRequests | UQ_ServiceRequests_Number | TenantId, RequestNumber | HasIndex().IsUnique() | Custom named UNIQUE SQL |
| catalog.Publishers | UQ_Publishers_Name | Name | HasIndex().IsUnique() | Custom named UNIQUE SQL |
| circulation.BookCopies | UQ_BookCopies_Barcode | TenantId, Barcode | HasIndex().IsUnique() | Custom named UNIQUE SQL |
| inventory.Products | UQ_Products_SKU | TenantId, SKU | HasIndex().IsUnique() | Custom named UNIQUE SQL |
| inventory.Warehouses | UQ_Warehouses_Code | TenantId, Code | HasIndex().IsUnique() | Custom named UNIQUE SQL |
| inventory.StockBalances | UQ_StockBalances | TenantId, WarehouseId, ProductId | HasIndex().IsUnique() | Custom named UNIQUE SQL |
| inventory.Suppliers | UQ_Suppliers_Tenant_Id | TenantId, SupplierId | HasIndex().IsUnique() | Custom named UNIQUE SQL |
| shop.Orders | UQ_Orders_Number | TenantId, OrderNumber | HasIndex().IsUnique() | Custom named UNIQUE SQL |
| finance.Invoices | UQ_Invoices_Tenant_Id | TenantId, InvoiceId | HasIndex().IsUnique() | Custom named UNIQUE SQL |
| finance.Invoices | UQ_Invoices_Number | TenantId, InvoiceNumber | HasIndex().IsUnique() | Custom named UNIQUE SQL |
| finance.PaymentAttempts | UQ_PaymentAttempts | PaymentId, AttemptNumber | HasIndex().IsUnique() | Custom named UNIQUE SQL |
| finance.PayrollPeriods | UQ_PayrollPeriods | TenantId, PeriodStart, PeriodEnd | HasIndex().IsUnique() | Custom named UNIQUE SQL |
| finance.Payslips | UQ_Payslips | PayrollPeriodId, EmployeeProfileId | HasIndex().IsUnique() | Custom named UNIQUE SQL |
| devices.Devices | UQ_Devices_Code | TenantId, DeviceCode | HasIndex().IsUnique() | Custom named UNIQUE SQL |
| devices.Cameras | UQ_Cameras_Device | DeviceId | HasIndex().IsUnique() | Custom named UNIQUE SQL |
| facilities.Resources | UQ_Resources_Code | TenantId, BranchId, ResourceCode | HasIndex().IsUnique() | Custom named UNIQUE SQL |
| shop.Carts | UQ_Carts_Tenant_Id | TenantId, CartId | HasIndex().IsUnique() | Custom named UNIQUE SQL |
| finance.Payments | UQ_Payments_Tenant_Id | TenantId, PaymentId | HasIndex().IsUnique() | Custom named UNIQUE SQL |
| files.FileAssets | UQ_FileAssets_Tenant_Id | TenantId, FileAssetId | HasIndex().IsUnique().HasFilter(null) | Custom unfiltered named UNIQUE SQL |
| catalog.BookWorkAuthors | UQ_BookWorkAuthors_Work_Order | BookWorkId, AuthorOrder | HasIndex().IsUnique() | Custom named UNIQUE SQL |
| shop.Storefronts | UQ_Storefronts_Tenant_Name | TenantId, Name | HasIndex().IsUnique() | Custom named UNIQUE SQL |
| shop.CartItems | UQ_CartItems_OneListingPerCart | TenantId, CartId, ProductListingId | HasIndex().IsUnique() | Custom named UNIQUE SQL |

EF Core 8 migration scaffolding may create `CreateIndex` calls for these objects. Review and replace them with SQL `ALTER TABLE ... ADD CONSTRAINT ... UNIQUE (...)` operations where exact object parity is required. Do not silently leave unique indexes. Keep the EF model unique index metadata so future snapshots remain stable.

Two special nullable rules require no provider-added `IS NOT NULL` filter:

- `security.Roles.UQ_Roles_Tenant_Code`
- `files.FileAssets.UQ_FileAssets_Tenant_Id`

The EF model keeps `.HasFilter(null)`. The SQL migration must preserve the actual unique constraint semantics without an added filter.

## 7. Composite tenant foreign key

`FK_VideoEvidence_FileTenant` is the only documented physical/EF navigation exception:

- Dependent: `devices.VideoEvidenceClips`
- Dependent columns: `TenantId, FileAssetId`
- Principal: `files.FileAssets`
- Principal columns: `TenantId, FileAssetId`
- Constraint name: `FK_VideoEvidence_FileTenant`
- Delete behavior: `NoAction`

The EF relationship intentionally maps `FileAssetId` to `FileAssetId` rather than `(TenantId, FileAssetId)`, because `files.FileAssets.TenantId` is nullable and EF alternate keys cannot contain nullable key properties.

The existing EF mapping is:

- `.HasForeignKey(e => e.FileAssetId)`
- `.HasPrincipalKey(p => p.FileAssetId)`
- `.HasConstraintName("FK_VideoEvidence_FileTenant")`
- `.OnDelete(DeleteBehavior.NoAction)`

This EF navigation does not weaken tenant isolation in the SQL schema. The initial migration must add the physical composite foreign key with both tenant and file asset columns after the referenced candidate objects exist.

Recommended migration operation:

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

Do not leave both this composite constraint and a generated one-column FK.

## 8. EF Core 8 limitations

- EF Core 8 migration scaffolding does not preserve 81 SQL DEFAULT constraint names in model metadata.
- EF Core 8 migration scaffolding may emit unique indexes for source UNIQUE constraints.
- EF Core 8 cannot represent `FileAssets.TenantId` as an alternate-key component because it is nullable.
- EF Core 8 migration snapshot metadata is not a complete SQL Server object-fingerprint tool.
- EF 8 model verification does not connect to or compare a live database.
- Migration-generated SQL must be reviewed against the approved source and an isolated SQL catalog.
- Do not use EF 10 named-default APIs or package upgrades.

## 9. Recommended migration implementation architecture

### Existing tooling

Keep the current architecture:

- Migration owner: `LibraryERP.Infrastructure`
- DbContext: `LibraryErpDbContext`
- CLI/startup project: `LibraryERP.MigrationsHost`
- Design-time factory: `LibraryErpDesignTimeDbContextFactory`
- Migrations assembly: Infrastructure assembly
- Output directory: `LibraryERP.Infrastructure/Migrations`
- EF Core/SQL Server/Design/`dotnet-ef`: 8.0.34

No second migrations project is justified.

### Design-time factory

The existing factory is suitable for migration generation. It requires `LIBRARYERP_DESIGN_TIME_CONNECTION`, uses SQL Server options, and sets the Infrastructure migrations assembly. It does not open a database connection itself.

Reliability requirements for future implementation:

- Keep a clear environment-variable-only design-time configuration.
- Do not add a production/fallback connection string.
- Do not print credentials.
- Keep `--verify-model` database-independent.
- Reject missing design-time configuration with a clear error.

Migration generation itself only needs a buildable context and design-time connection; it does not prove database parity.

## 10. Fresh database strategy

1. Create an isolated empty SQL Server database.
2. Scaffold only the reviewed initial C# migration and model snapshot.
3. Replace or supplement generated operations for named defaults, source unique objects, and the composite VideoEvidence FK.
4. Apply the initial migration with EF Core migration history enabled.
5. Verify migration history contains the exact initial migration ID.
6. Compare SQL Server catalog metadata against the approved v0.4 inventory:
   - 67 tables and 553 columns
   - 67 PKs
   - 61 UNIQUE constraints
   - 117 FKs
   - 109 CHECK constraints
   - 24 standalone indexes
   - 81 named defaults
   - 60 identities
   - 7 rowversions
   - filtered and composite exceptions
7. Apply an isolated future incremental migration and verify it produces only the intended diff.

The approved fresh-deployment SQL script may be used as a reference fixture for a disposable test database. It must not become the ongoing migration mechanism or be executed against an existing/project database.

## 11. Existing database adoption strategy

Existing v0.4 data must not receive the initial migration's `Up` schema creation operations.

Before adoption:

1. Require an explicit target-approval command and a non-production or documented production target.
2. Refuse system databases and unexpected/empty targets.
3. Inspect the database catalog and migration history.
4. Verify every approved schema object, exact names/order/types/filters/expressions/identity/rowversion and constraint trust.
5. Verify data integrity for keys, unique candidates, checks, foreign keys and existing tenant relationships.
6. Reject unknown migration-history rows or contradictory history.
7. Require independent review of any mismatch; do not repair or clean data automatically.
8. Only after complete parity verification, create/extend EF migration history and insert exactly the initial migration ID and EF product version in a transaction.

Migration history insertion proves only that EF bookkeeping was recorded. It is not evidence of schema compatibility. No adoption command or history write should be implemented before the catalog preflight.

Adoption must preserve:

- Existing tables and data.
- All constraint names and definitions.
- Composite tenant equality.
- Unique/filter semantics.
- Database migration history integrity.

Rollbacks can drop data or objects. Existing database adoption therefore requires backup, recovery testing, and a reviewed rollback/stop procedure.

## 12. Initial migration implementation plan

1. Scaffold `InitialV04` in `LibraryERP.Infrastructure/Migrations`.
2. Keep MigrationsHost as the startup project.
3. Inspect generated `Up`, `Down`, designer metadata, and model snapshot.
4. Replace or supplement generated DDL for:
   - 81 named defaults.
   - 35 source UNIQUE constraints.
   - `FK_VideoEvidence_FileTenant`.
   - nullable unique filter semantics.
5. Remove unintended generated FK indexes or verify that they are intentional.
6. Review all 67 table operations and 553 column operations.
7. Run `--verify-model`.
8. Apply only to a disposable fresh SQL Server database.
9. Run catalog parity and migration-history tests.
10. Independently review the migration diff before adoption testing.
11. Do not execute the migration against existing production or project data.

The initial migration implementation is a separate future phase and requires explicit approval.

## 13. Risks and unresolved issues

- No live SQL Server database or migration history was inspected.
- The approved SQL source has not been runtime-verified against the local environment by this task.
- Exact physical object parity is required for 81 defaults and 35 unique constraints.
- The baseline-adoption implementation must not rely on migration history alone.
- Partial migration DDL and rollback behavior require isolated SQL Server testing.
- Existing database data may violate constraints even if catalog metadata appears correct.
- The composite FileAsset FK must never be replaced with a one-column EF-only relationship.
- The two nullable unique rules must remain unfiltered.
- The initial migration must not be applied to any existing project database.

## 14. Validation results

The complete build pipeline was run:

`powershell.exe -NoProfile -ExecutionPolicy Bypass -File '.\build.ps1'`

Result: exit code `0`.

Passed:

- Repository structure validator.
- Domain static validator.
- Foreign-key CLR compatibility validator.
- Infrastructure static validator.
- Infrastructure deep audit.
- `dotnet-ef` 8.0.34 restore.
- Solution restore.
- Release solution build: 0 warnings and 0 errors.
- Application tests: 10 passed.
- Web tests: 8 passed.
- EF runtime model verification.

EF model verification confirmed:

- 67 entity types.
- 553 scalar properties.
- 67 primary keys.
- 26 alternate keys.
- 117 foreign keys.
- 59 indexes.
- 45 unique indexes.
- 109 CHECK constraints.
- 81 SQL default expressions.
- 60 identity columns.
- 7 rowversions.
- 36 enum byte conversions.
- 0 shadow properties.

Additional metadata checks confirmed:

- Domain, Infrastructure, and source status-dictionary SHA-256 values are equal.
- Domain and Infrastructure entity lists are equal.
- Domain and Infrastructure enum lists are equal.
- Domain and Infrastructure foreign-key lists are equal.
- Fulfillment CLR compatibility is canonical `FulfillmentMethod`.
- SQL column name `FulfillmentType` remains unchanged.
- `git diff --check` passed.
- No migration directory files or migration class/snapshot files were created.
- No database connection or database operation was performed.

## 15. Final go/no-go recommendation

**CONDITIONAL GO** for the separate Phase 2-C initial-migration implementation, but only after independent review approves:

1. The exact 81 default migration DDL.
2. The exact 35 SQL UNIQUE constraint migration DDL.
3. The composite `FK_VideoEvidence_FileTenant` migration operation.
4. The existing-database preflight and history-adoption design.
5. The isolated SQL Server test strategy.

Do not start Phase 2-C automatically.
