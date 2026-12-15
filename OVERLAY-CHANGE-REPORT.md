# LibraryERP Infrastructure overlay — contents and change report

Generated against the exact `LibraryERP.rar` repository snapshot supplied in this conversation.

## Summary

- New files: **93**
- Modified existing files: **17**
- Deleted files: **0**
- The ZIP also contains three package-only helper files: `APPLY-OVERLAY.md`, this change report, and `OVERLAY-MANIFEST.json`.
- Existing `global.json`, `Directory.Build.props`, `Directory.Build.targets`, and `Directory.Packages.props` were verified as correct and are intentionally not replaced.
- Domain source changes do not alter the SQL schema or persisted codes.

## Infrastructure and tooling included

- 67 EF Core configuration classes (one for each v0.4 SQL table).
- `LibraryErpDbContext` with 67 DbSets and reviewed conventions.
- Infrastructure DI extension and SQL Server EF Core 8 provider.
- `LibraryERP.MigrationsHost` design-time factory and runtime EF model verifier.
- SQL schema/model source, persistence catalogs, default catalog, migration exceptions, validators and deep audit.
- Updated root solution, build scripts, CI workflow and repository structure validator.

## Exact Domain files modified

- `LibraryERP.Domain/Entities/Shop/OrderFulfillment.cs`
- `LibraryERP.Domain/Enums/Shop/FulfillmentType.cs`
- `LibraryERP.Domain/README.md`
- `LibraryERP.Domain/docs/SqlSchemaModel.json`
- `LibraryERP.Domain/docs/Static-Validation-Report.json`
- `LibraryERP.Domain/docs/Status-Type-Dictionary-v0.4.md`
- `LibraryERP.Domain/docs/source/LibraryERP_v0.4_Status_Type_Dictionary_Final.md`
- `LibraryERP.Domain/scripts/validate-domain.py`

## Exact Domain files added

- `LibraryERP.Domain/docs/Fulfillment-Enum-Compatibility.md`

## All new files

- `.config/dotnet-tools.json`
- `LibraryERP.Domain/docs/Fulfillment-Enum-Compatibility.md`
- `LibraryERP.Infrastructure/DependencyInjection/InfrastructureServiceCollectionExtensions.cs`
- `LibraryERP.Infrastructure/LibraryERP.Infrastructure.csproj`
- `LibraryERP.Infrastructure/Migrations/README.md`
- `LibraryERP.Infrastructure/Persistence/Configurations/Audit/ActivityEventConfiguration.cs`
- `LibraryERP.Infrastructure/Persistence/Configurations/Catalog/AuthorConfiguration.cs`
- `LibraryERP.Infrastructure/Persistence/Configurations/Catalog/BookEditionCategoryConfiguration.cs`
- `LibraryERP.Infrastructure/Persistence/Configurations/Catalog/BookEditionConfiguration.cs`
- `LibraryERP.Infrastructure/Persistence/Configurations/Catalog/BookWorkAuthorConfiguration.cs`
- `LibraryERP.Infrastructure/Persistence/Configurations/Catalog/BookWorkConfiguration.cs`
- `LibraryERP.Infrastructure/Persistence/Configurations/Catalog/CategoryConfiguration.cs`
- `LibraryERP.Infrastructure/Persistence/Configurations/Catalog/PublisherConfiguration.cs`
- `LibraryERP.Infrastructure/Persistence/Configurations/Circulation/BookCopyConfiguration.cs`
- `LibraryERP.Infrastructure/Persistence/Configurations/Circulation/BookReservationConfiguration.cs`
- `LibraryERP.Infrastructure/Persistence/Configurations/Circulation/BorrowingRuleConfiguration.cs`
- `LibraryERP.Infrastructure/Persistence/Configurations/Circulation/LoanConfiguration.cs`
- `LibraryERP.Infrastructure/Persistence/Configurations/Crm/CustomerAddressConfiguration.cs`
- `LibraryERP.Infrastructure/Persistence/Configurations/Crm/CustomerContactConfiguration.cs`
- `LibraryERP.Infrastructure/Persistence/Configurations/Crm/CustomerInteractionConfiguration.cs`
- `LibraryERP.Infrastructure/Persistence/Configurations/Crm/CustomerProfileConfiguration.cs`
- `LibraryERP.Infrastructure/Persistence/Configurations/Crm/CustomerTagAssignmentConfiguration.cs`
- `LibraryERP.Infrastructure/Persistence/Configurations/Crm/CustomerTagConfiguration.cs`
- `LibraryERP.Infrastructure/Persistence/Configurations/Crm/ServiceRequestConfiguration.cs`
- `LibraryERP.Infrastructure/Persistence/Configurations/Devices/CameraConfiguration.cs`
- `LibraryERP.Infrastructure/Persistence/Configurations/Devices/DeviceCommandConfiguration.cs`
- `LibraryERP.Infrastructure/Persistence/Configurations/Devices/DeviceConfiguration.cs`
- `LibraryERP.Infrastructure/Persistence/Configurations/Devices/SecurityIncidentConfiguration.cs`
- `LibraryERP.Infrastructure/Persistence/Configurations/Devices/VideoEvidenceClipConfiguration.cs`
- `LibraryERP.Infrastructure/Persistence/Configurations/Facilities/ResourceConfiguration.cs`
- `LibraryERP.Infrastructure/Persistence/Configurations/Facilities/ResourceReservationConfiguration.cs`
- `LibraryERP.Infrastructure/Persistence/Configurations/Files/FileAssetConfiguration.cs`
- `LibraryERP.Infrastructure/Persistence/Configurations/Finance/EmployeeSalaryRecordConfiguration.cs`
- `LibraryERP.Infrastructure/Persistence/Configurations/Finance/ExpenseConfiguration.cs`
- `LibraryERP.Infrastructure/Persistence/Configurations/Finance/InvoiceConfiguration.cs`
- `LibraryERP.Infrastructure/Persistence/Configurations/Finance/PaymentAttemptConfiguration.cs`
- `LibraryERP.Infrastructure/Persistence/Configurations/Finance/PaymentConfiguration.cs`
- `LibraryERP.Infrastructure/Persistence/Configurations/Finance/PayrollPeriodConfiguration.cs`
- `LibraryERP.Infrastructure/Persistence/Configurations/Finance/PayslipConfiguration.cs`
- `LibraryERP.Infrastructure/Persistence/Configurations/Finance/RefundConfiguration.cs`
- `LibraryERP.Infrastructure/Persistence/Configurations/Identity/UserConfiguration.cs`
- `LibraryERP.Infrastructure/Persistence/Configurations/Inventory/ProductConfiguration.cs`
- `LibraryERP.Infrastructure/Persistence/Configurations/Inventory/StockBalanceConfiguration.cs`
- `LibraryERP.Infrastructure/Persistence/Configurations/Inventory/StockMovementConfiguration.cs`
- `LibraryERP.Infrastructure/Persistence/Configurations/Inventory/SupplierConfiguration.cs`
- `LibraryERP.Infrastructure/Persistence/Configurations/Inventory/WarehouseConfiguration.cs`
- `LibraryERP.Infrastructure/Persistence/Configurations/Membership/CustomerMembershipConfiguration.cs`
- `LibraryERP.Infrastructure/Persistence/Configurations/Membership/MembershipPlanConfiguration.cs`
- `LibraryERP.Infrastructure/Persistence/Configurations/Messaging/ConversationConfiguration.cs`
- `LibraryERP.Infrastructure/Persistence/Configurations/Messaging/ConversationParticipantConfiguration.cs`
- `LibraryERP.Infrastructure/Persistence/Configurations/Messaging/MessageConfiguration.cs`
- `LibraryERP.Infrastructure/Persistence/Configurations/Notifications/UserNotificationConfiguration.cs`
- `LibraryERP.Infrastructure/Persistence/Configurations/Organization/BranchConfiguration.cs`
- `LibraryERP.Infrastructure/Persistence/Configurations/Organization/BranchServiceConfiguration.cs`
- `LibraryERP.Infrastructure/Persistence/Configurations/Organization/TenantSettingConfiguration.cs`
- `LibraryERP.Infrastructure/Persistence/Configurations/Platform/PlatformPlanConfiguration.cs`
- `LibraryERP.Infrastructure/Persistence/Configurations/Platform/TenantConfiguration.cs`
- `LibraryERP.Infrastructure/Persistence/Configurations/Platform/TenantSubscriptionConfiguration.cs`
- `LibraryERP.Infrastructure/Persistence/Configurations/Security/PermissionConfiguration.cs`
- `LibraryERP.Infrastructure/Persistence/Configurations/Security/RoleConfiguration.cs`
- `LibraryERP.Infrastructure/Persistence/Configurations/Security/RolePermissionConfiguration.cs`
- `LibraryERP.Infrastructure/Persistence/Configurations/Security/UserRoleAssignmentConfiguration.cs`
- `LibraryERP.Infrastructure/Persistence/Configurations/Security/UserTenantAccessConfiguration.cs`
- `LibraryERP.Infrastructure/Persistence/Configurations/Shop/CartConfiguration.cs`
- `LibraryERP.Infrastructure/Persistence/Configurations/Shop/CartItemConfiguration.cs`
- `LibraryERP.Infrastructure/Persistence/Configurations/Shop/OrderConfiguration.cs`
- `LibraryERP.Infrastructure/Persistence/Configurations/Shop/OrderFulfillmentConfiguration.cs`
- `LibraryERP.Infrastructure/Persistence/Configurations/Shop/OrderItemConfiguration.cs`
- `LibraryERP.Infrastructure/Persistence/Configurations/Shop/ProductListingConfiguration.cs`
- `LibraryERP.Infrastructure/Persistence/Configurations/Shop/StorefrontConfiguration.cs`
- `LibraryERP.Infrastructure/Persistence/Configurations/Staff/EmployeeBranchAssignmentConfiguration.cs`
- `LibraryERP.Infrastructure/Persistence/Configurations/Staff/EmployeeProfileConfiguration.cs`
- `LibraryERP.Infrastructure/Persistence/LibraryErpDbContext.cs`
- `LibraryERP.Infrastructure/docs/Deep-Static-Audit.json`
- `LibraryERP.Infrastructure/docs/EFCore-Mapping-Strategy.md`
- `LibraryERP.Infrastructure/docs/FK-CLR-Type-Validation.json`
- `LibraryERP.Infrastructure/docs/Infrastructure-Model-Inventory.json`
- `LibraryERP.Infrastructure/docs/Migration-SQL-Exceptions.md`
- `LibraryERP.Infrastructure/docs/Sql-Defaults-Catalog.json`
- `LibraryERP.Infrastructure/docs/Sql-Persistence-Catalog.json`
- `LibraryERP.Infrastructure/docs/Sql-Persistence-Catalog.md`
- `LibraryERP.Infrastructure/docs/SqlSchemaModel.json`
- `LibraryERP.Infrastructure/docs/Static-Infrastructure-Build-Inventory.json`
- `LibraryERP.Infrastructure/docs/Static-Infrastructure-Validation.json`
- `LibraryERP.Infrastructure/docs/source/LibraryERP_v0.4_Create_All_Tables_Phase8.sql`
- `LibraryERP.Infrastructure/docs/source/Status-Type-Dictionary-v0.4.md`
- `LibraryERP.Infrastructure/scripts/deep-audit-infrastructure.py`
- `LibraryERP.Infrastructure/scripts/validate-fk-clr-types.py`
- `LibraryERP.Infrastructure/scripts/validate-infrastructure.py`
- `LibraryERP.MigrationsHost/LibraryERP.MigrationsHost.csproj`
- `LibraryERP.MigrationsHost/LibraryErpDesignTimeDbContextFactory.cs`
- `LibraryERP.MigrationsHost/Program.cs`
- `LibraryERP.MigrationsHost/README.md`

## All modified files

- `.github/workflows/ci.yml`
- `LibraryERP.Domain/Entities/Shop/OrderFulfillment.cs`
- `LibraryERP.Domain/Enums/Shop/FulfillmentType.cs`
- `LibraryERP.Domain/README.md`
- `LibraryERP.Domain/docs/SqlSchemaModel.json`
- `LibraryERP.Domain/docs/Static-Validation-Report.json`
- `LibraryERP.Domain/docs/Status-Type-Dictionary-v0.4.md`
- `LibraryERP.Domain/docs/source/LibraryERP_v0.4_Status_Type_Dictionary_Final.md`
- `LibraryERP.Domain/scripts/validate-domain.py`
- `LibraryERP.Infrastructure/README.md`
- `LibraryERP.sln`
- `README.md`
- `build.ps1`
- `build.sh`
- `docs/Domain-Source-Manifest.json`
- `docs/Repository-Validation-Result.json`
- `scripts/validate-repository.py`

## Deleted files

None. The overlay contains no delete operation.
