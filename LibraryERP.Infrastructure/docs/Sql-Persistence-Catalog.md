# SQL Persistence Catalog — LibraryERP v0.4

Authoritative source: `LibraryERP_v0.4_Create_All_Tables_Phase8.sql`. The following lists represent active objects after chronological processing of CREATE, ALTER ADD and DROP operations.

## Final object counts

| Object | Count |
|---|---:|
| Schemas | 18 |
| Tables | 67 |
| Primary keys | 67 |
| Unique constraints | 61 |
| CHECK constraints | 109 |
| Foreign keys | 117 |
| Standalone indexes | 24 |

## Primary keys

| Table | Constraint | Columns |
|---|---|---|
| `platform.Tenants` | `PK_Tenants` | `TenantId` |
| `platform.PlatformPlans` | `PK_PlatformPlans` | `PlatformPlanId` |
| `platform.TenantSubscriptions` | `PK_TenantSubscriptions` | `TenantSubscriptionId` |
| `organization.Branches` | `PK_Branches` | `BranchId` |
| `organization.TenantSettings` | `PK_TenantSettings` | `TenantSettingId` |
| `organization.BranchServices` | `PK_BranchServices` | `BranchServiceId` |
| `identity.Users` | `PK_Users` | `UserId` |
| `security.Roles` | `PK_Roles` | `RoleId` |
| `security.Permissions` | `PK_Permissions` | `PermissionId` |
| `security.RolePermissions` | `PK_RolePermissions` | `RoleId, PermissionId` |
| `security.UserTenantAccess` | `PK_UserTenantAccess` | `UserTenantAccessId` |
| `security.UserRoleAssignments` | `PK_UserRoleAssignments` | `UserRoleAssignmentId` |
| `staff.EmployeeProfiles` | `PK_EmployeeProfiles` | `EmployeeProfileId` |
| `staff.EmployeeBranchAssignments` | `PK_EmployeeBranchAssignments` | `EmployeeBranchAssignmentId` |
| `crm.CustomerProfiles` | `PK_CustomerProfiles` | `CustomerProfileId` |
| `crm.CustomerContacts` | `PK_CustomerContacts` | `CustomerContactId` |
| `crm.CustomerAddresses` | `PK_CustomerAddresses` | `CustomerAddressId` |
| `crm.CustomerTags` | `PK_CustomerTags` | `CustomerTagId` |
| `crm.CustomerTagAssignments` | `PK_CustomerTagAssignments` | `CustomerProfileId, CustomerTagId` |
| `crm.CustomerInteractions` | `PK_CustomerInteractions` | `CustomerInteractionId` |
| `crm.ServiceRequests` | `PK_ServiceRequests` | `ServiceRequestId` |
| `catalog.Publishers` | `PK_Publishers` | `PublisherId` |
| `catalog.Authors` | `PK_Authors` | `AuthorId` |
| `catalog.BookWorks` | `PK_BookWorks` | `BookWorkId` |
| `catalog.BookWorkAuthors` | `PK_BookWorkAuthors` | `BookWorkId, AuthorId` |
| `catalog.BookEditions` | `PK_BookEditions` | `BookEditionId` |
| `catalog.Categories` | `PK_Categories` | `CategoryId` |
| `catalog.BookEditionCategories` | `PK_BookEditionCategories` | `BookEditionId, CategoryId` |
| `circulation.BookCopies` | `PK_BookCopies` | `BookCopyId` |
| `membership.MembershipPlans` | `PK_MembershipPlans` | `MembershipPlanId` |
| `membership.CustomerMemberships` | `PK_CustomerMemberships` | `CustomerMembershipId` |
| `circulation.BorrowingRules` | `PK_BorrowingRules` | `BorrowingRuleId` |
| `circulation.Loans` | `PK_Loans` | `LoanId` |
| `circulation.BookReservations` | `PK_BookReservations` | `BookReservationId` |
| `inventory.Products` | `PK_Products` | `ProductId` |
| `inventory.Warehouses` | `PK_Warehouses` | `WarehouseId` |
| `inventory.StockBalances` | `PK_StockBalances` | `StockBalanceId` |
| `inventory.StockMovements` | `PK_StockMovements` | `StockMovementId` |
| `inventory.Suppliers` | `PK_Suppliers` | `SupplierId` |
| `shop.Storefronts` | `PK_Storefronts` | `StorefrontId` |
| `shop.ProductListings` | `PK_ProductListings` | `ProductListingId` |
| `shop.Carts` | `PK_Carts` | `CartId` |
| `shop.CartItems` | `PK_CartItems` | `CartItemId` |
| `shop.Orders` | `PK_Orders` | `OrderId` |
| `shop.OrderItems` | `PK_OrderItems` | `OrderItemId` |
| `shop.OrderFulfillments` | `PK_OrderFulfillments` | `OrderFulfillmentId` |
| `finance.Invoices` | `PK_Invoices` | `InvoiceId` |
| `finance.Payments` | `PK_Payments` | `PaymentId` |
| `finance.PaymentAttempts` | `PK_PaymentAttempts` | `PaymentAttemptId` |
| `finance.Refunds` | `PK_Refunds` | `RefundId` |
| `finance.Expenses` | `PK_Expenses` | `ExpenseId` |
| `finance.PayrollPeriods` | `PK_PayrollPeriods` | `PayrollPeriodId` |
| `finance.EmployeeSalaryRecords` | `PK_EmployeeSalaryRecords` | `EmployeeSalaryRecordId` |
| `finance.Payslips` | `PK_Payslips` | `PayslipId` |
| `messaging.Conversations` | `PK_Conversations` | `ConversationId` |
| `messaging.ConversationParticipants` | `PK_ConversationParticipants` | `ConversationParticipantId` |
| `messaging.Messages` | `PK_Messages` | `MessageId` |
| `notifications.UserNotifications` | `PK_UserNotifications` | `UserNotificationId` |
| `files.FileAssets` | `PK_FileAssets` | `FileAssetId` |
| `devices.Devices` | `PK_Devices` | `DeviceId` |
| `devices.Cameras` | `PK_Cameras` | `CameraId` |
| `devices.DeviceCommands` | `PK_DeviceCommands` | `DeviceCommandId` |
| `devices.SecurityIncidents` | `PK_SecurityIncidents` | `SecurityIncidentId` |
| `devices.VideoEvidenceClips` | `PK_VideoEvidenceClips` | `VideoEvidenceClipId` |
| `facilities.Resources` | `PK_Resources` | `ResourceId` |
| `facilities.ResourceReservations` | `PK_ResourceReservations` | `ResourceReservationId` |
| `audit.ActivityEvents` | `PK_ActivityEvents` | `ActivityEventId` |

## Unique constraints

| Table | Constraint | Columns |
|---|---|---|
| `platform.Tenants` | `UQ_Tenants_Code` | `TenantCode` |
| `platform.PlatformPlans` | `UQ_PlatformPlans_Code` | `Code` |
| `platform.TenantSubscriptions` | `UQ_TenantSubs_TenantId` | `TenantId, TenantSubscriptionId` |
| `organization.Branches` | `UQ_Branches_Tenant_Branch` | `TenantId, BranchId` |
| `organization.Branches` | `UQ_Branches_Code` | `TenantId, BranchCode` |
| `organization.TenantSettings` | `UQ_TenantSettings_Key` | `TenantId, SettingKey` |
| `organization.BranchServices` | `UQ_BranchServices` | `TenantId, BranchId, ServiceCode` |
| `identity.Users` | `UQ_Users_UserName` | `UserName` |
| `security.Roles` | `UQ_Roles_Tenant_Code` | `TenantId, Code` |
| `security.Permissions` | `UQ_Permissions_Code` | `Code` |
| `security.UserTenantAccess` | `UQ_UserTenantAccess` | `UserId, TenantId` |
| `staff.EmployeeProfiles` | `UQ_EmployeeProfiles_Tenant_Id` | `TenantId, EmployeeProfileId` |
| `staff.EmployeeProfiles` | `UQ_EmployeeProfiles_Number` | `TenantId, EmployeeNumber` |
| `staff.EmployeeProfiles` | `UQ_EmployeeProfiles_User` | `TenantId, UserId` |
| `crm.CustomerProfiles` | `UQ_CustomerProfiles_Tenant_Id` | `TenantId, CustomerProfileId` |
| `crm.CustomerProfiles` | `UQ_CustomerProfiles_Number` | `TenantId, CustomerNumber` |
| `crm.CustomerTags` | `UQ_CustomerTags` | `TenantId, Name` |
| `crm.ServiceRequests` | `UQ_ServiceRequests_Number` | `TenantId, RequestNumber` |
| `catalog.Publishers` | `UQ_Publishers_Name` | `Name` |
| `circulation.BookCopies` | `UQ_BookCopies_Tenant_Id` | `TenantId, BookCopyId` |
| `circulation.BookCopies` | `UQ_BookCopies_Barcode` | `TenantId, Barcode` |
| `membership.MembershipPlans` | `UQ_MembershipPlans_Tenant_Id` | `TenantId, MembershipPlanId` |
| `inventory.Products` | `UQ_Products_Tenant_Id` | `TenantId, ProductId` |
| `inventory.Products` | `UQ_Products_SKU` | `TenantId, SKU` |
| `inventory.Warehouses` | `UQ_Warehouses_Tenant_Id` | `TenantId, WarehouseId` |
| `inventory.Warehouses` | `UQ_Warehouses_Code` | `TenantId, Code` |
| `inventory.StockBalances` | `UQ_StockBalances` | `TenantId, WarehouseId, ProductId` |
| `inventory.Suppliers` | `UQ_Suppliers_Tenant_Id` | `TenantId, SupplierId` |
| `shop.Storefronts` | `UQ_Storefronts_Tenant_Id` | `TenantId, StorefrontId` |
| `shop.ProductListings` | `UQ_ProductListings_Tenant_Id` | `TenantId, ProductListingId` |
| `shop.Orders` | `UQ_Orders_Tenant_Id` | `TenantId, OrderId` |
| `shop.Orders` | `UQ_Orders_Number` | `TenantId, OrderNumber` |
| `finance.Invoices` | `UQ_Invoices_Tenant_Id` | `TenantId, InvoiceId` |
| `finance.Invoices` | `UQ_Invoices_Number` | `TenantId, InvoiceNumber` |
| `finance.PaymentAttempts` | `UQ_PaymentAttempts` | `PaymentId, AttemptNumber` |
| `finance.PayrollPeriods` | `UQ_PayrollPeriods` | `TenantId, PeriodStart, PeriodEnd` |
| `finance.Payslips` | `UQ_Payslips` | `PayrollPeriodId, EmployeeProfileId` |
| `messaging.ConversationParticipants` | `UQ_ConversationParticipants` | `ConversationId, UserId` |
| `devices.Devices` | `UQ_Devices_Tenant_Id` | `TenantId, DeviceId` |
| `devices.Devices` | `UQ_Devices_Code` | `TenantId, DeviceCode` |
| `devices.Cameras` | `UQ_Cameras_Device` | `DeviceId` |
| `facilities.Resources` | `UQ_Resources_Tenant_Id` | `TenantId, ResourceId` |
| `facilities.Resources` | `UQ_Resources_Code` | `TenantId, BranchId, ResourceCode` |
| `messaging.Conversations` | `UQ_Conversations_Tenant_Id` | `TenantId, ConversationId` |
| `crm.CustomerTags` | `UQ_CustomerTags_Tenant_Id` | `TenantId, CustomerTagId` |
| `shop.Carts` | `UQ_Carts_Tenant_Id` | `TenantId, CartId` |
| `finance.Payments` | `UQ_Payments_Tenant_Id` | `TenantId, PaymentId` |
| `finance.PayrollPeriods` | `UQ_PayrollPeriods_Tenant_Id` | `TenantId, PayrollPeriodId` |
| `devices.Devices` | `UQ_Devices_Tenant_Device_Branch` | `TenantId, DeviceId, BranchId` |
| `devices.Cameras` | `UQ_Cameras_Tenant_Branch_Id` | `TenantId, BranchId, CameraId` |
| `devices.SecurityIncidents` | `UQ_SecurityIncidents_Tenant_Id` | `TenantId, SecurityIncidentId` |
| `files.FileAssets` | `UQ_FileAssets_Tenant_Id` | `TenantId, FileAssetId` |
| `catalog.BookWorkAuthors` | `UQ_BookWorkAuthors_Work_Order` | `BookWorkId, AuthorOrder` |
| `shop.Storefronts` | `UQ_Storefronts_Tenant_Name` | `TenantId, Name` |
| `shop.ProductListings` | `UQ_ProductListings_Tenant_Storefront_Currency` | `TenantId, StorefrontId, ProductListingId, CurrencyCode` |
| `shop.Carts` | `UQ_Carts_Tenant_Storefront_Currency` | `TenantId, StorefrontId, CartId, CurrencyCode` |
| `shop.Orders` | `UQ_Orders_Tenant_Storefront_Currency` | `TenantId, StorefrontId, OrderId, CurrencyCode` |
| `shop.CartItems` | `UQ_CartItems_OneListingPerCart` | `TenantId, CartId, ProductListingId` |
| `finance.Invoices` | `UQ_Invoices_Tenant_Id_Currency` | `TenantId, InvoiceId, CurrencyCode` |
| `finance.Payments` | `UQ_Payments_Tenant_Id_Currency` | `TenantId, PaymentId, CurrencyCode` |
| `shop.Orders` | `UQ_Orders_Tenant_Order_FulfillmentMethod` | `TenantId, OrderId, FulfillmentMethod` |

## CHECK constraints

| Table | Constraint | Columns | Definition |
|---|---|---|---|
| `platform.Tenants` | `CK_Tenants_Status` | `Status` | `Status IN (1,2,3,4)` |
| `platform.TenantSubscriptions` | `CK_TenantSubs_Dates` | `StartsAtUtc, EndsAtUtc` | `EndsAtUtc IS NULL OR EndsAtUtc > StartsAtUtc` |
| `organization.Branches` | `CK_Branches_Lat` | `Latitude` | `Latitude IS NULL OR Latitude BETWEEN -90 AND 90` |
| `organization.Branches` | `CK_Branches_Lon` | `Longitude` | `Longitude IS NULL OR Longitude BETWEEN -180 AND 180` |
| `organization.BranchServices` | `CK_BranchServices_Json` | `ConfigurationJson` | `ConfigurationJson IS NULL OR ISJSON(ConfigurationJson)=1` |
| `security.UserRoleAssignments` | `CK_UserRoleAssignments_Expiry` | `AssignedAtUtc, ExpiresAtUtc` | `ExpiresAtUtc IS NULL OR ExpiresAtUtc > AssignedAtUtc` |
| `staff.EmployeeBranchAssignments` | `CK_EmployeeBranch_Dates` | `StartsOn, EndsOn` | `EndsOn IS NULL OR EndsOn >= StartsOn` |
| `catalog.BookEditions` | `CK_BookEditions_PageCount` | `PageCount` | `PageCount IS NULL OR PageCount > 0` |
| `membership.MembershipPlans` | `CK_MembershipPlans_Duration` | `DurationDays` | `DurationDays > 0` |
| `membership.MembershipPlans` | `CK_MembershipPlans_Price` | `Price` | `Price >= 0` |
| `membership.CustomerMemberships` | `CK_CustomerMemberships_Dates` | `StartsAtUtc, EndsAtUtc` | `EndsAtUtc > StartsAtUtc` |
| `circulation.BorrowingRules` | `CK_BorrowingRules_Values` | `MaxActiveLoans, LoanDurationDays, MaxRenewals, FinePerDay` | `MaxActiveLoans >= 0 AND LoanDurationDays > 0 AND MaxRenewals >= 0 AND FinePerDay >= 0` |
| `circulation.Loans` | `CK_Loans_Dates` | `CheckedOutAtUtc, DueAtUtc, ReturnedAtUtc` | `DueAtUtc > CheckedOutAtUtc AND (ReturnedAtUtc IS NULL OR ReturnedAtUtc >= CheckedOutAtUtc)` |
| `inventory.StockBalances` | `CK_StockBalances_Qty` | `QuantityOnHand, QuantityReserved` | `QuantityOnHand >= 0 AND QuantityReserved >= 0 AND QuantityReserved <= QuantityOnHand` |
| `inventory.StockMovements` | `CK_StockMovements_Qty` | `Quantity` | `Quantity > 0` |
| `shop.ProductListings` | `CK_ProductListings_Price` | `Price` | `Price >= 0` |
| `shop.CartItems` | `CK_CartItems_Values` | `Quantity, UnitPrice` | `Quantity > 0 AND UnitPrice >= 0` |
| `shop.Orders` | `CK_Orders_Totals` | `Subtotal, DiscountTotal, ShippingTotal, GrandTotal` | `Subtotal >= 0 AND DiscountTotal >= 0 AND ShippingTotal >= 0 AND GrandTotal >= 0` |
| `shop.OrderItems` | `CK_OrderItems_Values` | `Quantity, UnitPrice, LineTotal` | `Quantity > 0 AND UnitPrice >= 0 AND LineTotal >= 0` |
| `finance.Invoices` | `CK_Invoices_Amounts` | `Subtotal, TaxTotal, TotalAmount` | `Subtotal >= 0 AND TaxTotal >= 0 AND TotalAmount >= 0` |
| `finance.Payments` | `CK_Payments_Amount` | `Amount` | `Amount > 0` |
| `finance.Refunds` | `CK_Refunds_Amount` | `Amount` | `Amount > 0` |
| `finance.Expenses` | `CK_Expenses_Amount` | `Amount` | `Amount >= 0` |
| `finance.PayrollPeriods` | `CK_PayrollPeriods_Dates` | `PeriodStart, PeriodEnd` | `PeriodEnd >= PeriodStart` |
| `finance.EmployeeSalaryRecords` | `CK_EmployeeSalary_Values` | `EffectiveFrom, EffectiveTo, BaseSalary` | `BaseSalary >= 0 AND (EffectiveTo IS NULL OR EffectiveTo >= EffectiveFrom)` |
| `finance.Payslips` | `CK_Payslips_Amounts` | `GrossPay, Deductions, NetPay` | `GrossPay >= 0 AND Deductions >= 0 AND NetPay >= 0` |
| `notifications.UserNotifications` | `CK_UserNotifications_Json` | `PayloadJson` | `PayloadJson IS NULL OR ISJSON(PayloadJson)=1` |
| `files.FileAssets` | `CK_FileAssets_Size` | `SizeBytes` | `SizeBytes >= 0` |
| `devices.DeviceCommands` | `CK_DeviceCommands_Params` | `ParametersJson` | `ParametersJson IS NULL OR ISJSON(ParametersJson)=1` |
| `devices.DeviceCommands` | `CK_DeviceCommands_Result` | `ResultJson` | `ResultJson IS NULL OR ISJSON(ResultJson)=1` |
| `devices.SecurityIncidents` | `CK_SecurityIncidents_Confidence` | `Confidence` | `Confidence IS NULL OR Confidence BETWEEN 0 AND 100` |
| `devices.VideoEvidenceClips` | `CK_VideoEvidence_Duration` | `ClipStartUtc, ClipEndUtc` | `ClipEndUtc > ClipStartUtc` |
| `facilities.Resources` | `CK_Resources_Capacity` | `Capacity` | `Capacity IS NULL OR Capacity > 0` |
| `facilities.ResourceReservations` | `CK_ResourceReservations_Dates` | `StartsAtUtc, EndsAtUtc` | `EndsAtUtc > StartsAtUtc` |
| `audit.ActivityEvents` | `CK_ActivityEvents_Json` | `DetailsJson` | `DetailsJson IS NULL OR ISJSON(DetailsJson)=1` |
| `organization.Branches` | `CK_Branches_Location_Pair` | `Latitude, Longitude` | `(Latitude IS NULL AND Longitude IS NULL)             OR             (Latitude IS NOT NULL AND Longitude IS NOT NULL)` |
| `crm.CustomerProfiles` | `CK_CustomerProfiles_Gender` | `Gender` | `Gender IN (0, 1, 2, 3)` |
| `catalog.BookWorkAuthors` | `CK_BookWorkAuthors_AuthorOrder` | `AuthorOrder` | `AuthorOrder > 0` |
| `catalog.BookEditions` | `CK_BookEditions_ISBN13_Format` | `ISBN13` | `ISBN13 IS NULL                 OR (LEN(RTRIM(ISBN13)) = 13 AND RTRIM(ISBN13) NOT LIKE '%[^0-9]%')` |
| `catalog.Categories` | `CK_Categories_NoDirectSelfParent` | `CategoryId, ParentCategoryId` | `ParentCategoryId IS NULL OR ParentCategoryId <> CategoryId` |
| `circulation.BookCopies` | `CK_BookCopies_AcquisitionCost_NonNegative` | `AcquisitionCost` | `AcquisitionCost IS NULL OR AcquisitionCost >= 0` |
| `circulation.BookReservations` | `CK_BookReservations_QueuePosition_Positive` | `QueuePosition` | `QueuePosition IS NULL OR QueuePosition > 0` |
| `circulation.BookReservations` | `CK_BookReservations_ExpiryAfterRequest` | `RequestedAtUtc, ExpiresAtUtc` | `ExpiresAtUtc IS NULL OR ExpiresAtUtc > RequestedAtUtc` |
| `inventory.Products` | `CK_Products_UnitOfMeasure_NotBlank` | `UnitOfMeasure` | `LEN(LTRIM(RTRIM(UnitOfMeasure))) > 0` |
| `inventory.StockMovements` | `CK_StockMovements_ReferencePair` | `ReferenceType, ReferenceId` | `(ReferenceType IS NULL AND ReferenceId IS NULL) OR (ReferenceType IS NOT NULL AND LEN(LTRIM(RTRIM(ReferenceType))) > 0 AND ReferenceId IS NOT NULL AND LEN(LTRIM(RTRIM(ReferenceId))) > 0)` |
| `shop.Carts` | `CK_Carts_ExpiryAfterCreation` | `CreatedAtUtc, ExpiresAtUtc` | `ExpiresAtUtc IS NULL OR ExpiresAtUtc > CreatedAtUtc` |
| `shop.OrderFulfillments` | `CK_OrderFulfillments_CompletedAfterDispatch` | `DispatchedAtUtc, CompletedAtUtc` | `CompletedAtUtc IS NULL OR DispatchedAtUtc IS NULL OR CompletedAtUtc >= DispatchedAtUtc` |
| `shop.OrderItems` | `CK_OrderItems_LineTotal` | `Quantity, UnitPrice, LineTotal` | `LineTotal = CONVERT(decimal(19,4), Quantity * UnitPrice)` |
| `finance.Invoices` | `CK_Invoices_DueAfterIssue` | `IssuedAtUtc, DueAtUtc` | `DueAtUtc IS NULL OR DueAtUtc >= IssuedAtUtc` |
| `finance.Invoices` | `CK_Invoices_SourcePair` | `SourceModule, SourceReference` | `(SourceModule IS NULL AND SourceReference IS NULL)             OR (SourceModule IS NOT NULL AND SourceReference IS NOT NULL)` |
| `finance.Invoices` | `CK_Invoices_Total_Reconciles` | `Subtotal, TaxTotal, TotalAmount` | `TotalAmount = Subtotal + TaxTotal` |
| `finance.PaymentAttempts` | `CK_PaymentAttempts_Number_Positive` | `AttemptNumber` | `AttemptNumber > 0` |
| `finance.PaymentAttempts` | `CK_PaymentAttempts_ResponseAfterRequest` | `RequestedAtUtc, RespondedAtUtc` | `RespondedAtUtc IS NULL OR RespondedAtUtc >= RequestedAtUtc` |
| `finance.Refunds` | `CK_Refunds_ProcessedAfterRequest` | `RequestedAtUtc, ProcessedAtUtc` | `ProcessedAtUtc IS NULL OR ProcessedAtUtc >= RequestedAtUtc` |
| `finance.Payslips` | `CK_Payslips_NetPay_Reconciles` | `GrossPay, Deductions, NetPay` | `Deductions <= GrossPay AND NetPay = GrossPay - Deductions` |
| `messaging.ConversationParticipants` | `CK_ConversationParticipants_LeftAfterJoin` | `JoinedAtUtc, LeftAtUtc` | `LeftAtUtc IS NULL OR LeftAtUtc >= JoinedAtUtc` |
| `messaging.ConversationParticipants` | `CK_ConversationParticipants_LastReadAfterJoin` | `JoinedAtUtc, LastReadAtUtc` | `LastReadAtUtc IS NULL OR LastReadAtUtc >= JoinedAtUtc` |
| `messaging.Messages` | `CK_Messages_LifecycleChronology` | `SentAtUtc, EditedAtUtc, DeletedAtUtc` | `(EditedAtUtc IS NULL OR EditedAtUtc >= SentAtUtc)                 AND (DeletedAtUtc IS NULL OR DeletedAtUtc >= SentAtUtc)                 AND (EditedAtUtc IS NULL OR DeletedAtUtc IS NULL OR EditedAtUtc <= DeletedAtUtc)` |
| `notifications.UserNotifications` | `CK_UserNotifications_ReadAfterCreated` | `CreatedAtUtc, ReadAtUtc` | `ReadAtUtc IS NULL OR ReadAtUtc >= CreatedAtUtc` |
| `notifications.UserNotifications` | `CK_UserNotifications_RequiredText` | `NotificationType, Title` | `LEN(LTRIM(RTRIM(NotificationType))) > 0 AND LEN(LTRIM(RTRIM(Title))) > 0` |
| `facilities.Resources` | `CK_Resources_RequiredText` | `ResourceType, ResourceCode, Name` | `LEN(LTRIM(RTRIM(ResourceType))) > 0                 AND LEN(LTRIM(RTRIM(ResourceCode))) > 0                 AND LEN(LTRIM(RTRIM(Name))) > 0` |
| `devices.Devices` | `CK_Devices_RequiredText` | `DeviceCode, Name, DeviceType` | `LEN(LTRIM(RTRIM(DeviceCode))) > 0                 AND LEN(LTRIM(RTRIM(Name))) > 0                 AND LEN(LTRIM(RTRIM(DeviceType))) > 0` |
| `devices.Devices` | `CK_Devices_LastSeenAfterInstalled` | `InstalledAtUtc, LastSeenAtUtc` | `InstalledAtUtc IS NULL OR LastSeenAtUtc IS NULL OR LastSeenAtUtc >= InstalledAtUtc` |
| `devices.DeviceCommands` | `CK_DeviceCommands_CompletedAfterRequested` | `RequestedAtUtc, CompletedAtUtc` | `CompletedAtUtc IS NULL OR CompletedAtUtc >= RequestedAtUtc` |
| `devices.SecurityIncidents` | `CK_SecurityIncidents_ReviewAfterDetected` | `DetectedAtUtc, ReviewedAtUtc` | `ReviewedAtUtc IS NULL OR ReviewedAtUtc >= DetectedAtUtc` |
| `devices.SecurityIncidents` | `CK_SecurityIncidents_ReviewPair` | `ReviewedByUserId, ReviewedAtUtc` | `(ReviewedByUserId IS NULL AND ReviewedAtUtc IS NULL)                 OR (ReviewedByUserId IS NOT NULL AND ReviewedAtUtc IS NOT NULL)` |
| `devices.VideoEvidenceClips` | `CK_VideoEvidence_RetainAfterClip` | `ClipEndUtc, RetainUntilUtc` | `RetainUntilUtc IS NULL OR RetainUntilUtc >= ClipEndUtc` |
| `files.FileAssets` | `CK_FileAssets_RequiredMetadata` | `StorageProvider, StorageKey, OriginalFileName, ContentType` | `LEN(LTRIM(RTRIM(StorageProvider))) > 0                 AND LEN(LTRIM(RTRIM(StorageKey))) > 0                 AND LEN(LTRIM(RTRIM(OriginalFileName))) > 0                 AND LEN(LTRIM(RTRIM(ContentType))) > 0` |
| `files.FileAssets` | `CK_FileAssets_Sha256_Format` | `Sha256Hash` | `Sha256Hash IS NULL                 OR (LEN(RTRIM(Sha256Hash)) = 64 AND Sha256Hash NOT LIKE ''%[^0-9A-Fa-f]%'')` |
| `audit.ActivityEvents` | `CK_ActivityEvents_EventType_NotBlank` | `EventType` | `LEN(LTRIM(RTRIM(REPLACE(REPLACE(REPLACE(EventType, CHAR(9), N'' ''), CHAR(10), N'' ''), CHAR(13), N'' '')))) > 0` |
| `audit.ActivityEvents` | `CK_ActivityEvents_EntityLocator_Consistent` | `EntitySchema, EntityName, EntityKey` | `(EntitySchema IS NULL AND EntityName IS NULL AND EntityKey IS NULL)             OR             (                 EntitySchema IS NOT NULL                 AND LEN(LTRIM(RTRIM(REPLACE(REPLACE(REPLACE(EntitySchema, CHAR(9), N'' ''), CHAR(10), N'' ''), CHAR(13), N'' '')))) > 0                 AND EntityName IS NOT NULL                 AND LEN(LTRIM(RTRIM(REPLACE(REPLACE(REPLACE(EntityName, CHAR(9), N'' ''), CHAR(10), N'' ''), CHAR(13), N'' '')))) > 0                 AND (EntityKey IS NULL OR LEN(LTRIM(RTRIM(REPLACE(REPLACE(REPLACE(EntityKey, CHAR(9), N'' ''), CHAR(10), N'' ''), CHAR(13), N'' '')))) > 0)             )` |
| `platform.TenantSubscriptions` | `CK_Code_TenantSubscriptions_Status` | `Status` | `Status IN (1, 2, 3, 4, 5, 6, 7)` |
| `staff.EmployeeProfiles` | `CK_Code_EmployeeProfiles_EmploymentStatus` | `EmploymentStatus` | `EmploymentStatus IN (1, 2, 3, 4)` |
| `crm.CustomerProfiles` | `CK_Code_CustomerProfiles_Status` | `Status` | `Status IN (1, 2, 3, 4)` |
| `crm.CustomerContacts` | `CK_Code_CustomerContacts_ContactType` | `ContactType` | `ContactType IN (1, 2, 3, 4)` |
| `crm.CustomerInteractions` | `CK_Code_CustomerInteractions_InteractionType` | `InteractionType` | `InteractionType IN (1, 2, 3, 4, 5)` |
| `crm.ServiceRequests` | `CK_Code_ServiceRequests_Priority` | `Priority` | `Priority IN (1, 2, 3, 4)` |
| `crm.ServiceRequests` | `CK_Code_ServiceRequests_Status` | `Status` | `Status IN (1, 2, 3, 4, 5, 6)` |
| `circulation.BookCopies` | `CK_Code_BookCopies_ConditionStatus` | `ConditionStatus` | `ConditionStatus IN (1, 2, 3, 4, 5)` |
| `circulation.BookCopies` | `CK_Code_BookCopies_CirculationStatus` | `CirculationStatus` | `CirculationStatus IN (1, 2, 3, 4, 5, 6)` |
| `membership.CustomerMemberships` | `CK_Code_CustomerMemberships_Status` | `Status` | `Status IN (1, 2, 4, 5)` |
| `circulation.Loans` | `CK_Code_Loans_LoanStatus` | `LoanStatus` | `LoanStatus IN (1, 2, 3, 4)` |
| `circulation.BookReservations` | `CK_Code_BookReservations_Status` | `Status` | `Status IN (1, 2, 3, 4, 5)` |
| `inventory.Products` | `CK_Code_Products_ProductType` | `ProductType` | `ProductType IN (1, 2)` |
| `inventory.StockMovements` | `CK_Code_StockMovements_MovementType` | `MovementType` | `MovementType IN (1, 2, 3, 4, 5, 6, 7, 8, 9, 10)` |
| `shop.Carts` | `CK_Code_Carts_Status` | `Status` | `Status IN (1, 2, 3, 4)` |
| `shop.Orders` | `CK_Code_Orders_FulfillmentMethod` | `FulfillmentMethod` | `FulfillmentMethod IN (1, 2)` |
| `shop.Orders` | `CK_Code_Orders_OrderStatus` | `OrderStatus` | `OrderStatus IN (1, 2, 3, 4, 5, 6, 7)` |
| `shop.OrderFulfillments` | `CK_Code_OrderFulfillments_FulfillmentType` | `FulfillmentType` | `FulfillmentType IN (1, 2)` |
| `shop.OrderFulfillments` | `CK_Code_OrderFulfillments_Status` | `Status` | `Status IN (1, 2, 3, 4, 5, 6, 7)` |
| `finance.Invoices` | `CK_Code_Invoices_InvoiceType` | `InvoiceType` | `InvoiceType IN (1, 2, 3, 4)` |
| `finance.Invoices` | `CK_Code_Invoices_Status` | `Status` | `Status IN (1, 2, 3, 4, 6)` |
| `finance.Payments` | `CK_Code_Payments_PaymentMethod` | `PaymentMethod` | `PaymentMethod IN (1, 2, 3, 4, 5)` |
| `finance.Payments` | `CK_Code_Payments_PaymentStatus` | `PaymentStatus` | `PaymentStatus IN (1, 2, 3, 4, 5)` |
| `finance.PaymentAttempts` | `CK_Code_PaymentAttempts_Status` | `Status` | `Status IN (1, 2, 3, 4, 5)` |
| `finance.Refunds` | `CK_Code_Refunds_Status` | `Status` | `Status IN (1, 2, 3, 4, 5)` |
| `finance.PayrollPeriods` | `CK_Code_PayrollPeriods_Status` | `Status` | `Status IN (1, 2, 3, 4, 5)` |
| `finance.Payslips` | `CK_Code_Payslips_Status` | `Status` | `Status IN (1, 2, 3, 4)` |
| `messaging.Conversations` | `CK_Code_Conversations_ConversationType` | `ConversationType` | `ConversationType IN (1, 2, 3)` |
| `messaging.Messages` | `CK_Code_Messages_MessageType` | `MessageType` | `MessageType IN (1, 4)` |
| `files.FileAssets` | `CK_Code_FileAssets_Classification` | `Classification` | `Classification IN (1, 2, 3, 4)` |
| `devices.Devices` | `CK_Code_Devices_Status` | `Status` | `Status IN (1, 2, 3, 4, 5)` |
| `devices.DeviceCommands` | `CK_Code_DeviceCommands_Status` | `Status` | `Status IN (1, 2, 3, 4, 5, 6)` |
| `devices.SecurityIncidents` | `CK_Code_SecurityIncidents_DetectionSource` | `DetectionSource` | `DetectionSource IN (1, 2)` |
| `devices.SecurityIncidents` | `CK_Code_SecurityIncidents_Status` | `Status` | `Status IN (1, 2, 3, 4, 5)` |
| `facilities.ResourceReservations` | `CK_Code_ResourceReservations_Status` | `Status` | `Status IN (1, 2, 3, 4, 5, 6)` |
| `inventory.Products` | `CK_Products_ProductType_BookEdition` | `ProductType, BookEditionId` | `(ProductType = 1 AND BookEditionId IS NULL) OR (ProductType = 2 AND BookEditionId IS NOT NULL)` |
| `finance.Payslips` | `CK_Payslips_PaidAt_RequiredForPaid` | `Status, PaidAtUtc` | `Status <> 3 OR PaidAtUtc IS NOT NULL` |
| `shop.OrderFulfillments` | `CK_OrderFulfillments_Status_CompatibleWithType` | `FulfillmentType, Status` | `(FulfillmentType = 1 AND Status IN (1, 2, 3, 5, 6, 7)) OR (FulfillmentType = 2 AND Status IN (1, 2, 4, 5, 6, 7))` |

## Foreign keys

| Constraint | Dependent columns | Principal table | Principal columns |
|---|---|---|---|
| `FK_TenantSubs_Tenant` | `TenantId` | `platform.Tenants` | `TenantId` |
| `FK_TenantSubs_Plan` | `PlatformPlanId` | `platform.PlatformPlans` | `PlatformPlanId` |
| `FK_Branches_Tenant` | `TenantId` | `platform.Tenants` | `TenantId` |
| `FK_TenantSettings_Tenant` | `TenantId` | `platform.Tenants` | `TenantId` |
| `FK_BranchServices_Branch` | `TenantId, BranchId` | `organization.Branches` | `TenantId, BranchId` |
| `FK_RolePermissions_Role` | `RoleId` | `security.Roles` | `RoleId` |
| `FK_RolePermissions_Permission` | `PermissionId` | `security.Permissions` | `PermissionId` |
| `FK_UserTenantAccess_User` | `UserId` | `identity.Users` | `UserId` |
| `FK_UserTenantAccess_Tenant` | `TenantId` | `platform.Tenants` | `TenantId` |
| `FK_UserRoleAssignments_Tenant` | `TenantId` | `platform.Tenants` | `TenantId` |
| `FK_UserRoleAssignments_Branch` | `TenantId, BranchId` | `organization.Branches` | `TenantId, BranchId` |
| `FK_UserRoleAssignments_Role` | `RoleId` | `security.Roles` | `RoleId` |
| `FK_EmployeeProfiles_Tenant` | `TenantId` | `platform.Tenants` | `TenantId` |
| `FK_EmployeeBranch_Employee` | `TenantId, EmployeeProfileId` | `staff.EmployeeProfiles` | `TenantId, EmployeeProfileId` |
| `FK_EmployeeBranch_Branch` | `TenantId, BranchId` | `organization.Branches` | `TenantId, BranchId` |
| `FK_CustomerProfiles_Tenant` | `TenantId` | `platform.Tenants` | `TenantId` |
| `FK_CustomerContacts_Customer` | `TenantId, CustomerProfileId` | `crm.CustomerProfiles` | `TenantId, CustomerProfileId` |
| `FK_CustomerAddresses_Customer` | `TenantId, CustomerProfileId` | `crm.CustomerProfiles` | `TenantId, CustomerProfileId` |
| `FK_CustomerTags_Tenant` | `TenantId` | `platform.Tenants` | `TenantId` |
| `FK_CustomerInteractions_Customer` | `TenantId, CustomerProfileId` | `crm.CustomerProfiles` | `TenantId, CustomerProfileId` |
| `FK_CustomerInteractions_Branch` | `TenantId, BranchId` | `organization.Branches` | `TenantId, BranchId` |
| `FK_ServiceRequests_Customer` | `TenantId, CustomerProfileId` | `crm.CustomerProfiles` | `TenantId, CustomerProfileId` |
| `FK_ServiceRequests_Branch` | `TenantId, BranchId` | `organization.Branches` | `TenantId, BranchId` |
| `FK_BookWorkAuthors_Work` | `BookWorkId` | `catalog.BookWorks` | `BookWorkId` |
| `FK_BookWorkAuthors_Author` | `AuthorId` | `catalog.Authors` | `AuthorId` |
| `FK_BookEditions_Work` | `BookWorkId` | `catalog.BookWorks` | `BookWorkId` |
| `FK_BookEditions_Publisher` | `PublisherId` | `catalog.Publishers` | `PublisherId` |
| `FK_Categories_Parent` | `ParentCategoryId` | `catalog.Categories` | `CategoryId` |
| `FK_BookEditionCategories_Edition` | `BookEditionId` | `catalog.BookEditions` | `BookEditionId` |
| `FK_BookEditionCategories_Category` | `CategoryId` | `catalog.Categories` | `CategoryId` |
| `FK_BookCopies_Branch` | `TenantId, BranchId` | `organization.Branches` | `TenantId, BranchId` |
| `FK_BookCopies_Edition` | `BookEditionId` | `catalog.BookEditions` | `BookEditionId` |
| `FK_MembershipPlans_Tenant` | `TenantId` | `platform.Tenants` | `TenantId` |
| `FK_CustomerMemberships_Customer` | `TenantId, CustomerProfileId` | `crm.CustomerProfiles` | `TenantId, CustomerProfileId` |
| `FK_CustomerMemberships_Plan` | `TenantId, MembershipPlanId` | `membership.MembershipPlans` | `TenantId, MembershipPlanId` |
| `FK_BorrowingRules_Tenant` | `TenantId` | `platform.Tenants` | `TenantId` |
| `FK_BorrowingRules_Plan` | `TenantId, MembershipPlanId` | `membership.MembershipPlans` | `TenantId, MembershipPlanId` |
| `FK_Loans_Copy` | `TenantId, BookCopyId` | `circulation.BookCopies` | `TenantId, BookCopyId` |
| `FK_Loans_Customer` | `TenantId, CustomerProfileId` | `crm.CustomerProfiles` | `TenantId, CustomerProfileId` |
| `FK_Loans_Branch` | `TenantId, BranchId` | `organization.Branches` | `TenantId, BranchId` |
| `FK_Loans_ReturnBranch` | `TenantId, ReturnedToBranchId` | `organization.Branches` | `TenantId, BranchId` |
| `FK_BookReservations_Customer` | `TenantId, CustomerProfileId` | `crm.CustomerProfiles` | `TenantId, CustomerProfileId` |
| `FK_BookReservations_Edition` | `BookEditionId` | `catalog.BookEditions` | `BookEditionId` |
| `FK_BookReservations_Branch` | `TenantId, PickupBranchId` | `organization.Branches` | `TenantId, BranchId` |
| `FK_Products_Tenant` | `TenantId` | `platform.Tenants` | `TenantId` |
| `FK_Warehouses_Branch` | `TenantId, BranchId` | `organization.Branches` | `TenantId, BranchId` |
| `FK_StockBalances_Warehouse` | `TenantId, WarehouseId` | `inventory.Warehouses` | `TenantId, WarehouseId` |
| `FK_StockBalances_Product` | `TenantId, ProductId` | `inventory.Products` | `TenantId, ProductId` |
| `FK_StockMovements_Warehouse` | `TenantId, WarehouseId` | `inventory.Warehouses` | `TenantId, WarehouseId` |
| `FK_StockMovements_Product` | `TenantId, ProductId` | `inventory.Products` | `TenantId, ProductId` |
| `FK_Suppliers_Tenant` | `TenantId` | `platform.Tenants` | `TenantId` |
| `FK_Storefronts_Tenant` | `TenantId` | `platform.Tenants` | `TenantId` |
| `FK_ProductListings_Storefront` | `TenantId, StorefrontId` | `shop.Storefronts` | `TenantId, StorefrontId` |
| `FK_Carts_Customer` | `TenantId, CustomerProfileId` | `crm.CustomerProfiles` | `TenantId, CustomerProfileId` |
| `FK_Orders_Customer` | `TenantId, CustomerProfileId` | `crm.CustomerProfiles` | `TenantId, CustomerProfileId` |
| `FK_Orders_Branch` | `TenantId, BranchId` | `organization.Branches` | `TenantId, BranchId` |
| `FK_Invoices_Tenant` | `TenantId` | `platform.Tenants` | `TenantId` |
| `FK_Invoices_Customer` | `TenantId, CustomerProfileId` | `crm.CustomerProfiles` | `TenantId, CustomerProfileId` |
| `FK_Payments_Tenant` | `TenantId` | `platform.Tenants` | `TenantId` |
| `FK_PaymentAttempts_Payment` | `PaymentId` | `finance.Payments` | `PaymentId` |
| `FK_Refunds_Tenant` | `TenantId` | `platform.Tenants` | `TenantId` |
| `FK_Expenses_Tenant` | `TenantId` | `platform.Tenants` | `TenantId` |
| `FK_Expenses_Branch` | `TenantId, BranchId` | `organization.Branches` | `TenantId, BranchId` |
| `FK_PayrollPeriods_Tenant` | `TenantId` | `platform.Tenants` | `TenantId` |
| `FK_EmployeeSalary_Employee` | `TenantId, EmployeeProfileId` | `staff.EmployeeProfiles` | `TenantId, EmployeeProfileId` |
| `FK_Payslips_Employee` | `TenantId, EmployeeProfileId` | `staff.EmployeeProfiles` | `TenantId, EmployeeProfileId` |
| `FK_Conversations_Tenant` | `TenantId` | `platform.Tenants` | `TenantId` |
| `FK_Conversations_Branch` | `TenantId, BranchId` | `organization.Branches` | `TenantId, BranchId` |
| `FK_UserNotifications_Tenant` | `TenantId` | `platform.Tenants` | `TenantId` |
| `FK_FileAssets_Tenant` | `TenantId` | `platform.Tenants` | `TenantId` |
| `FK_FileAssets_Uploader` | `UploadedByUserId` | `identity.Users` | `UserId` |
| `FK_Devices_Branch` | `TenantId, BranchId` | `organization.Branches` | `TenantId, BranchId` |
| `FK_DeviceCommands_Device` | `TenantId, DeviceId` | `devices.Devices` | `TenantId, DeviceId` |
| `FK_SecurityIncidents_Branch` | `TenantId, BranchId` | `organization.Branches` | `TenantId, BranchId` |
| `FK_Resources_Branch` | `TenantId, BranchId` | `organization.Branches` | `TenantId, BranchId` |
| `FK_ResourceReservations_Resource` | `TenantId, ResourceId` | `facilities.Resources` | `TenantId, ResourceId` |
| `FK_ResourceReservations_Customer` | `TenantId, CustomerProfileId` | `crm.CustomerProfiles` | `TenantId, CustomerProfileId` |
| `FK_ActivityEvents_Tenant` | `TenantId` | `platform.Tenants` | `TenantId` |
| `FK_ActivityEvents_User` | `UserId` | `identity.Users` | `UserId` |
| `FK_Roles_Tenant` | `TenantId` | `platform.Tenants` | `TenantId` |
| `FK_UserRoleAssignments_TenantAccess` | `UserId, TenantId` | `security.UserTenantAccess` | `UserId, TenantId` |
| `FK_EmployeeProfiles_TenantAccess` | `UserId, TenantId` | `security.UserTenantAccess` | `UserId, TenantId` |
| `FK_CustomerProfiles_TenantAccess` | `UserId, TenantId` | `security.UserTenantAccess` | `UserId, TenantId` |
| `FK_Conversations_CreatorTenantAccess` | `CreatedByUserId, TenantId` | `security.UserTenantAccess` | `UserId, TenantId` |
| `FK_ConversationParticipants_ConversationTenant` | `TenantId, ConversationId` | `messaging.Conversations` | `TenantId, ConversationId` |
| `FK_ConversationParticipants_TenantAccess` | `UserId, TenantId` | `security.UserTenantAccess` | `UserId, TenantId` |
| `FK_Messages_ConversationParticipant` | `ConversationId, SenderUserId` | `messaging.ConversationParticipants` | `ConversationId, UserId` |
| `FK_UserNotifications_TenantAccess` | `UserId, TenantId` | `security.UserTenantAccess` | `UserId, TenantId` |
| `FK_StockMovements_TenantAccess` | `CreatedByUserId, TenantId` | `security.UserTenantAccess` | `UserId, TenantId` |
| `FK_DeviceCommands_TenantAccess` | `RequestedByUserId, TenantId` | `security.UserTenantAccess` | `UserId, TenantId` |
| `FK_SecurityIncidents_ReviewerTenantAccess` | `ReviewedByUserId, TenantId` | `security.UserTenantAccess` | `UserId, TenantId` |
| `FK_FileAssets_UploaderTenantAccess` | `UploadedByUserId, TenantId` | `security.UserTenantAccess` | `UserId, TenantId` |
| `FK_ActivityEvents_UserTenantAccess` | `UserId, TenantId` | `security.UserTenantAccess` | `UserId, TenantId` |
| `FK_CustomerTagAssignments_CustomerTenant` | `TenantId, CustomerProfileId` | `crm.CustomerProfiles` | `TenantId, CustomerProfileId` |
| `FK_CustomerTagAssignments_TagTenant` | `TenantId, CustomerTagId` | `crm.CustomerTags` | `TenantId, CustomerTagId` |
| `FK_CustomerInteractions_Employee` | `TenantId, EmployeeProfileId` | `staff.EmployeeProfiles` | `TenantId, EmployeeProfileId` |
| `FK_ServiceRequests_AssignedEmployee` | `TenantId, AssignedEmployeeProfileId` | `staff.EmployeeProfiles` | `TenantId, EmployeeProfileId` |
| `FK_BookEditions_CoverFile` | `CoverFileId` | `files.FileAssets` | `FileAssetId` |
| `FK_Loans_CheckedOutByEmployee` | `TenantId, CheckedOutByEmployeeId` | `staff.EmployeeProfiles` | `TenantId, EmployeeProfileId` |
| `FK_OrderItems_ListingTenant` | `TenantId, ProductListingId` | `shop.ProductListings` | `TenantId, ProductListingId` |
| `FK_OrderFulfillments_OrderTenant` | `TenantId, OrderId` | `shop.Orders` | `TenantId, OrderId` |
| `FK_OrderFulfillments_BranchTenant` | `TenantId, BranchId` | `organization.Branches` | `TenantId, BranchId` |
| `FK_Payslips_PeriodTenant` | `TenantId, PayrollPeriodId` | `finance.PayrollPeriods` | `TenantId, PayrollPeriodId` |
| `FK_Cameras_DeviceBranch` | `TenantId, DeviceId, BranchId` | `devices.Devices` | `TenantId, DeviceId, BranchId` |
| `FK_SecurityIncidents_CameraBranchTenant` | `TenantId, BranchId, CameraId` | `devices.Cameras` | `TenantId, BranchId, CameraId` |
| `FK_VideoEvidence_IncidentTenant` | `TenantId, SecurityIncidentId` | `devices.SecurityIncidents` | `TenantId, SecurityIncidentId` |
| `FK_VideoEvidence_FileTenant` | `TenantId, FileAssetId` | `files.FileAssets` | `TenantId, FileAssetId` |
| `FK_ProductListings_Product` | `TenantId, ProductId` | `inventory.Products` | `TenantId, ProductId` |
| `FK_Products_BookEdition` | `BookEditionId` | `catalog.BookEditions` | `BookEditionId` |
| `FK_Carts_StorefrontTenant` | `TenantId, StorefrontId` | `shop.Storefronts` | `TenantId, StorefrontId` |
| `FK_CartItems_CartStorefrontCurrency` | `TenantId, StorefrontId, CartId, CurrencyCode` | `shop.Carts` | `TenantId, StorefrontId, CartId, CurrencyCode` |
| `FK_CartItems_ListingStorefrontCurrency` | `TenantId, StorefrontId, ProductListingId, CurrencyCode` | `shop.ProductListings` | `TenantId, StorefrontId, ProductListingId, CurrencyCode` |
| `FK_Orders_StorefrontTenant` | `TenantId, StorefrontId` | `shop.Storefronts` | `TenantId, StorefrontId` |
| `FK_OrderItems_OrderStorefrontCurrency` | `TenantId, StorefrontId, OrderId, CurrencyCode` | `shop.Orders` | `TenantId, StorefrontId, OrderId, CurrencyCode` |
| `FK_Payments_InvoiceCurrency` | `TenantId, InvoiceId, CurrencyCode` | `finance.Invoices` | `TenantId, InvoiceId, CurrencyCode` |
| `FK_Refunds_PaymentCurrency` | `TenantId, PaymentId, CurrencyCode` | `finance.Payments` | `TenantId, PaymentId, CurrencyCode` |
| `FK_OrderFulfillments_Order_FulfillmentMethod` | `TenantId, OrderId, FulfillmentType` | `shop.Orders` | `TenantId, OrderId, FulfillmentMethod` |

## Standalone indexes

| Table | Index | Unique | Key columns | Filter | Included columns |
|---|---|---:|---|---|---|
| `identity.Users` | `UX_Users_Email_NotNull` | Yes | `Email` | `Email IS NOT NULL` | `` |
| `identity.Users` | `UX_Users_Phone_NotNull` | Yes | `PhoneNumber` | `PhoneNumber IS NOT NULL` | `` |
| `catalog.BookEditions` | `UX_BookEditions_ISBN13` | Yes | `ISBN13` | `ISBN13 IS NOT NULL` | `` |
| `messaging.Messages` | `IX_Messages_Conversation_Sent` | No | `ConversationId, SentAtUtc DESC, MessageId DESC` | `` | `` |
| `organization.Branches` | `IX_Branches_Tenant_Active` | No | `TenantId, IsActive` | `` | `` |
| `crm.CustomerProfiles` | `IX_Customers_Tenant_Name` | No | `TenantId, LastName, FirstName` | `IsDeleted = 0` | `` |
| `circulation.BookCopies` | `IX_BookCopies_Branch_Status` | No | `TenantId, BranchId, CirculationStatus` | `IsDeleted = 0` | `` |
| `circulation.Loans` | `IX_Loans_Tenant_Customer_Due` | No | `TenantId, CustomerProfileId, DueAtUtc` | `` | `L, o, a, n, S, t, a, t, u, s, ,,  , R, e, t, u, r, n, e, d, A, t, U, t, c` |
| `shop.Orders` | `IX_Orders_Tenant_Created` | No | `TenantId, CreatedAtUtc DESC` | `` | `` |
| `finance.Payments` | `IX_Payments_Tenant_Created` | No | `TenantId, CreatedAtUtc DESC` | `` | `` |
| `devices.SecurityIncidents` | `IX_Incidents_Tenant_Detected` | No | `TenantId, DetectedAtUtc DESC` | `` | `` |
| `audit.ActivityEvents` | `IX_Audit_Tenant_Occurred` | No | `TenantId, OccurredAtUtc DESC` | `` | `` |
| `crm.CustomerProfiles` | `UX_CustomerProfiles_Tenant_NationalIN` | Yes | `TenantId, NationalIN` | `NationalIN IS NOT NULL` | `` |
| `crm.CustomerContacts` | `UX_CustomerContacts_OnePrimaryPerType` | Yes | `TenantId, CustomerProfileId, ContactType` | `IsPrimary = 1` | `` |
| `crm.CustomerAddresses` | `UX_CustomerAddresses_OneDefaultPerCustomer` | Yes | `TenantId, CustomerProfileId` | `IsDefault = 1` | `` |
| `circulation.BorrowingRules` | `UX_BorrowingRules_OneActiveRulePerPlan` | Yes | `TenantId, MembershipPlanId` | `IsActive = 1 AND MembershipPlanId IS NOT NULL` | `` |
| `circulation.BorrowingRules` | `UX_BorrowingRules_OneActiveDefaultRulePerTenant` | Yes | `TenantId` | `IsActive = 1 AND MembershipPlanId IS NULL` | `` |
| `inventory.Products` | `UX_Products_Tenant_BookEdition` | Yes | `TenantId, BookEditionId` | `BookEditionId IS NOT NULL` | `` |
| `finance.Payments` | `UX_Payments_ProviderTransaction` | Yes | `TenantId, ProviderCode, ProviderTransactionId` | `ProviderCode IS NOT NULL AND ProviderTransactionId IS NOT NULL` | `` |
| `messaging.ConversationParticipants` | `IX_ConversationParticipants_Tenant_User_Conversation` | No | `TenantId, UserId, ConversationId` | `` | `L, e, f, t, A, t, U, t, c, ,,  , L, a, s, t, R, e, a, d, A, t, U, t, c` |
| `notifications.UserNotifications` | `IX_Notifications_Tenant_User_Created` | No | `TenantId, UserId, CreatedAtUtc DESC` | `` | `R, e, a, d, A, t, U, t, c` |
| `facilities.ResourceReservations` | `IX_ResourceReservations_Tenant_Resource_Starts` | No | `TenantId, ResourceId, StartsAtUtc` | `` | `E, n, d, s, A, t, U, t, c, ,,  , S, t, a, t, u, s, ,,  , C, u, s, t, o, m, e, r, P, r, o, f, i, l, e, I, d` |
| `devices.DeviceCommands` | `IX_DeviceCommands_Tenant_Device_Requested` | No | `TenantId, DeviceId, RequestedAtUtc DESC` | `` | `C, o, m, m, a, n, d, C, o, d, e, ,,  , S, t, a, t, u, s, ,,  , C, o, m, p, l, e, t, e, d, A, t, U, t, c` |
| `devices.VideoEvidenceClips` | `IX_VideoEvidence_Tenant_Incident_ClipStart` | No | `TenantId, SecurityIncidentId, ClipStartUtc` | `` | `F, i, l, e, A, s, s, e, t, I, d, ,,  , C, l, i, p, E, n, d, U, t, c, ,,  , R, e, t, a, i, n, U, n, t, i, l, U, t, c, ,,  , L, e, g, a, l, H, o, l, d` |
