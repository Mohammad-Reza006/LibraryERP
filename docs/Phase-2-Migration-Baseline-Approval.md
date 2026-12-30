# Phase 2 Migration Baseline Approval

**Repository:** `C:\Users\2025\Documents\GitHub\LibraryERP`
**Branch:** `feature/phase-02-ef-migration-baseline-rebased`
**HEAD:** `fcd74f83f7a7e129838ecbd5fd7777c2ed094ba3`
**Scope:** Migration design and approval only. No migration or snapshot was created and no database was accessed.

## 1. Executive decision

**APPROVED — READY FOR MASTER PROMPT 02-E**

This approval is limited to migration implementation design. It authorizes no database operation and no migration implementation in the current phase.

Approval is supported by the following verified facts:

- The approved SQL source hash is `7e037c765f75636bcef6134106824df00bfe968b38f9c47e0bd5ed29e689b535`.
- Domain and Infrastructure schema models contain the same 67 entities, 553 columns, 36 enum entries, and 117 foreign keys.
- EF runtime model verification reports 67 entities, 553 properties, 67 primary keys, 26 alternate keys, 117 foreign keys, 59 indexes, 109 CHECK constraints, 81 SQL default expressions, 60 identities, 7 rowversions, 36 enum byte conversions, and zero shadow properties.
- The approved source catalog records 81 named defaults, 61 SQL UNIQUE constraints, 24 standalone indexes, and 109 CHECK constraints.
- The source catalog and EF model agree on the fulfillment and composite tenant-FK exceptions.

The implementation remains conditional on the migration review and disposable SQL Server parity tests specified below.

## 2. Authoritative sources

The approved SQL source is authoritative for physical object names, column names/types, constraint names, definitions, identity, and rowversion behavior:

- `LibraryERP.Domain/docs/source/LibraryERP_v0.4_Create_All_Tables_Phase8.sql`
- SHA-256: `7e037c765f75636bcef6134106824df00bfe968b38f9c47e0bd5ed29e689b535`

Authoritative metadata:

- `LibraryERP.Domain/docs/SqlSchemaModel.json`
- `LibraryERP.Infrastructure/docs/SqlSchemaModel.json`
- `LibraryERP.Infrastructure/docs/Sql-Defaults-Catalog.json`
- `LibraryERP.Infrastructure/docs/Sql-Persistence-Catalog.json`
- `LibraryERP.Infrastructure/docs/Migration-SQL-Exceptions.md`
- `LibraryERP.Domain/docs/source/LibraryERP_v0.4_Status_Type_Dictionary_Final.md`

Source disagreement found and resolved:

- The Infrastructure status-dictionary hash was corrected to `7012f48e0f6c29f0a574b7f432b86f617b9a4720de02450b589a4688e4e2c81f`, matching the approved source.
- The Infrastructure fulfillment enum label was reconciled to `FulfillmentMethod`.
- `FulfillmentType` remains a physical SQL column/property name.

No entity, SQL source, or EF configuration change is required for that reconciliation.

## 3. Verified database inventory

| Object | Verified count |
|---|---:|
| Schemas | 18 |
| Tables/entities | 67 |
| Scalar SQL columns | 553 |
| Primary keys | 67 |
| SQL foreign keys / EF relationships | 117 |
| SQL UNIQUE constraints | 61 |
| EF alternate keys | 26 |
| EF unique indexes representing SQL UNIQUE rules | 35 |
| Standalone SQL indexes | 24 |
| EF model indexes | 59 |
| Runtime unique EF indexes | 45 |
| CHECK constraints | 109 |
| Named SQL DEFAULT constraints | 81 |
| Identity columns | 60 |
| RowVersion columns | 7 |
| Enum-byte mappings | 36 |
| Shadow properties | 0 |

The runtime count of 45 unique EF indexes includes the 35 source UNIQUE rules plus 10 standalone unique indexes. It is not a 45-object count of SQL UNIQUE constraints.

## 4. Complete named default constraints inventory

The SQL source and `Sql-Defaults-Catalog.json` contain 81 exact names and expressions. EF model metadata has 81 default SQL expressions. It does not preserve SQL default constraint names.

| # | Schema | Table | Column | Constraint | Expression |
|---:|---|---|---|---|---|
| 1 | platform | Tenants | TenantId | DF_Tenants_Id | NEWSEQUENTIALID() |
| 2 | platform | Tenants | DefaultCurrency | DF_Tenants_Currency | 'IRR' |
| 3 | platform | Tenants | DefaultTimeZoneId | DF_Tenants_TimeZone | 'Asia/Tehran' |
| 4 | platform | Tenants | Status | DF_Tenants_Status | 1 |
| 5 | platform | Tenants | CreatedAtUtc | DF_Tenants_Created | SYSUTCDATETIME() |
| 6 | platform | Tenants | IsDeleted | DF_Tenants_Deleted | 0 |
| 7 | platform | PlatformPlans | IsActive | DF_PlatformPlans_Active | 1 |
| 8 | platform | TenantSubscriptions | CreatedAtUtc | DF_TenantSubs_Created | SYSUTCDATETIME() |
| 9 | organization | Branches | BranchId | DF_Branches_Id | NEWSEQUENTIALID() |
| 10 | organization | Branches | IsPublic | DF_Branches_Public | 0 |
| 11 | organization | Branches | IsActive | DF_Branches_Active | 1 |
| 12 | organization | Branches | CreatedAtUtc | DF_Branches_Created | SYSUTCDATETIME() |
| 13 | organization | TenantSettings | UpdatedAtUtc | DF_TenantSettings_Updated | SYSUTCDATETIME() |
| 14 | organization | BranchServices | IsEnabled | DF_BranchServices_Enabled | 1 |
| 15 | identity | Users | UserId | DF_Users_Id | NEWSEQUENTIALID() |
| 16 | identity | Users | EmailConfirmed | DF_Users_EmailConfirmed | 0 |
| 17 | identity | Users | PhoneConfirmed | DF_Users_PhoneConfirmed | 0 |
| 18 | identity | Users | IsActive | DF_Users_Active | 1 |
| 19 | identity | Users | CreatedAtUtc | DF_Users_Created | SYSUTCDATETIME() |
| 20 | security | Roles | IsSystemRole | DF_Roles_System | 0 |
| 21 | security | UserTenantAccess | IsActive | DF_UserTenantAccess_Active | 1 |
| 22 | security | UserTenantAccess | JoinedAtUtc | DF_UserTenantAccess_Joined | SYSUTCDATETIME() |
| 23 | security | UserRoleAssignments | AssignedAtUtc | DF_UserRoleAssignments_Assigned | SYSUTCDATETIME() |
| 24 | staff | EmployeeProfiles | EmploymentStatus | DF_EmployeeProfiles_Status | 1 |
| 25 | staff | EmployeeProfiles | CreatedAtUtc | DF_EmployeeProfiles_Created | SYSUTCDATETIME() |
| 26 | staff | EmployeeBranchAssignments | IsPrimary | DF_EmployeeBranch_Primary | 0 |
| 27 | crm | CustomerProfiles | Status | DF_CustomerProfiles_Status | 1 |
| 28 | crm | CustomerProfiles | CreatedAtUtc | DF_CustomerProfiles_Created | SYSUTCDATETIME() |
| 29 | crm | CustomerProfiles | IsDeleted | DF_CustomerProfiles_Deleted | 0 |
| 30 | crm | CustomerContacts | IsPrimary | DF_CustomerContacts_Primary | 0 |
| 31 | crm | CustomerContacts | IsVerified | DF_CustomerContacts_Verified | 0 |
| 32 | crm | CustomerAddresses | IsDefault | DF_CustomerAddresses_Default | 0 |
| 33 | crm | CustomerInteractions | OccurredAtUtc | DF_CustomerInteractions_Occurred | SYSUTCDATETIME() |
| 34 | crm | ServiceRequests | Priority | DF_ServiceRequests_Priority | 2 |
| 35 | crm | ServiceRequests | Status | DF_ServiceRequests_Status | 1 |
| 36 | crm | ServiceRequests | CreatedAtUtc | DF_ServiceRequests_Created | SYSUTCDATETIME() |
| 37 | catalog | BookWorks | CreatedAtUtc | DF_BookWorks_Created | SYSUTCDATETIME() |
| 38 | catalog | BookWorkAuthors | AuthorOrder | DF_BookWorkAuthors_Order | 1 |
| 39 | circulation | BookCopies | ConditionStatus | DF_BookCopies_Condition | 1 |
| 40 | circulation | BookCopies | CirculationStatus | DF_BookCopies_Status | 1 |
| 41 | circulation | BookCopies | IsDeleted | DF_BookCopies_Deleted | 0 |
| 42 | membership | MembershipPlans | IsActive | DF_MembershipPlans_Active | 1 |
| 43 | membership | CustomerMemberships | CreatedAtUtc | DF_CustomerMemberships_Created | SYSUTCDATETIME() |
| 44 | circulation | BorrowingRules | MaxRenewals | DF_BorrowingRules_Renewals | 0 |
| 45 | circulation | BorrowingRules | FinePerDay | DF_BorrowingRules_Fine | 0 |
| 46 | circulation | BorrowingRules | IsActive | DF_BorrowingRules_Active | 1 |
| 47 | circulation | BookReservations | RequestedAtUtc | DF_BookReservations_Requested | SYSUTCDATETIME() |
| 48 | inventory | Products | IsActive | DF_Products_Active | 1 |
| 49 | inventory | Warehouses | IsActive | DF_Warehouses_Active | 1 |
| 50 | inventory | StockBalances | QuantityOnHand | DF_StockBalances_Qty | 0 |
| 51 | inventory | StockBalances | QuantityReserved | DF_StockBalances_Reserved | 0 |
| 52 | inventory | StockMovements | OccurredAtUtc | DF_StockMovements_Occurred | SYSUTCDATETIME() |
| 53 | inventory | Suppliers | IsActive | DF_Suppliers_Active | 1 |
| 54 | shop | Storefronts | IsActive | DF_Storefronts_Active | 1 |
| 55 | shop | ProductListings | IsPublished | DF_ProductListings_Published | 0 |
| 56 | shop | Carts | CreatedAtUtc | DF_Carts_Created | SYSUTCDATETIME() |
| 57 | shop | Orders | DiscountTotal | DF_Orders_Discount | 0 |
| 58 | shop | Orders | ShippingTotal | DF_Orders_Shipping | 0 |
| 59 | shop | Orders | CreatedAtUtc | DF_Orders_Created | SYSUTCDATETIME() |
| 60 | finance | Invoices | TaxTotal | DF_Invoices_Tax | 0 |
| 61 | finance | Payments | CreatedAtUtc | DF_Payments_Created | SYSUTCDATETIME() |
| 62 | finance | Refunds | RequestedAtUtc | DF_Refunds_Requested | SYSUTCDATETIME() |
| 63 | finance | Expenses | RecordedAtUtc | DF_Expenses_Recorded | SYSUTCDATETIME() |
| 64 | finance | PayrollPeriods | CreatedAtUtc | DF_PayrollPeriods_Created | SYSUTCDATETIME() |
| 65 | finance | EmployeeSalaryRecords | CreatedAtUtc | DF_EmployeeSalary_Created | SYSUTCDATETIME() |
| 66 | messaging | Conversations | CreatedAtUtc | DF_Conversations_Created | SYSUTCDATETIME() |
| 67 | messaging | Conversations | IsClosed | DF_Conversations_Closed | 0 |
| 68 | messaging | ConversationParticipants | JoinedAtUtc | DF_ConversationParticipants_Joined | SYSUTCDATETIME() |
| 69 | messaging | Messages | SentAtUtc | DF_Messages_Sent | SYSUTCDATETIME() |
| 70 | notifications | UserNotifications | CreatedAtUtc | DF_UserNotifications_Created | SYSUTCDATETIME() |
| 71 | files | FileAssets | CreatedAtUtc | DF_FileAssets_Created | SYSUTCDATETIME() |
| 72 | files | FileAssets | IsDeleted | DF_FileAssets_Deleted | 0 |
| 73 | devices | Cameras | IsRecordingEnabled | DF_Cameras_Recording | 0 |
| 74 | devices | DeviceCommands | RequestedAtUtc | DF_DeviceCommands_Requested | SYSUTCDATETIME() |
| 75 | devices | VideoEvidenceClips | LegalHold | DF_VideoEvidence_LegalHold | 0 |
| 76 | devices | VideoEvidenceClips | CreatedAtUtc | DF_VideoEvidence_Created | SYSUTCDATETIME() |
| 77 | facilities | Resources | IsReservable | DF_Resources_Reservable | 1 |
| 78 | facilities | Resources | IsActive | DF_Resources_Active | 1 |
| 79 | facilities | ResourceReservations | CreatedAtUtc | DF_ResourceReservations_Created | SYSUTCDATETIME() |
| 80 | audit | ActivityEvents | OccurredAtUtc | DF_ActivityEvents_Occurred | SYSUTCDATETIME() |
| 81 | crm | CustomerProfiles | Gender | DF_CustomerProfiles_Gender | (0) |

Implementation rule:

- Each generated `AddColumn` or `AlterColumn` must retain EF model default expression metadata only when exact expression/type behavior is covered.
- Each named default must be added by reviewed `migrationBuilder.Sql(...)` with `ALTER TABLE [schema].[table] ADD CONSTRAINT [name] DEFAULT ([expression]) FOR [column];`.
- The initial migration must not generate an unnamed EF default and then also add the named default to the same column.
- The `Up` order must add each table/column, then add named defaults after relevant columns exist.
- The `Down` order must drop matching constraints before dropping or altering dependent columns/tables.
- If the EF provider already emits one default expression, the migration must be adjusted to remove duplicate provider DDL and keep only the explicit named SQL Server object plus matching snapshot metadata.

## 5. Complete SQL UNIQUE constraints inventory

All 61 source objects are SQL `UNIQUE` constraints. Classification is based on EF relationship principal use and nullability:

| # | Table | Constraint | Ordered columns | EF representation | Referenced principal | Nullability |
|---:|---|---|---|---|---|---|
| 1 | platform.Tenants | UQ_Tenants_Code | TenantCode | Unique index | No | Not nullable |
| 2 | platform.PlatformPlans | UQ_PlatformPlans_Code | Code | Unique index | No | Not nullable |
| 3 | platform.TenantSubscriptions | UQ_TenantSubs_TenantId | TenantId, TenantSubscriptionId | Unique index | No | Not nullable |
| 4 | organization.Branches | UQ_Branches_Tenant_Branch | TenantId, BranchId | Alternate key | Yes | Not nullable |
| 5 | organization.Branches | UQ_Branches_Code | TenantId, BranchCode | Unique index | No | Not nullable |
| 6 | organization.TenantSettings | UQ_TenantSettings_Key | TenantId, SettingKey | Unique index | No | Not nullable |
| 7 | organization.BranchServices | UQ_BranchServices | TenantId, BranchId, ServiceCode | Unique index | No | Not nullable |
| 8 | identity.Users | UQ_Users_UserName | UserName | Unique index | No | Not nullable |
| 9 | security.Roles | UQ_Roles_Tenant_Code | TenantId, Code | Unique index | No | Nullable |
| 10 | security.Permissions | UQ_Permissions_Code | Code | Unique index | No | Not nullable |
| 11 | security.UserTenantAccess | UQ_UserTenantAccess | UserId, TenantId | Alternate key | Yes | Not nullable |
| 12 | staff.EmployeeProfiles | UQ_EmployeeProfiles_Tenant_Id | TenantId, EmployeeProfileId | Alternate key | Yes | Not nullable |
| 13 | staff.EmployeeProfiles | UQ_EmployeeProfiles_Number | TenantId, EmployeeNumber | Unique index | No | Not nullable |
| 14 | staff.EmployeeProfiles | UQ_EmployeeProfiles_User | TenantId, UserId | Unique index | No | Not nullable |
| 15 | crm.CustomerProfiles | UQ_CustomerProfiles_Tenant_Id | TenantId, CustomerProfileId | Alternate key | Yes | Not nullable |
| 16 | crm.CustomerProfiles | UQ_CustomerProfiles_Number | TenantId, CustomerNumber | Unique index | No | Not nullable |
| 17 | crm.CustomerTags | UQ_CustomerTags | TenantId, Name | Unique index | No | Not nullable |
| 18 | crm.ServiceRequests | UQ_ServiceRequests_Number | TenantId, RequestNumber | Unique index | No | Not nullable |
| 19 | catalog.Publishers | UQ_Publishers_Name | Name | Unique index | No | Not nullable |
| 20 | circulation.BookCopies | UQ_BookCopies_Tenant_Id | TenantId, BookCopyId | Alternate key | Yes | Not nullable |
| 21 | circulation.BookCopies | UQ_BookCopies_Barcode | TenantId, Barcode | Unique index | No | Not nullable |
| 22 | membership.MembershipPlans | UQ_MembershipPlans_Tenant_Id | TenantId, MembershipPlanId | Alternate key | Yes | Not nullable |
| 23 | inventory.Products | UQ_Products_Tenant_Id | TenantId, ProductId | Alternate key | Yes | Not nullable |
| 24 | inventory.Products | UQ_Products_SKU | TenantId, SKU | Unique index | No | Not nullable |
| 25 | inventory.Warehouses | UQ_Warehouses_Tenant_Id | TenantId, WarehouseId | Alternate key | Yes | Not nullable |
| 26 | inventory.Warehouses | UQ_Warehouses_Code | TenantId, Code | Unique index | No | Not nullable |
| 27 | inventory.StockBalances | UQ_StockBalances | TenantId, WarehouseId, ProductId | Unique index | No | Not nullable |
| 28 | inventory.Suppliers | UQ_Suppliers_Tenant_Id | TenantId, SupplierId | Unique index | No | Not nullable |
| 29 | shop.Storefronts | UQ_Storefronts_Tenant_Id | TenantId, StorefrontId | Alternate key | Yes | Not nullable |
| 30 | shop.ProductListings | UQ_ProductListings_Tenant_Id | TenantId, ProductListingId | Alternate key | Yes | Not nullable |
| 31 | shop.Orders | UQ_Orders_Tenant_Id | TenantId, OrderId | Alternate key | Yes | Not nullable |
| 32 | shop.Orders | UQ_Orders_Number | TenantId, OrderNumber | Unique index | No | Not nullable |
| 33 | finance.Invoices | UQ_Invoices_Tenant_Id | TenantId, InvoiceId | Unique index | No | Not nullable |
| 34 | finance.Invoices | UQ_Invoices_Number | TenantId, InvoiceNumber | Unique index | No | Not nullable |
| 35 | finance.PaymentAttempts | UQ_PaymentAttempts | PaymentId, AttemptNumber | Unique index | No | Not nullable |
| 36 | finance.PayrollPeriods | UQ_PayrollPeriods | TenantId, PeriodStart, PeriodEnd | Unique index | No | Not nullable |
| 37 | finance.Payslips | UQ_Payslips | PayrollPeriodId, EmployeeProfileId | Unique index | No | Not nullable |
| 38 | messaging.ConversationParticipants | UQ_ConversationParticipants | ConversationId, UserId | Alternate key | Yes | Not nullable |
| 39 | devices.Devices | UQ_Devices_Tenant_Id | TenantId, DeviceId | Alternate key | Yes | Not nullable |
| 40 | devices.Devices | UQ_Devices_Code | TenantId, DeviceCode | Unique index | No | Not nullable |
| 41 | devices.Cameras | UQ_Cameras_Device | DeviceId | Unique index | No | Not nullable |
| 42 | facilities.Resources | UQ_Resources_Tenant_Id | TenantId, ResourceId | Alternate key | Yes | Not nullable |
| 43 | facilities.Resources | UQ_Resources_Code | TenantId, BranchId, ResourceCode | Unique index | No | Not nullable |
| 44 | messaging.Conversations | UQ_Conversations_Tenant_Id | TenantId, ConversationId | Alternate key | Yes | Not nullable |
| 45 | crm.CustomerTags | UQ_CustomerTags_Tenant_Id | TenantId, CustomerTagId | Alternate key | Yes | Not nullable |
| 46 | shop.Carts | UQ_Carts_Tenant_Id | TenantId, CartId | Unique index | No | Not nullable |
| 47 | finance.Payments | UQ_Payments_Tenant_Id | TenantId, PaymentId | Unique index | No | Not nullable |
| 48 | finance.PayrollPeriods | UQ_PayrollPeriods_Tenant_Id | TenantId, PayrollPeriodId | Alternate key | Yes | Not nullable |
| 49 | devices.Devices | UQ_Devices_Tenant_Device_Branch | TenantId, DeviceId, BranchId | Alternate key | Yes | Not nullable |
| 50 | devices.Cameras | UQ_Cameras_Tenant_Branch_Id | TenantId, BranchId, CameraId | Alternate key | Yes | Not nullable |
| 51 | devices.SecurityIncidents | UQ_SecurityIncidents_Tenant_Id | TenantId, SecurityIncidentId | Alternate key | Yes | Not nullable |
| 52 | files.FileAssets | UQ_FileAssets_Tenant_Id | TenantId, FileAssetId | Unique index | Yes | Nullable |
| 53 | catalog.BookWorkAuthors | UQ_BookWorkAuthors_Work_Order | BookWorkId, AuthorOrder | Unique index | No | Not nullable |
| 54 | shop.Storefronts | UQ_Storefronts_Tenant_Name | TenantId, Name | Unique index | No | Not nullable |
| 55 | shop.ProductListings | UQ_ProductListings_Tenant_Storefront_Currency | TenantId, StorefrontId, ProductListingId, CurrencyCode | Alternate key | Yes | Not nullable |
| 56 | shop.Carts | UQ_Carts_Tenant_Storefront_Currency | TenantId, StorefrontId, CartId, CurrencyCode | Alternate key | Yes | Not nullable |
| 57 | shop.Orders | UQ_Orders_Tenant_Storefront_Currency | TenantId, StorefrontId, OrderId, CurrencyCode | Alternate key | Yes | Not nullable |
| 58 | shop.CartItems | UQ_CartItems_OneListingPerCart | TenantId, CartId, ProductListingId | Unique index | No | Not nullable |
| 59 | finance.Invoices | UQ_Invoices_Tenant_Id_Currency | TenantId, InvoiceId, CurrencyCode | Alternate key | Yes | Not nullable |
| 60 | finance.Payments | UQ_Payments_Tenant_Id_Currency | TenantId, PaymentId, CurrencyCode | Alternate key | Yes | Not nullable |
| 61 | shop.Orders | UQ_Orders_Tenant_Order_FulfillmentMethod | TenantId, OrderId, FulfillmentMethod | Alternate key | Yes | Not nullable |

The 35 unique-index rows are:

1, 2, 3, 5, 6, 7, 8, 9, 10, 13, 14, 16, 17, 18, 19, 21, 24, 26, 27, 28, 32, 33, 34, 35, 36, 37, 40, 41, 43, 46, 47, 52, 53, 54, 58.

### Migration strategy for SQL UNIQUE objects

For alternate-key objects, retain `HasAlternateKey(...)` and add the source SQL `UNIQUE` constraint if generated EF DDL would differ.

For the 35 unique-index objects:

- Keep the EF model `HasIndex(...).IsUnique()` or existing alternate representation where source and model are already aligned.
- Do not use `CreateIndex` alone where exact SQL object type is mandatory.
- Add each as a named SQL `UNIQUE` constraint through `migrationBuilder.Sql(...)`:
  `ALTER TABLE [schema].[table] ADD CONSTRAINT [name] UNIQUE ([ordered columns]);`
- Remove or prevent generated `CreateIndex` operations that would create a duplicate unique index with the same name/columns.
- For standalone unique indexes, keep `CreateIndex(unique: true)`, never convert them to table-level constraints.
- In `Down`, drop named constraints and, for standalone indexes, drop indexes. Never call `DropUniqueConstraint` if an object was physically implemented as a unique index.

Using `AddUniqueConstraint` is appropriate for alternate key constraints in normal EF 8 model diffs, but explicit SQL is more auditable for exact 61-object parity. If `AddUniqueConstraint` is used, retain it only when the snapshot describes an alternate key and no duplicate unique index is generated.

Snapshot consistency limitation:

- The 35 source SQL `UNIQUE` constraints may remain represented as EF unique-index metadata in the model/snapshot; however, the migration must not generate or leave duplicate physical unique indexes when explicit SQL creates the SQL `UNIQUE` constraint objects.
- Future migration diff review must classify source object type separately from EF metadata. Snapshot presence of a unique index is not permission to replace or omit the physical SQL `UNIQUE` constraint.

## 6. Complete standalone indexes inventory

Ten standalone unique indexes are among the 24; the other 14 are non-unique.

| # | Table | Index | Ordered columns | Unique | Filter | Include |
|---:|---|---|---|---|---|---|
| 1 | identity.Users | UX_Users_Email_NotNull | Email | Yes | Email IS NOT NULL | - |
| 2 | identity.Users | UX_Users_Phone_NotNull | PhoneNumber | Yes | PhoneNumber IS NOT NULL | - |
| 3 | catalog.BookEditions | UX_BookEditions_ISBN13 | ISBN13 | Yes | ISBN13 IS NOT NULL | - |
| 4 | messaging.Messages | IX_Messages_Conversation_Sent | ConversationId, SentAtUtc DESC, MessageId DESC | No | - | - |
| 5 | organization.Branches | IX_Branches_Tenant_Active | TenantId, IsActive | No | - | - |
| 6 | crm.CustomerProfiles | IX_Customers_Tenant_Name | TenantId, LastName, FirstName | No | IsDeleted = 0 | - |
| 7 | circulation.BookCopies | IX_BookCopies_Branch_Status | TenantId, BranchId, CirculationStatus | No | IsDeleted = 0 | - |
| 8 | circulation.Loans | IX_Loans_Tenant_Customer_Due | TenantId, CustomerProfileId, DueAtUtc | No | - | LoanStatus, ReturnedAtUtc |
| 9 | shop.Orders | IX_Orders_Tenant_Created | TenantId, CreatedAtUtc DESC | No | - | - |
| 10 | finance.Payments | IX_Payments_Tenant_Created | TenantId, CreatedAtUtc DESC | No | - | - |
| 11 | devices.SecurityIncidents | IX_Incidents_Tenant_Detected | TenantId, DetectedAtUtc DESC | No | - | - |
| 12 | audit.ActivityEvents | IX_Audit_Tenant_Occurred | TenantId, OccurredAtUtc DESC | No | - | - |
| 13 | crm.CustomerProfiles | UX_CustomerProfiles_Tenant_NationalIN | TenantId, NationalIN | Yes | NationalIN IS NOT NULL | - |
| 14 | crm.CustomerContacts | UX_CustomerContacts_OnePrimaryPerType | TenantId, CustomerProfileId, ContactType | Yes | IsPrimary = 1 | - |
| 15 | crm.CustomerAddresses | UX_CustomerAddresses_OneDefaultPerCustomer | TenantId, CustomerProfileId | Yes | IsDefault = 1 | - |
| 16 | circulation.BorrowingRules | UX_BorrowingRules_OneActiveRulePerPlan | TenantId, MembershipPlanId | Yes | IsActive = 1 AND MembershipPlanId IS NOT NULL | - |
| 17 | circulation.BorrowingRules | UX_BorrowingRules_OneActiveDefaultRulePerTenant | TenantId | Yes | IsActive = 1 AND MembershipPlanId IS NULL | - |
| 18 | inventory.Products | UX_Products_Tenant_BookEdition | TenantId, BookEditionId | Yes | BookEditionId IS NOT NULL | - |
| 19 | finance.Payments | UX_Payments_ProviderTransaction | TenantId, ProviderCode, ProviderTransactionId | Yes | ProviderCode IS NOT NULL AND ProviderTransactionId IS NOT NULL | - |
| 20 | messaging.ConversationParticipants | IX_ConversationParticipants_Tenant_User_Conversation | TenantId, UserId, ConversationId | No | - | LeftAtUtc, LastReadAtUtc |
| 21 | notifications.UserNotifications | IX_Notifications_Tenant_User_Created | TenantId, UserId, CreatedAtUtc DESC | No | - | ReadAtUtc |
| 22 | facilities.ResourceReservations | IX_ResourceReservations_Tenant_Resource_Starts | TenantId, ResourceId, StartsAtUtc | No | - | EndsAtUtc, Status, CustomerProfileId |
| 23 | devices.DeviceCommands | IX_DeviceCommands_Tenant_Device_Requested | TenantId, DeviceId, RequestedAtUtc DESC | No | - | CommandCode, Status, CompletedAtUtc |
| 24 | devices.VideoEvidenceClips | IX_VideoEvidence_Tenant_Incident_ClipStart | TenantId, SecurityIncidentId, ClipStartUtc | No | - | FileAssetId, ClipEndUtc, RetainUntilUtc, LegalHold |

The migration must use `CreateIndex`, or explicit `CREATE [UNIQUE] INDEX`, preserving names, DESC order, filters and INCLUDE columns. These objects must not become table-level UNIQUE constraints.

## 7. Nullable unique rules

### `UQ_Roles_Tenant_Code`

- Table: `security.Roles`
- Columns: `TenantId, Code`
- EF: `HasIndex(e => new { e.TenantId, e.Code }).IsUnique().HasFilter(null).HasDatabaseName(...)`
- SQL source: the authoritative DDL defines `CONSTRAINT UQ_Roles_Tenant_Code UNIQUE (TenantId, Code)`. `TenantId` is nullable and `Code` is not nullable.
- SQL Server: a `UNIQUE` constraint permits multiple rows when at least one column in the key is `NULL`, because `NULL` does not compare equal. Thus the non-null `Code` value may repeat across rows that have `TenantId = NULL`; it is not restricted to the one-row-per-key result of an ordinary unfiltered SQL Server unique index with nullable key columns.
- The exact source object is a SQL `UNIQUE` constraint, not a filtered index. The migration must create the constraint directly and must not add `WHERE TenantId IS NOT NULL` or any other filter.
- EF provider convention would otherwise tend to add a filter for nullable index columns.
- `HasFilter(null)` prevents the EF provider convention from adding an `IS NOT NULL` filter to the EF unique-index model. It is retained as the existing EF mapping; physical SQL parity is implemented by the custom SQL `UNIQUE` constraint.

### `UQ_FileAssets_Tenant_Id`

- Table: `files.FileAssets`
- Columns: `TenantId, FileAssetId`
- EF: `HasIndex(...).IsUnique().HasFilter(null)`
- SQL source: the authoritative DDL defines `CONSTRAINT UQ_FileAssets_Tenant_Id UNIQUE (TenantId, FileAssetId)`. `TenantId` is nullable and `FileAssetId` is not nullable.
- SQL Server: multiple rows are permitted when `TenantId` is `NULL`, even when some non-null key values would otherwise repeat; uniqueness is evaluated across the complete composite key with SQL Server's standard `NULL` behavior.
- Migration implementation: add the exact named SQL `UNIQUE` constraint with no `WHERE` filter.
- This rule must exist before the physical composite `FK_VideoEvidence_FileTenant` is added.

No EF configuration change is approved for these rules.

## 8. Composite tenant foreign key

Approved physical relationship:

- Child table: `devices.VideoEvidenceClips`
- Child columns: `TenantId, FileAssetId`
- Principal table: `files.FileAssets`
- Principal columns: `TenantId, FileAssetId`
- Constraint: `FK_VideoEvidence_FileTenant`
- Delete behavior: `NoAction`

EF relationship:

- Child property: `FileAssetId`
- Principal property: `FileAssetId`
- Constraint name: `FK_VideoEvidence_FileTenant`
- Delete behavior: `NoAction`

Reason:

- `files.FileAssets.TenantId` is nullable.
- EF alternate keys cannot contain nullable properties.
- EF therefore uses `FileAssetId` as a globally unique relationship principal.

The migration must:

1. Confirm `UQ_FileAssets_Tenant_Id` exists before creating the composite FK.
2. Remove or suppress any generated one-column FK named `FK_VideoEvidence_FileTenant`.
3. Add only the physical two-column FK:
   `FOREIGN KEY (TenantId, FileAssetId) REFERENCES files.FileAssets(TenantId, FileAssetId)`.
4. Use name `FK_VideoEvidence_FileTenant`.
5. Use `ON DELETE NO ACTION`.
6. Preserve no duplicate one-column FK with the same name.

EF snapshot should remain aligned with the one-column EF navigation. The snapshot is EF navigation metadata, not physical SQL object proof. Custom migration SQL creates the stronger physical tenant relationship.

`Down` must drop `FK_VideoEvidence_FileTenant` before touching `FileAssets` or `VideoEvidenceClips`.

## 9. Complete CHECK constraints design

EF Core configuration represents 109 exact CHECK constraints. All should be implemented normally when generated correctly. Migration review must preserve exact name and expression. SQL source expressions, including escaped quotes and `ISJSON`, must not be simplified.

| # | Table | Constraint | Expression / handling |
|---:|---|---|---|
| 1 | platform.Tenants | CK_Tenants_Status | Status IN (1, 2, 3, 4) |
| 2 | platform.TenantSubscriptions | CK_TenantSubs_Dates | EndsAtUtc IS NULL OR EndsAtUtc > StartsAtUtc |
| 3 | organization.Branches | CK_Branches_Lat | Latitude IS NULL OR Latitude BETWEEN -90 AND 90 |
| 4 | organization.Branches | CK_Branches_Lon | Longitude IS NULL OR Longitude BETWEEN -180 AND 180 |
| 5 | organization.BranchServices | CK_BranchServices_Json | ConfigurationJson IS NULL OR ISJSON(ConfigurationJson)=1 |
| 6 | security.UserRoleAssignments | CK_UserRoleAssignments_Expiry | ExpiresAtUtc IS NULL OR ExpiresAtUtc > AssignedAtUtc |
| 7 | staff.EmployeeBranchAssignments | CK_EmployeeBranch_Dates | EndsOn IS NULL OR EndsOn >= StartsOn |
| 8 | catalog.BookEditions | CK_BookEditions_PageCount | PageCount IS NULL OR PageCount > 0 |
| 9 | membership.MembershipPlans | CK_MembershipPlans_Duration | DurationDays > 0 |
| 10 | membership.MembershipPlans | CK_MembershipPlans_Price | Price >= 0 |
| 11 | membership.CustomerMemberships | CK_CustomerMemberships_Dates | EndsAtUtc > StartsAtUtc |
| 12 | circulation.BorrowingRules | CK_BorrowingRules_Values | MaxActiveLoans >= 0 AND LoanDurationDays > 0 AND MaxRenewals >= 0 AND FinePerDay >= 0 |
| 13 | circulation.Loans | CK_Loans_Dates | DueAtUtc > CheckedOutAtUtc AND (ReturnedAtUtc IS NULL OR ReturnedAtUtc >= CheckedOutAtUtc) |
| 14 | inventory.StockBalances | CK_StockBalances_Qty | QuantityOnHand >= 0 AND QuantityReserved >= 0 AND QuantityReserved <= QuantityOnHand |
| 15 | inventory.StockMovements | CK_StockMovements_Qty | Quantity > 0 |
| 16 | shop.ProductListings | CK_ProductListings_Price | Price >= 0 |
| 17 | shop.CartItems | CK_CartItems_Values | Quantity > 0 AND UnitPrice >= 0 |
| 18 | shop.Orders | CK_Orders_Totals | Subtotal >= 0 AND DiscountTotal >= 0 AND ShippingTotal >= 0 AND GrandTotal >= 0 |
| 19 | shop.OrderItems | CK_OrderItems_Values | Quantity > 0 AND UnitPrice >= 0 AND LineTotal >= 0 |
| 20 | finance.Invoices | CK_Invoices_Amounts | Subtotal >= 0 AND TaxTotal >= 0 AND TotalAmount >= 0 |
| 21 | finance.Payments | CK_Payments_Amount | Amount > 0 |
| 22 | finance.Refunds | CK_Refunds_Amount | Amount > 0 |
| 23 | finance.Expenses | CK_Expenses_Amount | Amount >= 0 |
| 24 | finance.PayrollPeriods | CK_PayrollPeriods_Dates | PeriodEnd >= PeriodStart |
| 25 | finance.EmployeeSalaryRecords | CK_EmployeeSalary_Values | BaseSalary >= 0 AND (EffectiveTo IS NULL OR EffectiveTo >= EffectiveFrom) |
| 26 | finance.Payslips | CK_Payslips_Amounts | GrossPay >= 0 AND Deductions >= 0 AND NetPay >= 0 |
| 27 | notifications.UserNotifications | CK_UserNotifications_Json | PayloadJson IS NULL OR ISJSON(PayloadJson)=1 |
| 28 | files.FileAssets | CK_FileAssets_Size | SizeBytes >= 0 |
| 29 | devices.DeviceCommands | CK_DeviceCommands_Params | ParametersJson IS NULL OR ISJSON(ParametersJson)=1 |
| 30 | devices.DeviceCommands | CK_DeviceCommands_Result | ResultJson IS NULL OR ISJSON(ResultJson)=1 |
| 31 | devices.SecurityIncidents | CK_SecurityIncidents_Confidence | Confidence IS NULL OR Confidence BETWEEN 0 AND 100 |
| 32 | devices.VideoEvidenceClips | CK_VideoEvidence_Duration | ClipEndUtc > ClipStartUtc |
| 33 | facilities.Resources | CK_Resources_Capacity | Capacity IS NULL OR Capacity > 0 |
| 34 | facilities.ResourceReservations | CK_ResourceReservations_Dates | EndsAtUtc > StartsAtUtc |
| 35 | audit.ActivityEvents | CK_ActivityEvents_Json | DetailsJson IS NULL OR ISJSON(DetailsJson)=1 |
| 36 | organization.Branches | CK_Branches_Location_Pair | (Latitude IS NULL AND Longitude IS NULL) OR (Latitude IS NOT NULL AND Longitude IS NOT NULL) |
| 37 | crm.CustomerProfiles | CK_CustomerProfiles_Gender | Gender IN (0, 1, 2, 3) |
| 38 | catalog.BookWorkAuthors | CK_BookWorkAuthors_AuthorOrder | AuthorOrder > 0 |
| 39 | catalog.BookEditions | CK_BookEditions_ISBN13_Format | ISBN13 IS NULL OR (LEN(RTRIM(ISBN13)) = 13 AND RTRIM(ISBN13) NOT LIKE '%[^0-9]%') |
| 40 | catalog.Categories | CK_Categories_NoDirectSelfParent | ParentCategoryId IS NULL OR ParentCategoryId <> CategoryId |
| 41 | circulation.BookCopies | CK_BookCopies_AcquisitionCost_NonNegative | AcquisitionCost IS NULL OR AcquisitionCost >= 0 |
| 42 | circulation.BookReservations | CK_BookReservations_QueuePosition_Positive | QueuePosition IS NULL OR QueuePosition > 0 |
| 43 | circulation.BookReservations | CK_BookReservations_ExpiryAfterRequest | ExpiresAtUtc IS NULL OR ExpiresAtUtc > RequestedAtUtc |
| 44 | inventory.Products | CK_Products_UnitOfMeasure_NotBlank | LEN(LTRIM(RTRIM(UnitOfMeasure))) > 0 |
| 45 | inventory.StockMovements | CK_StockMovements_ReferencePair | (ReferenceType IS NULL AND ReferenceId IS NULL) OR (ReferenceType IS NOT NULL AND LEN(LTRIM(RTRIM(ReferenceType))) > 0 AND ReferenceId IS NOT NULL AND LEN(LTRIM(RTRIM(ReferenceId))) > 0) |
| 46 | shop.Carts | CK_Carts_ExpiryAfterCreation | ExpiresAtUtc IS NULL OR ExpiresAtUtc > CreatedAtUtc |
| 47 | shop.OrderFulfillments | CK_OrderFulfillments_CompletedAfterDispatch | CompletedAtUtc IS NULL OR DispatchedAtUtc IS NULL OR CompletedAtUtc >= DispatchedAtUtc |
| 48 | shop.OrderItems | CK_OrderItems_LineTotal | LineTotal = CONVERT(decimal(19,4), Quantity * UnitPrice) |
| 49 | finance.Invoices | CK_Invoices_DueAfterIssue | DueAtUtc IS NULL OR DueAtUtc >= IssuedAtUtc |
| 50 | finance.Invoices | CK_Invoices_SourcePair | (SourceModule IS NULL AND SourceReference IS NULL) OR (SourceModule IS NOT NULL AND SourceReference IS NOT NULL) |
| 51 | finance.Invoices | CK_Invoices_Total_Reconciles | TotalAmount = Subtotal + TaxTotal |
| 52 | finance.PaymentAttempts | CK_PaymentAttempts_Number_Positive | AttemptNumber > 0 |
| 53 | finance.PaymentAttempts | CK_PaymentAttempts_ResponseAfterRequest | RespondedAtUtc IS NULL OR RespondedAtUtc >= RequestedAtUtc |
| 54 | finance.Refunds | CK_Refunds_ProcessedAfterRequest | ProcessedAtUtc IS NULL OR ProcessedAtUtc >= RequestedAtUtc |
| 55 | finance.Payslips | CK_Payslips_NetPay_Reconciles | Deductions <= GrossPay AND NetPay = GrossPay - Deductions |
| 56 | messaging.ConversationParticipants | CK_ConversationParticipants_LeftAfterJoin | LeftAtUtc IS NULL OR LeftAtUtc >= JoinedAtUtc |
| 57 | messaging.ConversationParticipants | CK_ConversationParticipants_LastReadAfterJoin | LastReadAtUtc IS NULL OR LastReadAtUtc >= JoinedAtUtc |
| 58 | messaging.Messages | CK_Messages_LifecycleChronology | (EditedAtUtc IS NULL OR EditedAtUtc >= SentAtUtc) AND (DeletedAtUtc IS NULL OR DeletedAtUtc >= SentAtUtc) AND (EditedAtUtc IS NULL OR DeletedAtUtc IS NULL OR EditedAtUtc <= DeletedAtUtc) |
| 59 | notifications.UserNotifications | CK_UserNotifications_ReadAfterCreated | ReadAtUtc IS NULL OR ReadAtUtc >= CreatedAtUtc |
| 60 | notifications.UserNotifications | CK_UserNotifications_RequiredText | LEN(LTRIM(RTRIM(NotificationType))) > 0 AND LEN(LTRIM(RTRIM(Title))) > 0 |
| 61 | facilities.Resources | CK_Resources_RequiredText | LEN(LTRIM(RTRIM(ResourceType))) > 0 AND LEN(LTRIM(RTRIM(ResourceCode))) > 0 AND LEN(LTRIM(RTRIM(Name))) > 0 |
| 62 | devices.Devices | CK_Devices_RequiredText | LEN(LTRIM(RTRIM(DeviceCode))) > 0 AND LEN(LTRIM(RTRIM(Name))) > 0 AND LEN(LTRIM(RTRIM(DeviceType))) > 0 |
| 63 | devices.Devices | CK_Devices_LastSeenAfterInstalled | InstalledAtUtc IS NULL OR LastSeenAtUtc IS NULL OR LastSeenAtUtc >= InstalledAtUtc |
| 64 | devices.DeviceCommands | CK_DeviceCommands_CompletedAfterRequested | CompletedAtUtc IS NULL OR CompletedAtUtc >= RequestedAtUtc |
| 65 | devices.SecurityIncidents | CK_SecurityIncidents_ReviewAfterDetected | ReviewedAtUtc IS NULL OR ReviewedAtUtc >= DetectedAtUtc |
| 66 | devices.SecurityIncidents | CK_SecurityIncidents_ReviewPair | (ReviewedByUserId IS NULL AND ReviewedAtUtc IS NULL) OR (ReviewedByUserId IS NOT NULL AND ReviewedAtUtc IS NOT NULL) |
| 67 | devices.VideoEvidenceClips | CK_VideoEvidence_RetainAfterClip | RetainUntilUtc IS NULL OR RetainUntilUtc >= ClipEndUtc |
| 68 | files.FileAssets | CK_FileAssets_RequiredMetadata | LEN(LTRIM(RTRIM(StorageProvider))) > 0 AND LEN(LTRIM(RTRIM(StorageKey))) > 0 AND LEN(LTRIM(RTRIM(OriginalFileName))) > 0 AND LEN(LTRIM(RTRIM(ContentType))) > 0 |
| 69 | files.FileAssets | CK_FileAssets_Sha256_Format | Sha256Hash IS NULL OR (LEN(RTRIM(Sha256Hash)) = 64 AND Sha256Hash NOT LIKE '%[^0-9A-Fa-f]%') |
| 70 | audit.ActivityEvents | CK_ActivityEvents_EventType_NotBlank | LEN(LTRIM(RTRIM(REPLACE(REPLACE(REPLACE(EventType, CHAR(9), N' '), CHAR(10), N' '), CHAR(13), N' ')))) > 0 |
| 71 | audit.ActivityEvents | CK_ActivityEvents_EntityLocator_Consistent | (EntitySchema IS NULL AND EntityName IS NULL AND EntityKey IS NULL) OR (EntitySchema IS NOT NULL AND LEN(LTRIM(RTRIM(REPLACE(REPLACE(REPLACE(EntitySchema, CHAR(9), N' '), CHAR(10), N' '), CHAR(13), N' ')))) > 0 AND EntityName IS NOT NULL AND LEN(LTRIM(RTRIM(REPLACE(REPLACE(REPLACE(EntityName, CHAR(9), N' '), CHAR(10), N' '), CHAR(13), N' ')))) > 0 AND (EntityKey IS NULL OR LEN(LTRIM(RTRIM(REPLACE(REPLACE(REPLACE(EntityKey, CHAR(9), N' '), CHAR(10), N' '), CHAR(13), N' ')))) > 0)) |
| 72 | platform.TenantSubscriptions | CK_Code_TenantSubscriptions_Status | Status IN (1, 2, 3, 4, 5, 6, 7) |
| 73 | staff.EmployeeProfiles | CK_Code_EmployeeProfiles_EmploymentStatus | EmploymentStatus IN (1, 2, 3, 4) |
| 74 | crm.CustomerProfiles | CK_Code_CustomerProfiles_Status | Status IN (1, 2, 3, 4) |
| 75 | crm.CustomerContacts | CK_Code_CustomerContacts_ContactType | ContactType IN (1, 2, 3, 4) |
| 76 | crm.CustomerInteractions | CK_Code_CustomerInteractions_InteractionType | InteractionType IN (1, 2, 3, 4, 5) |
| 77 | crm.ServiceRequests | CK_Code_ServiceRequests_Priority | Priority IN (1, 2, 3, 4) |
| 78 | crm.ServiceRequests | CK_Code_ServiceRequests_Status | Status IN (1, 2, 3, 4, 5, 6) |
| 79 | circulation.BookCopies | CK_Code_BookCopies_ConditionStatus | ConditionStatus IN (1, 2, 3, 4, 5) |
| 80 | circulation.BookCopies | CK_Code_BookCopies_CirculationStatus | CirculationStatus IN (1, 2, 3, 4, 5, 6) |
| 81 | membership.CustomerMemberships | CK_Code_CustomerMemberships_Status | Status IN (1, 2, 4, 5) |
| 82 | circulation.Loans | CK_Code_Loans_LoanStatus | LoanStatus IN (1, 2, 3, 4) |
| 83 | circulation.BookReservations | CK_Code_BookReservations_Status | Status IN (1, 2, 3, 4, 5) |
| 84 | inventory.Products | CK_Code_Products_ProductType | ProductType IN (1, 2) |
| 85 | inventory.StockMovements | CK_Code_StockMovements_MovementType | MovementType IN (1, 2, 3, 4, 5, 6, 7, 8, 9, 10) |
| 86 | shop.Carts | CK_Code_Carts_Status | Status IN (1, 2, 3, 4) |
| 87 | shop.Orders | CK_Code_Orders_FulfillmentMethod | FulfillmentMethod IN (1, 2) |
| 88 | shop.Orders | CK_Code_Orders_OrderStatus | OrderStatus IN (1, 2, 3, 4, 5, 6, 7) |
| 89 | shop.OrderFulfillments | CK_Code_OrderFulfillments_FulfillmentType | FulfillmentType IN (1, 2) |
| 90 | shop.OrderFulfillments | CK_Code_OrderFulfillments_Status | Status IN (1, 2, 3, 4, 5, 6, 7) |
| 91 | finance.Invoices | CK_Code_Invoices_InvoiceType | InvoiceType IN (1, 2, 3, 4) |
| 92 | finance.Invoices | CK_Code_Invoices_Status | Status IN (1, 2, 3, 4, 6) |
| 93 | finance.Payments | CK_Code_Payments_PaymentMethod | PaymentMethod IN (1, 2, 3, 4, 5) |
| 94 | finance.Payments | CK_Code_Payments_PaymentStatus | PaymentStatus IN (1, 2, 3, 4, 5) |
| 95 | finance.PaymentAttempts | CK_Code_PaymentAttempts_Status | Status IN (1, 2, 3, 4, 5) |
| 96 | finance.Refunds | CK_Code_Refunds_Status | Status IN (1, 2, 3, 4, 5) |
| 97 | finance.PayrollPeriods | CK_Code_PayrollPeriods_Status | Status IN (1, 2, 3, 4, 5) |
| 98 | finance.Payslips | CK_Code_Payslips_Status | Status IN (1, 2, 3, 4) |
| 99 | messaging.Conversations | CK_Code_Conversations_ConversationType | ConversationType IN (1, 2, 3) |
| 100 | messaging.Messages | CK_Code_Messages_MessageType | MessageType IN (1, 4) |
| 101 | files.FileAssets | CK_Code_FileAssets_Classification | Classification IN (1, 2, 3, 4) |
| 102 | devices.Devices | CK_Code_Devices_Status | Status IN (1, 2, 3, 4, 5) |
| 103 | devices.DeviceCommands | CK_Code_DeviceCommands_Status | Status IN (1, 2, 3, 4, 5, 6) |
| 104 | devices.SecurityIncidents | CK_Code_SecurityIncidents_DetectionSource | DetectionSource IN (1, 2) |
| 105 | devices.SecurityIncidents | CK_Code_SecurityIncidents_Status | Status IN (1, 2, 3, 4, 5) |
| 106 | facilities.ResourceReservations | CK_Code_ResourceReservations_Status | Status IN (1, 2, 3, 4, 5, 6) |
| 107 | inventory.Products | CK_Products_ProductType_BookEdition | (ProductType = 1 AND BookEditionId IS NULL) OR (ProductType = 2 AND BookEditionId IS NOT NULL) |
| 108 | finance.Payslips | CK_Payslips_PaidAt_RequiredForPaid | Status <> 3 OR PaidAtUtc IS NOT NULL |
| 109 | shop.OrderFulfillments | CK_OrderFulfillments_Status_CompatibleWithType | (FulfillmentType = 1 AND Status IN (1,2,3,5,6,7)) OR (FulfillmentType = 2 AND Status IN (1,2,4,5,6,7)) |

`HasCheckConstraint` is suitable for all 109 if exact source expressions are retained. Migration SQL is preferred only where provider-generated expression quoting differs or a catalog parity test finds an exact DDL mismatch. In `Down`, EF drops constraints before dependent table/column removal.

## 10. Remaining foreign key and mapping exceptions

Verified inventory:

- 117 EF relationships.
- 116 exact SQL dependent/principal component mappings.
- One documented physical/EF navigation exception: `FK_VideoEvidence_FileTenant`.

No source evidence shows another relationship with a mismatched physical component set. The final migration must preserve all 117 names and `NoAction` delete behavior.

| # | Constraint | Child | Dependent columns | Principal | Principal columns | Required |
|---:|---|---|---|---|---|---|
| 1 | FK_TenantSubs_Tenant | platform.TenantSubscriptions | TenantId | platform.Tenants | TenantId | Required |
| 2 | FK_TenantSubs_Plan | platform.TenantSubscriptions | PlatformPlanId | platform.PlatformPlans | PlatformPlanId | Required |
| 3 | FK_Branches_Tenant | organization.Branches | TenantId | platform.Tenants | TenantId | Required |
| 4 | FK_TenantSettings_Tenant | organization.TenantSettings | TenantId | platform.Tenants | TenantId | Required |
| 5 | FK_BranchServices_Branch | organization.BranchServices | TenantId,BranchId | organization.Branches | TenantId,BranchId | Required |
| 6 | FK_RolePermissions_Role | security.RolePermissions | RoleId | security.Roles | RoleId | Required |
| 7 | FK_RolePermissions_Permission | security.RolePermissions | PermissionId | security.Permissions | PermissionId | Required |
| 8 | FK_UserTenantAccess_User | security.UserTenantAccess | UserId | identity.Users | UserId | Required |
| 9 | FK_UserTenantAccess_Tenant | security.UserTenantAccess | TenantId | platform.Tenants | TenantId | Required |
| 10 | FK_UserRoleAssignments_Tenant | security.UserRoleAssignments | TenantId | platform.Tenants | TenantId | Required |
| 11 | FK_UserRoleAssignments_Branch | security.UserRoleAssignments | TenantId,BranchId | organization.Branches | TenantId,BranchId | Optional |
| 12 | FK_UserRoleAssignments_Role | security.UserRoleAssignments | RoleId | security.Roles | RoleId | Required |
| 13 | FK_EmployeeProfiles_Tenant | staff.EmployeeProfiles | TenantId | platform.Tenants | TenantId | Required |
| 14 | FK_EmployeeBranch_Employee | staff.EmployeeBranchAssignments | TenantId,EmployeeProfileId | staff.EmployeeProfiles | TenantId,EmployeeProfileId | Required |
| 15 | FK_EmployeeBranch_Branch | staff.EmployeeBranchAssignments | TenantId,BranchId | organization.Branches | TenantId,BranchId | Required |
| 16 | FK_CustomerProfiles_Tenant | crm.CustomerProfiles | TenantId | platform.Tenants | TenantId | Required |
| 17 | FK_CustomerContacts_Customer | crm.CustomerContacts | TenantId,CustomerProfileId | crm.CustomerProfiles | TenantId,CustomerProfileId | Required |
| 18 | FK_CustomerAddresses_Customer | crm.CustomerAddresses | TenantId,CustomerProfileId | crm.CustomerProfiles | TenantId,CustomerProfileId | Required |
| 19 | FK_CustomerTags_Tenant | crm.CustomerTags | TenantId | platform.Tenants | TenantId | Required |
| 20 | FK_CustomerInteractions_Customer | crm.CustomerInteractions | TenantId,CustomerProfileId | crm.CustomerProfiles | TenantId,CustomerProfileId | Required |
| 21 | FK_CustomerInteractions_Branch | crm.CustomerInteractions | TenantId,BranchId | organization.Branches | TenantId,BranchId | Optional |
| 22 | FK_ServiceRequests_Customer | crm.ServiceRequests | TenantId,CustomerProfileId | crm.CustomerProfiles | TenantId,CustomerProfileId | Required |
| 23 | FK_ServiceRequests_Branch | crm.ServiceRequests | TenantId,BranchId | organization.Branches | TenantId,BranchId | Optional |
| 24 | FK_BookWorkAuthors_Work | catalog.BookWorkAuthors | BookWorkId | catalog.BookWorks | BookWorkId | Required |
| 25 | FK_BookWorkAuthors_Author | catalog.BookWorkAuthors | AuthorId | catalog.Authors | AuthorId | Required |
| 26 | FK_BookEditions_Work | catalog.BookEditions | BookWorkId | catalog.BookWorks | BookWorkId | Required |
| 27 | FK_BookEditions_Publisher | catalog.BookEditions | PublisherId | catalog.Publishers | PublisherId | Optional |
| 28 | FK_Categories_Parent | catalog.Categories | ParentCategoryId | catalog.Categories | CategoryId | Optional |
| 29 | FK_BookEditionCategories_Edition | catalog.BookEditionCategories | BookEditionId | catalog.BookEditions | BookEditionId | Required |
| 30 | FK_BookEditionCategories_Category | catalog.BookEditionCategories | CategoryId | catalog.Categories | CategoryId | Required |
| 31 | FK_BookCopies_Branch | circulation.BookCopies | TenantId,BranchId | organization.Branches | TenantId,BranchId | Required |
| 32 | FK_BookCopies_Edition | circulation.BookCopies | BookEditionId | catalog.BookEditions | BookEditionId | Required |
| 33 | FK_MembershipPlans_Tenant | membership.MembershipPlans | TenantId | platform.Tenants | TenantId | Required |
| 34 | FK_CustomerMemberships_Customer | membership.CustomerMemberships | TenantId,CustomerProfileId | crm.CustomerProfiles | TenantId,CustomerProfileId | Required |
| 35 | FK_CustomerMemberships_Plan | membership.CustomerMemberships | TenantId,MembershipPlanId | membership.MembershipPlans | TenantId,MembershipPlanId | Required |
| 36 | FK_BorrowingRules_Tenant | circulation.BorrowingRules | TenantId | platform.Tenants | TenantId | Required |
| 37 | FK_BorrowingRules_Plan | circulation.BorrowingRules | TenantId,MembershipPlanId | membership.MembershipPlans | TenantId,MembershipPlanId | Optional |
| 38 | FK_Loans_Copy | circulation.Loans | TenantId,BookCopyId | circulation.BookCopies | TenantId,BookCopyId | Required |
| 39 | FK_Loans_Customer | circulation.Loans | TenantId,CustomerProfileId | crm.CustomerProfiles | TenantId,CustomerProfileId | Required |
| 40 | FK_Loans_Branch | circulation.Loans | TenantId,BranchId | organization.Branches | TenantId,BranchId | Required |
| 41 | FK_Loans_ReturnBranch | circulation.Loans | TenantId,ReturnedToBranchId | organization.Branches | TenantId,BranchId | Optional |
| 42 | FK_BookReservations_Customer | circulation.BookReservations | TenantId,CustomerProfileId | crm.CustomerProfiles | TenantId,CustomerProfileId | Required |
| 43 | FK_BookReservations_Edition | circulation.BookReservations | BookEditionId | catalog.BookEditions | BookEditionId | Required |
| 44 | FK_BookReservations_Branch | circulation.BookReservations | TenantId,PickupBranchId | organization.Branches | TenantId,BranchId | Required |
| 45 | FK_Products_Tenant | inventory.Products | TenantId | platform.Tenants | TenantId | Required |
| 46 | FK_Warehouses_Branch | inventory.Warehouses | TenantId,BranchId | organization.Branches | TenantId,BranchId | Required |
| 47 | FK_StockBalances_Warehouse | inventory.StockBalances | TenantId,WarehouseId | inventory.Warehouses | TenantId,WarehouseId | Required |
| 48 | FK_StockBalances_Product | inventory.StockBalances | TenantId,ProductId | inventory.Products | TenantId,ProductId | Required |
| 49 | FK_StockMovements_Warehouse | inventory.StockMovements | TenantId,WarehouseId | inventory.Warehouses | TenantId,WarehouseId | Required |
| 50 | FK_StockMovements_Product | inventory.StockMovements | TenantId,ProductId | inventory.Products | TenantId,ProductId | Required |
| 51 | FK_Suppliers_Tenant | inventory.Suppliers | TenantId | platform.Tenants | TenantId | Required |
| 52 | FK_Storefronts_Tenant | shop.Storefronts | TenantId | platform.Tenants | TenantId | Required |
| 53 | FK_ProductListings_Storefront | shop.ProductListings | TenantId,StorefrontId | shop.Storefronts | TenantId,StorefrontId | Required |
| 54 | FK_Carts_Customer | shop.Carts | TenantId,CustomerProfileId | crm.CustomerProfiles | TenantId,CustomerProfileId | Required |
| 55 | FK_Orders_Customer | shop.Orders | TenantId,CustomerProfileId | crm.CustomerProfiles | TenantId,CustomerProfileId | Required |
| 56 | FK_Orders_Branch | shop.Orders | TenantId,BranchId | organization.Branches | TenantId,BranchId | Optional |
| 57 | FK_Invoices_Tenant | finance.Invoices | TenantId | platform.Tenants | TenantId | Required |
| 58 | FK_Invoices_Customer | finance.Invoices | TenantId,CustomerProfileId | crm.CustomerProfiles | TenantId,CustomerProfileId | Optional |
| 59 | FK_Payments_Tenant | finance.Payments | TenantId | platform.Tenants | TenantId | Required |
| 60 | FK_PaymentAttempts_Payment | finance.PaymentAttempts | PaymentId | finance.Payments | PaymentId | Required |
| 61 | FK_Refunds_Tenant | finance.Refunds | TenantId | platform.Tenants | TenantId | Required |
| 62 | FK_Expenses_Tenant | finance.Expenses | TenantId | platform.Tenants | TenantId | Required |
| 63 | FK_Expenses_Branch | finance.Expenses | TenantId,BranchId | organization.Branches | TenantId,BranchId | Optional |
| 64 | FK_PayrollPeriods_Tenant | finance.PayrollPeriods | TenantId | platform.Tenants | TenantId | Required |
| 65 | FK_EmployeeSalary_Employee | finance.EmployeeSalaryRecords | TenantId,EmployeeProfileId | staff.EmployeeProfiles | TenantId,EmployeeProfileId | Required |
| 66 | FK_Payslips_Employee | finance.Payslips | TenantId,EmployeeProfileId | staff.EmployeeProfiles | TenantId,EmployeeProfileId | Required |
| 67 | FK_Conversations_Tenant | messaging.Conversations | TenantId | platform.Tenants | TenantId | Required |
| 68 | FK_Conversations_Branch | messaging.Conversations | TenantId,BranchId | organization.Branches | TenantId,BranchId | Optional |
| 69 | FK_UserNotifications_Tenant | notifications.UserNotifications | TenantId | platform.Tenants | TenantId | Required |
| 70 | FK_FileAssets_Tenant | files.FileAssets | TenantId | platform.Tenants | TenantId | Optional |
| 71 | FK_FileAssets_Uploader | files.FileAssets | UploadedByUserId | identity.Users | UserId | Optional |
| 72 | FK_Devices_Branch | devices.Devices | TenantId,BranchId | organization.Branches | TenantId,BranchId | Required |
| 73 | FK_DeviceCommands_Device | devices.DeviceCommands | TenantId,DeviceId | devices.Devices | TenantId,DeviceId | Required |
| 74 | FK_SecurityIncidents_Branch | devices.SecurityIncidents | TenantId,BranchId | organization.Branches | TenantId,BranchId | Required |
| 75 | FK_Resources_Branch | facilities.Resources | TenantId,BranchId | organization.Branches | TenantId,BranchId | Required |
| 76 | FK_ResourceReservations_Resource | facilities.ResourceReservations | TenantId,ResourceId | facilities.Resources | TenantId,ResourceId | Required |
| 77 | FK_ResourceReservations_Customer | facilities.ResourceReservations | TenantId,CustomerProfileId | crm.CustomerProfiles | TenantId,CustomerProfileId | Required |
| 78 | FK_ActivityEvents_Tenant | audit.ActivityEvents | TenantId | platform.Tenants | TenantId | Optional |
| 79 | FK_ActivityEvents_User | audit.ActivityEvents | UserId | identity.Users | UserId | Optional |
| 80 | FK_Roles_Tenant | security.Roles | TenantId | platform.Tenants | TenantId | Optional |
| 81 | FK_UserRoleAssignments_TenantAccess | security.UserRoleAssignments | UserId,TenantId | security.UserTenantAccess | UserId,TenantId | Required |
| 82 | FK_EmployeeProfiles_TenantAccess | staff.EmployeeProfiles | UserId,TenantId | security.UserTenantAccess | UserId,TenantId | Required |
| 83 | FK_CustomerProfiles_TenantAccess | crm.CustomerProfiles | UserId,TenantId | security.UserTenantAccess | UserId,TenantId | Optional |
| 84 | FK_Conversations_CreatorTenantAccess | messaging.Conversations | CreatedByUserId,TenantId | security.UserTenantAccess | UserId,TenantId | Required |
| 85 | FK_ConversationParticipants_ConversationTenant | messaging.ConversationParticipants | TenantId,ConversationId | messaging.Conversations | TenantId,ConversationId | Required |
| 86 | FK_ConversationParticipants_TenantAccess | messaging.ConversationParticipants | UserId,TenantId | security.UserTenantAccess | UserId,TenantId | Required |
| 87 | FK_Messages_ConversationParticipant | messaging.Messages | ConversationId,SenderUserId | messaging.ConversationParticipants | ConversationId,UserId | Required |
| 88 | FK_UserNotifications_TenantAccess | notifications.UserNotifications | UserId,TenantId | security.UserTenantAccess | UserId,TenantId | Required |
| 89 | FK_StockMovements_TenantAccess | inventory.StockMovements | CreatedByUserId,TenantId | security.UserTenantAccess | UserId,TenantId | Optional |
| 90 | FK_DeviceCommands_TenantAccess | devices.DeviceCommands | RequestedByUserId,TenantId | security.UserTenantAccess | UserId,TenantId | Required |
| 91 | FK_SecurityIncidents_ReviewerTenantAccess | devices.SecurityIncidents | ReviewedByUserId,TenantId | security.UserTenantAccess | UserId,TenantId | Optional |
| 92 | FK_FileAssets_UploaderTenantAccess | files.FileAssets | UploadedByUserId,TenantId | security.UserTenantAccess | UserId,TenantId | Optional |
| 93 | FK_ActivityEvents_UserTenantAccess | audit.ActivityEvents | UserId,TenantId | security.UserTenantAccess | UserId,TenantId | Optional |
| 94 | FK_CustomerTagAssignments_CustomerTenant | crm.CustomerTagAssignments | TenantId,CustomerProfileId | crm.CustomerProfiles | TenantId,CustomerProfileId | Required |
| 95 | FK_CustomerTagAssignments_TagTenant | crm.CustomerTagAssignments | TenantId,CustomerTagId | crm.CustomerTags | TenantId,CustomerTagId | Required |
| 96 | FK_CustomerInteractions_Employee | crm.CustomerInteractions | TenantId,EmployeeProfileId | staff.EmployeeProfiles | TenantId,EmployeeProfileId | Optional |
| 97 | FK_ServiceRequests_AssignedEmployee | crm.ServiceRequests | TenantId,AssignedEmployeeProfileId | staff.EmployeeProfiles | TenantId,EmployeeProfileId | Optional |
| 98 | FK_BookEditions_CoverFile | catalog.BookEditions | CoverFileId | files.FileAssets | FileAssetId | Optional |
| 99 | FK_Loans_CheckedOutByEmployee | circulation.Loans | TenantId,CheckedOutByEmployeeId | staff.EmployeeProfiles | TenantId,EmployeeProfileId | Optional |
| 100 | FK_OrderItems_ListingTenant | shop.OrderItems | TenantId,ProductListingId | shop.ProductListings | TenantId,ProductListingId | Required |
| 101 | FK_OrderFulfillments_OrderTenant | shop.OrderFulfillments | TenantId,OrderId | shop.Orders | TenantId,OrderId | Required |
| 102 | FK_OrderFulfillments_BranchTenant | shop.OrderFulfillments | TenantId,BranchId | organization.Branches | TenantId,BranchId | Optional |
| 103 | FK_Payslips_PeriodTenant | finance.Payslips | TenantId,PayrollPeriodId | finance.PayrollPeriods | TenantId,PayrollPeriodId | Required |
| 104 | FK_Cameras_DeviceBranch | devices.Cameras | TenantId,DeviceId,BranchId | devices.Devices | TenantId,DeviceId,BranchId | Required |
| 105 | FK_SecurityIncidents_CameraBranchTenant | devices.SecurityIncidents | TenantId,BranchId,CameraId | devices.Cameras | TenantId,BranchId,CameraId | Optional |
| 106 | FK_VideoEvidence_IncidentTenant | devices.VideoEvidenceClips | TenantId,SecurityIncidentId | devices.SecurityIncidents | TenantId,SecurityIncidentId | Required |
| 107 | FK_VideoEvidence_FileTenant | devices.VideoEvidenceClips | TenantId,FileAssetId | files.FileAssets | TenantId,FileAssetId | Required |
| 108 | FK_ProductListings_Product | shop.ProductListings | TenantId,ProductId | inventory.Products | TenantId,ProductId | Optional |
| 109 | FK_Products_BookEdition | inventory.Products | BookEditionId | catalog.BookEditions | BookEditionId | Optional |
| 110 | FK_Carts_StorefrontTenant | shop.Carts | TenantId,StorefrontId | shop.Storefronts | TenantId,StorefrontId | Required |
| 111 | FK_CartItems_CartStorefrontCurrency | shop.CartItems | TenantId,StorefrontId,CartId,CurrencyCode | shop.Carts | TenantId,StorefrontId,CartId,CurrencyCode | Required |
| 112 | FK_CartItems_ListingStorefrontCurrency | shop.CartItems | TenantId,StorefrontId,ProductListingId,CurrencyCode | shop.ProductListings | TenantId,StorefrontId,ProductListingId,CurrencyCode | Required |
| 113 | FK_Orders_StorefrontTenant | shop.Orders | TenantId,StorefrontId | shop.Storefronts | TenantId,StorefrontId | Required |
| 114 | FK_OrderItems_OrderStorefrontCurrency | shop.OrderItems | TenantId,StorefrontId,OrderId,CurrencyCode | shop.Orders | TenantId,StorefrontId,OrderId,CurrencyCode | Required |
| 115 | FK_Payments_InvoiceCurrency | finance.Payments | TenantId,InvoiceId,CurrencyCode | finance.Invoices | TenantId,InvoiceId,CurrencyCode | Optional |
| 116 | FK_Refunds_PaymentCurrency | finance.Refunds | TenantId,PaymentId,CurrencyCode | finance.Payments | TenantId,PaymentId,CurrencyCode | Required |
| 117 | FK_OrderFulfillments_Order_FulfillmentMethod | shop.OrderFulfillments | TenantId,OrderId,FulfillmentType | shop.Orders | TenantId,OrderId,FulfillmentMethod | Required |

Composite and alternate-key exceptions of interest:

- Fulfillment relationship: `shop.OrderFulfillments(TenantId, OrderId, FulfillmentType)` -> `shop.Orders(TenantId, OrderId, FulfillmentMethod)`.
- Camera/device relationships use tenant, device and branch components.
- Security incident/camera relationships use tenant, branch and camera components.
- Invoice/payment/refund/line relationships preserve tenant/currency composite keys.
- FileAsset relationships preserve nullable `TenantId` semantics and a separate physical composite FK.

No tenant model redesign is approved.

## 11. FulfillmentType mapping

The exact mapping is:

- Entity: `LibraryERP.Domain.Entities.Shop.OrderFulfillment`
- CLR property: `FulfillmentType`
- CLR enum: `LibraryERP.Domain.Enums.Shop.FulfillmentMethod`
- Physical table: `shop.OrderFulfillments`
- Physical column: `FulfillmentType`
- SQL type: `tinyint`
- Nullability: not nullable
- Conversion: `.HasConversion<byte>()`
- Composite principal: `shop.Orders(TenantId, OrderId, FulfillmentMethod)`
- Composite FK: `FK_OrderFulfillments_Order_FulfillmentMethod`

The migration must create `FulfillmentType`, not `FulfillmentMethod`, and must retain the alternate principal key.

## 12. Initial migration implementation specification

### Migration command for 02-E

```powershell
$env:LIBRARYERP_DESIGN_TIME_CONNECTION = "<isolated-local-SQL-Server-connection-string>"
dotnet ef migrations add InitialV04 `
  --project .\LibraryERP.Infrastructure\LibraryERP.Infrastructure.csproj `
  --startup-project .\LibraryERP.MigrationsHost\LibraryERP.MigrationsHost.csproj `
  --output-dir Migrations `
  --context LibraryErpDbContext
```

The command is specified for later implementation and must not run in this phase.

### `Up` design

1. Create the 18 schemas in approved order.
2. Create 67 tables and 553 columns with exact source types, lengths, precision, nullability, identities and rowversions.
3. Create 67 primary keys.
4. Create 26 alternate keys before dependent FKs that use them.
5. Create 35 named SQL UNIQUE constraints by explicit SQL rather than unique-index-only provider DDL.
6. Create 24 standalone indexes with exact names, filters, directions and INCLUDE columns.
7. Create 81 named defaults after their columns exist.
8. Create 109 named CHECK constraints after table creation.
9. Create 116 normal named foreign keys from EF generated operations.
10. For `FK_VideoEvidence_FileTenant`, suppress the generated one-column FK and add only the composite SQL FK.
11. Add `FK_OrderFulfillments_Order_FulfillmentMethod` as the source principal/fulfillment relationship.
12. Add `__EFMigrationsHistory` normally.

Provider-generated duplicate defaults must be removed. Provider-generated duplicate one-column FKs or unique indexes must be removed.

### `Down` design

1. Drop composite and normal foreign keys.
2. Drop CHECK constraints.
3. Drop standalone indexes.
4. Drop 35 source UNIQUE constraints, alternate keys and defaults.
5. Drop named defaults before columns.
6. Drop tables and then schemas only in reverse dependency order.
7. Do not drop `FulfillmentType` and rename it to `FulfillmentMethod`.
8. Do not remove the final `LibraryERP.MigrationsHost` or project infrastructure.

Rollback is data-destructive for a fresh schema and must be tested only on a disposable database.

## 13. Future migration maintenance strategy

- Keep migrations and snapshot in `LibraryERP.Infrastructure/Migrations`.
- Keep MigrationsHost as the startup project.
- Do not maintain physical SQL exceptions only in documentation.
- Maintain an approved custom migration SQL helper/catalog for defaults and named constraints.
- Add snapshot review to every migration PR.
- For EF model changes that alter SQL object types, update both the EF mapping and custom migration SQL.
- Never accept a migration that silently:
  - replaces a named default with an unnamed default;
  - replaces a source UNIQUE constraint with a unique index;
  - replaces `FulfillmentType` with `FulfillmentMethod`;
  - generates the one-column `FK_VideoEvidence_FileTenant`;
  - adds provider `IS NOT NULL` filters to the two nullable unique rules.

## 14. Disposable SQL Server validation plan

The validation environment must be isolated, disposable SQL Server Developer/Express or container.

### A. Create and apply

```powershell
# Target only an isolated disposable database.
$env:LIBRARYERP_DESIGN_TIME_CONNECTION = "<disposable-connection-string>"
dotnet run --project .\LibraryERP.MigrationsHost\LibraryERP.MigrationsHost.csproj --configuration Release -- --verify-model
dotnet ef database update --project .\LibraryERP.Infrastructure\LibraryERP.Infrastructure.csproj --startup-project .\LibraryERP.MigrationsHost\LibraryERP.MigrationsHost.csproj --context LibraryErpDbContext
```

These commands are for future 02-E execution. They must not be run in this phase.

### B. Catalog queries

Tables and columns:

```sql
SELECT s.name AS SchemaName, t.name AS TableName,
       c.column_id, c.name AS ColumnName, ty.name AS TypeName,
       c.max_length, c.precision, c.scale, c.is_nullable,
       c.is_identity, c.is_rowguidcol
FROM sys.tables t
JOIN sys.schemas s ON s.schema_id = t.schema_id
JOIN sys.columns c ON c.object_id = t.object_id
JOIN sys.types ty ON ty.user_type_id = c.user_type_id
WHERE s.name IN (N'platform',N'organization',N'identity',N'security',N'staff',
                 N'crm',N'messaging',N'catalog',N'circulation',N'membership',
                 N'inventory',N'shop',N'finance',N'facilities',N'devices',
                 N'notifications',N'files',N'audit')
ORDER BY s.name,t.name,c.column_id;
```

Named defaults:

```sql
SELECT s.name AS SchemaName, t.name AS TableName, c.name AS ColumnName,
       dc.name AS ConstraintName, dc.definition
FROM sys.default_constraints dc
JOIN sys.tables t ON t.object_id = dc.parent_object_id
JOIN sys.schemas s ON s.schema_id = t.schema_id
JOIN sys.columns c ON c.object_id = dc.parent_object_id
                    AND c.column_id = dc.parent_column_id
ORDER BY s.name,t.name,c.name;
```

Unique constraints:

```sql
SELECT s.name AS SchemaName,t.name AS TableName,k.name AS ConstraintName,
       k.type,k.is_disabled,k.is_not_trusted
FROM sys.key_constraints k
JOIN sys.tables t ON t.parent_object_id = k.parent_object_id
JOIN sys.schemas s ON s.schema_id = t.schema_id
WHERE k.type = 'UQ'
ORDER BY s.name,t.name,k.name;
```

Unique and standalone indexes:

```sql
SELECT s.name AS SchemaName,t.name AS TableName,i.name AS IndexName,
       i.is_unique,i.filter_definition,
       STRING_AGG(c.name + CASE WHEN ic.is_descending_key=1 THEN ' DESC' ELSE ' ASC' END,
                  ',') WITHIN GROUP (ORDER BY ic.index_column_id) AS KeyColumns
FROM sys.indexes i
JOIN sys.tables t ON t.object_id=i.object_id
JOIN sys.schemas s ON s.schema_id=t.schema_id
JOIN sys.index_columns ic ON ic.object_id=i.object_id AND ic.index_id=i.index_id
                         AND ic.key_ordinal>0
JOIN sys.columns c ON c.object_id=ic.object_id AND c.column_id=ic.column_id
WHERE i.name IS NOT NULL AND i.is_hypothetical=0
GROUP BY s.name,t.name,i.name,i.is_unique,i.filter_definition
ORDER BY s.name,t.name,i.name;
```

CHECK constraints:

```sql
SELECT s.name AS SchemaName,t.name AS TableName,cc.name AS ConstraintName,
       cc.definition,cc.is_disabled,cc.is_not_trusted
FROM sys.check_constraints cc
JOIN sys.tables t ON t.object_id=cc.parent_object_id
JOIN sys.schemas s ON s.schema_id=t.schema_id
ORDER BY s.name,t.name,cc.name;
```

Foreign keys:

```sql
SELECT s.name AS SchemaName,t.name AS TableName,fk.name AS ConstraintName,
       ps.name AS PrincipalSchema,pt.name AS PrincipalTable,
       fk.delete_referential_action_desc,
       STUFF((SELECT ','+c.name
              FROM sys.foreign_key_columns fkc
              JOIN sys.columns c ON c.object_id=fkc.parent_object_id
                                  AND c.column_id=fkc.parent_column_id
              WHERE fkc.constraint_object_id=fk.object_id
              ORDER BY fkc.constraint_column_id
              FOR XML PATH(''),TYPE).value('.','nvarchar(max)'),1,1,'') AS DependentColumns,
       STUFF((SELECT ','+c.name
              FROM sys.foreign_key_columns fkc
              JOIN sys.columns c ON c.object_id=fkc.referenced_object_id
                                  AND c.column_id=fkc.referenced_column_id
              WHERE fkc.constraint_object_id=fk.object_id
              ORDER BY fkc.constraint_column_id
              FOR XML PATH(''),TYPE).value('.','nvarchar(max)'),1,1,'') AS PrincipalColumns
FROM sys.foreign_keys fk
JOIN sys.tables t ON t.object_id=fk.parent_object_id
JOIN sys.schemas s ON s.schema_id=t.schema_id
JOIN sys.tables pt ON pt.object_id=fk.referenced_object_id
JOIN sys.schemas ps ON ps.schema_id=pt.schema_id
ORDER BY s.name,t.name,fk.name;
```

Identity and rowversion:

```sql
SELECT s.name AS SchemaName,t.name AS TableName,c.name AS ColumnName,
       c.is_identity,c.is_rowguidcol,ty.name AS TypeName
FROM sys.tables t
JOIN sys.schemas s ON s.schema_id=t.schema_id
JOIN sys.columns c ON c.object_id=t.object_id
JOIN sys.types ty ON ty.user_type_id=c.user_type_id
WHERE c.is_identity=1 OR ty.name=N'rowversion'
ORDER BY s.name,t.name,c.column_id;
```

Migration history:

```sql
SELECT MigrationId, ProductVersion
FROM dbo.__EFMigrationsHistory
ORDER BY MigrationId;
```

Composite fulfillment and tenant FK:

```sql
SELECT fk.name,fk.delete_referential_action_desc
FROM sys.foreign_keys fk
JOIN sys.tables t ON t.object_id=fk.parent_object_id
JOIN sys.schemas s ON s.schema_id=t.schema_id
WHERE s.name=N'devices' AND t.name=N'VideoEvidenceClips'
  AND fk.name=N'FK_VideoEvidence_FileTenant';

SELECT TABLE_SCHEMA,TABLE_NAME,COLUMN_NAME,DATA_TYPE,CHARACTER_MAXIMUM_LENGTH,
       NUMERIC_PRECISION,NUMERIC_SCALE,IS_NULLABLE
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_SCHEMA=N'shop'
  AND TABLE_NAME=N'OrderFulfillments'
  AND COLUMN_NAME=N'FulfillmentType';
```

Validation acceptance:

- 67 tables.
- 553 columns.
- 67 primary keys.
- 61 SQL UNIQUE constraints.
- 24 standalone indexes, including exactly 10 unique standalone indexes.
- 81 defaults with exact names and expressions.
- 109 checks, enabled and trusted.
- 117 foreign keys.
- exact composite `FK_VideoEvidence_FileTenant`.
- exact `FulfillmentType` column as `tinyint NOT NULL`.
- 60 identities and 7 rowversions.
- no duplicate or redundant objects.
- migration history contains only the reviewed baseline ID.

Rollback:

- Update to the baseline, then record before/after catalog snapshots.
- Run migration `Down` on the disposable database.
- Verify tables, constraints, indexes and history are removed or restored consistently.
- Verify no residual duplicate one-column FK or default constraint remains.
- Do not claim rollback preserves data; a migration rollback only proves DDL behavior.

## 15. Existing database adoption restrictions

The initial migration must not be used blindly against an existing v0.4 database.

Before baseline adoption, a separately approved procedure must:

- Compare every table and 553 columns against live catalog metadata.
- Compare all 67 PKs, 61 UNIQUE objects, 24 standalone indexes, 81 defaults, 109 checks and 117 FKs.
- Verify constraint trust/enabled state and tenant consistency.
- Verify existing data satisfies every key and CHECK.
- Inspect `__EFMigrationsHistory` and reject unknown or contradictory history.
- Confirm full backup and restore.
- Require target confirmation and independent approval.
- Never use an ignore-changes mechanism as a substitute for catalog and data verification.

Marking a migration as applied does not prove database compatibility. It only establishes EF history bookkeeping after a separate parity verification.

## 16. Risks and unresolved issues

| Severity | Issue | Why it matters | Resolution |
|---|---|---|---|
| Medium | Live SQL Server catalog/data parity is not available | The migration has not been tested against an actual SQL engine | Require disposable SQL Server validation and separately approved existing-database preflight |
| Medium | EF-generated UNIQUE constraints versus indexes | Exact object type and future migration diffs depend on the migration implementation | Use explicit SQL for the 35 source UNIQUE objects and prevent duplicate generated indexes |
| Medium | 81 named defaults | EF 8 does not retain names in model metadata | Explicit named `MigrationBuilder.Sql` plus snapshot expression metadata |
| Medium | Composite tenant FK | EF uses one-column navigation while SQL is composite | Add only the two-column physical FK; keep EF navigation unchanged |
| Medium | Nullable unique rules | Provider convention could add `IS NOT NULL` filters | Preserve `.HasFilter(null)` and add unfiltered SQL UNIQUE constraints |
| Low | CHECK expression quoting | SQL Server can differ from simplified C# or migration text | Preserve catalog/source expressions exactly and compare catalog output |
| Informational | No migration or snapshot exists | This is expected before 02-E | 02-E may scaffold only after approval |
| Informational | Rollback limits | `Down` proves DDL rollback, not existing data recovery | Test only disposable DB and require backup for adoption |

## 17. Final approval checklist

| Area | Result |
|---|---|
| 81 named defaults inventoried | PASS |
| 61 SQL UNIQUE constraints inventoried and classified | PASS |
| 26 alternate-key representation verified | PASS |
| 35 unique-index representation verified | PASS |
| 24 standalone indexes inventoried | PASS |
| 10 unique standalone indexes distinguished | PASS |
| Two nullable unique rules specified | PASS |
| Composite tenant FK exact design specified | PASS |
| 109 CHECK constraints inventoried | PASS |
| FulfillmentType physical mapping confirmed | PASS |
| Initial migration Up/Down design specified | PASS |
| Future snapshot synchronization specified | PASS |
| Disposable SQL validation plan specified | PASS |
| Existing database adoption separation specified | PASS |
| No unresolved blocker | PASS |
| No source/project/package change in 02-D | PASS |
| No database access or migration operation | PASS |

**Final decision:** `APPROVED — READY FOR MASTER PROMPT 02-E`.
