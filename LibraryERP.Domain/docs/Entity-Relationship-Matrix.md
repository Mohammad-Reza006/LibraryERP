# SQL Relationship Matrix — LibraryERP v0.4

Source: `LibraryERP_v0.4_Create_All_Tables_Phase8.sql`.
Active foreign keys parsed chronologically after all ALTER/DROP operations: **117**.

| FK constraint | Dependent entity | Dependent columns | Principal entity | Principal columns | Optional | Dependent navigation | Inverse navigation |
|---|---|---|---|---|---|---|---|
| `FK_ActivityEvents_Tenant` | `ActivityEvent` | `TenantId` | `Tenant` | `TenantId` | Yes | `Tenant` | `ActivityEvents` |
| `FK_ActivityEvents_User` | `ActivityEvent` | `UserId` | `User` | `UserId` | Yes | `User` | `ActivityEvents` |
| `FK_ActivityEvents_UserTenantAccess` | `ActivityEvent` | `UserId, TenantId` | `UserTenantAccess` | `UserId, TenantId` | Yes | `UserTenantAccess` | `ActivityEvents` |
| `FK_BookEditionCategories_Category` | `BookEditionCategory` | `CategoryId` | `Category` | `CategoryId` | No | `Category` | `BookEditionCategories` |
| `FK_BookEditionCategories_Edition` | `BookEditionCategory` | `BookEditionId` | `BookEdition` | `BookEditionId` | No | `BookEdition` | `BookEditionCategories` |
| `FK_BookEditions_CoverFile` | `BookEdition` | `CoverFileId` | `FileAsset` | `FileAssetId` | Yes | `CoverFile` | `BookEditions` |
| `FK_BookEditions_Publisher` | `BookEdition` | `PublisherId` | `Publisher` | `PublisherId` | Yes | `Publisher` | `BookEditions` |
| `FK_BookEditions_Work` | `BookEdition` | `BookWorkId` | `BookWork` | `BookWorkId` | No | `BookWork` | `BookEditions` |
| `FK_BookWorkAuthors_Author` | `BookWorkAuthor` | `AuthorId` | `Author` | `AuthorId` | No | `Author` | `BookWorkAuthors` |
| `FK_BookWorkAuthors_Work` | `BookWorkAuthor` | `BookWorkId` | `BookWork` | `BookWorkId` | No | `BookWork` | `BookWorkAuthors` |
| `FK_Categories_Parent` | `Category` | `ParentCategoryId` | `Category` | `CategoryId` | Yes | `ParentCategory` | `Categories` |
| `FK_BookCopies_Branch` | `BookCopy` | `TenantId, BranchId` | `Branch` | `TenantId, BranchId` | No | `Branch` | `BookCopies` |
| `FK_BookCopies_Edition` | `BookCopy` | `BookEditionId` | `BookEdition` | `BookEditionId` | No | `BookEdition` | `BookCopies` |
| `FK_BookReservations_Branch` | `BookReservation` | `TenantId, PickupBranchId` | `Branch` | `TenantId, BranchId` | No | `PickupBranch` | `BookReservations` |
| `FK_BookReservations_Customer` | `BookReservation` | `TenantId, CustomerProfileId` | `CustomerProfile` | `TenantId, CustomerProfileId` | No | `CustomerProfile` | `BookReservations` |
| `FK_BookReservations_Edition` | `BookReservation` | `BookEditionId` | `BookEdition` | `BookEditionId` | No | `BookEdition` | `BookReservations` |
| `FK_BorrowingRules_Plan` | `BorrowingRule` | `TenantId, MembershipPlanId` | `MembershipPlan` | `TenantId, MembershipPlanId` | Yes | `MembershipPlan` | `BorrowingRules` |
| `FK_BorrowingRules_Tenant` | `BorrowingRule` | `TenantId` | `Tenant` | `TenantId` | No | `Tenant` | `BorrowingRules` |
| `FK_Loans_Branch` | `Loan` | `TenantId, BranchId` | `Branch` | `TenantId, BranchId` | No | `Branch` | `LoansAsBranch` |
| `FK_Loans_CheckedOutByEmployee` | `Loan` | `TenantId, CheckedOutByEmployeeId` | `EmployeeProfile` | `TenantId, EmployeeProfileId` | Yes | `CheckedOutByEmployee` | `Loans` |
| `FK_Loans_Copy` | `Loan` | `TenantId, BookCopyId` | `BookCopy` | `TenantId, BookCopyId` | No | `BookCopy` | `Loans` |
| `FK_Loans_Customer` | `Loan` | `TenantId, CustomerProfileId` | `CustomerProfile` | `TenantId, CustomerProfileId` | No | `CustomerProfile` | `Loans` |
| `FK_Loans_ReturnBranch` | `Loan` | `TenantId, ReturnedToBranchId` | `Branch` | `TenantId, BranchId` | Yes | `ReturnedToBranch` | `LoansAsReturnedToBranch` |
| `FK_CustomerAddresses_Customer` | `CustomerAddress` | `TenantId, CustomerProfileId` | `CustomerProfile` | `TenantId, CustomerProfileId` | No | `CustomerProfile` | `CustomerAddresses` |
| `FK_CustomerContacts_Customer` | `CustomerContact` | `TenantId, CustomerProfileId` | `CustomerProfile` | `TenantId, CustomerProfileId` | No | `CustomerProfile` | `CustomerContacts` |
| `FK_CustomerInteractions_Branch` | `CustomerInteraction` | `TenantId, BranchId` | `Branch` | `TenantId, BranchId` | Yes | `Branch` | `CustomerInteractions` |
| `FK_CustomerInteractions_Customer` | `CustomerInteraction` | `TenantId, CustomerProfileId` | `CustomerProfile` | `TenantId, CustomerProfileId` | No | `CustomerProfile` | `CustomerInteractions` |
| `FK_CustomerInteractions_Employee` | `CustomerInteraction` | `TenantId, EmployeeProfileId` | `EmployeeProfile` | `TenantId, EmployeeProfileId` | Yes | `EmployeeProfile` | `CustomerInteractions` |
| `FK_CustomerProfiles_Tenant` | `CustomerProfile` | `TenantId` | `Tenant` | `TenantId` | No | `Tenant` | `CustomerProfiles` |
| `FK_CustomerProfiles_TenantAccess` | `CustomerProfile` | `UserId, TenantId` | `UserTenantAccess` | `UserId, TenantId` | Yes | `UserTenantAccess` | `CustomerProfiles` |
| `FK_CustomerTagAssignments_CustomerTenant` | `CustomerTagAssignment` | `TenantId, CustomerProfileId` | `CustomerProfile` | `TenantId, CustomerProfileId` | No | `CustomerProfile` | `CustomerTagAssignments` |
| `FK_CustomerTagAssignments_TagTenant` | `CustomerTagAssignment` | `TenantId, CustomerTagId` | `CustomerTag` | `TenantId, CustomerTagId` | No | `CustomerTag` | `CustomerTagAssignments` |
| `FK_CustomerTags_Tenant` | `CustomerTag` | `TenantId` | `Tenant` | `TenantId` | No | `Tenant` | `CustomerTags` |
| `FK_ServiceRequests_AssignedEmployee` | `ServiceRequest` | `TenantId, AssignedEmployeeProfileId` | `EmployeeProfile` | `TenantId, EmployeeProfileId` | Yes | `AssignedEmployeeProfile` | `ServiceRequests` |
| `FK_ServiceRequests_Branch` | `ServiceRequest` | `TenantId, BranchId` | `Branch` | `TenantId, BranchId` | Yes | `Branch` | `ServiceRequests` |
| `FK_ServiceRequests_Customer` | `ServiceRequest` | `TenantId, CustomerProfileId` | `CustomerProfile` | `TenantId, CustomerProfileId` | No | `CustomerProfile` | `ServiceRequests` |
| `FK_Cameras_DeviceBranch` | `Camera` | `TenantId, DeviceId, BranchId` | `Device` | `TenantId, DeviceId, BranchId` | No | `Device` | `Cameras` |
| `FK_DeviceCommands_Device` | `DeviceCommand` | `TenantId, DeviceId` | `Device` | `TenantId, DeviceId` | No | `Device` | `DeviceCommands` |
| `FK_DeviceCommands_TenantAccess` | `DeviceCommand` | `RequestedByUserId, TenantId` | `UserTenantAccess` | `UserId, TenantId` | No | `RequesterTenantAccess` | `DeviceCommands` |
| `FK_Devices_Branch` | `Device` | `TenantId, BranchId` | `Branch` | `TenantId, BranchId` | No | `Branch` | `Devices` |
| `FK_SecurityIncidents_Branch` | `SecurityIncident` | `TenantId, BranchId` | `Branch` | `TenantId, BranchId` | No | `Branch` | `SecurityIncidents` |
| `FK_SecurityIncidents_CameraBranchTenant` | `SecurityIncident` | `TenantId, BranchId, CameraId` | `Camera` | `TenantId, BranchId, CameraId` | Yes | `Camera` | `SecurityIncidents` |
| `FK_SecurityIncidents_ReviewerTenantAccess` | `SecurityIncident` | `ReviewedByUserId, TenantId` | `UserTenantAccess` | `UserId, TenantId` | Yes | `ReviewerTenantAccess` | `SecurityIncidents` |
| `FK_VideoEvidence_FileTenant` | `VideoEvidenceClip` | `TenantId, FileAssetId` | `FileAsset` | `TenantId, FileAssetId` | No | `FileAsset` | `VideoEvidenceClips` |
| `FK_VideoEvidence_IncidentTenant` | `VideoEvidenceClip` | `TenantId, SecurityIncidentId` | `SecurityIncident` | `TenantId, SecurityIncidentId` | No | `SecurityIncident` | `VideoEvidenceClips` |
| `FK_ResourceReservations_Customer` | `ResourceReservation` | `TenantId, CustomerProfileId` | `CustomerProfile` | `TenantId, CustomerProfileId` | No | `CustomerProfile` | `ResourceReservations` |
| `FK_ResourceReservations_Resource` | `ResourceReservation` | `TenantId, ResourceId` | `Resource` | `TenantId, ResourceId` | No | `Resource` | `ResourceReservations` |
| `FK_Resources_Branch` | `Resource` | `TenantId, BranchId` | `Branch` | `TenantId, BranchId` | No | `Branch` | `Resources` |
| `FK_FileAssets_Tenant` | `FileAsset` | `TenantId` | `Tenant` | `TenantId` | Yes | `Tenant` | `FileAssets` |
| `FK_FileAssets_Uploader` | `FileAsset` | `UploadedByUserId` | `User` | `UserId` | Yes | `UploadedByUser` | `FileAssets` |
| `FK_FileAssets_UploaderTenantAccess` | `FileAsset` | `UploadedByUserId, TenantId` | `UserTenantAccess` | `UserId, TenantId` | Yes | `UploaderTenantAccess` | `FileAssets` |
| `FK_EmployeeSalary_Employee` | `EmployeeSalaryRecord` | `TenantId, EmployeeProfileId` | `EmployeeProfile` | `TenantId, EmployeeProfileId` | No | `EmployeeProfile` | `EmployeeSalaryRecords` |
| `FK_Expenses_Branch` | `Expense` | `TenantId, BranchId` | `Branch` | `TenantId, BranchId` | Yes | `Branch` | `Expenses` |
| `FK_Expenses_Tenant` | `Expense` | `TenantId` | `Tenant` | `TenantId` | No | `Tenant` | `Expenses` |
| `FK_Invoices_Customer` | `Invoice` | `TenantId, CustomerProfileId` | `CustomerProfile` | `TenantId, CustomerProfileId` | Yes | `CustomerProfile` | `Invoices` |
| `FK_Invoices_Tenant` | `Invoice` | `TenantId` | `Tenant` | `TenantId` | No | `Tenant` | `Invoices` |
| `FK_PaymentAttempts_Payment` | `PaymentAttempt` | `PaymentId` | `Payment` | `PaymentId` | No | `Payment` | `PaymentAttempts` |
| `FK_Payments_InvoiceCurrency` | `Payment` | `TenantId, InvoiceId, CurrencyCode` | `Invoice` | `TenantId, InvoiceId, CurrencyCode` | Yes | `Invoice` | `Payments` |
| `FK_Payments_Tenant` | `Payment` | `TenantId` | `Tenant` | `TenantId` | No | `Tenant` | `Payments` |
| `FK_PayrollPeriods_Tenant` | `PayrollPeriod` | `TenantId` | `Tenant` | `TenantId` | No | `Tenant` | `PayrollPeriods` |
| `FK_Payslips_Employee` | `Payslip` | `TenantId, EmployeeProfileId` | `EmployeeProfile` | `TenantId, EmployeeProfileId` | No | `EmployeeProfile` | `Payslips` |
| `FK_Payslips_PeriodTenant` | `Payslip` | `TenantId, PayrollPeriodId` | `PayrollPeriod` | `TenantId, PayrollPeriodId` | No | `PayrollPeriod` | `Payslips` |
| `FK_Refunds_PaymentCurrency` | `Refund` | `TenantId, PaymentId, CurrencyCode` | `Payment` | `TenantId, PaymentId, CurrencyCode` | No | `Payment` | `Refunds` |
| `FK_Refunds_Tenant` | `Refund` | `TenantId` | `Tenant` | `TenantId` | No | `Tenant` | `Refunds` |
| `FK_Products_BookEdition` | `Product` | `BookEditionId` | `BookEdition` | `BookEditionId` | Yes | `BookEdition` | `Products` |
| `FK_Products_Tenant` | `Product` | `TenantId` | `Tenant` | `TenantId` | No | `Tenant` | `Products` |
| `FK_StockBalances_Product` | `StockBalance` | `TenantId, ProductId` | `Product` | `TenantId, ProductId` | No | `Product` | `StockBalances` |
| `FK_StockBalances_Warehouse` | `StockBalance` | `TenantId, WarehouseId` | `Warehouse` | `TenantId, WarehouseId` | No | `Warehouse` | `StockBalances` |
| `FK_StockMovements_Product` | `StockMovement` | `TenantId, ProductId` | `Product` | `TenantId, ProductId` | No | `Product` | `StockMovements` |
| `FK_StockMovements_TenantAccess` | `StockMovement` | `CreatedByUserId, TenantId` | `UserTenantAccess` | `UserId, TenantId` | Yes | `CreatorTenantAccess` | `StockMovements` |
| `FK_StockMovements_Warehouse` | `StockMovement` | `TenantId, WarehouseId` | `Warehouse` | `TenantId, WarehouseId` | No | `Warehouse` | `StockMovements` |
| `FK_Suppliers_Tenant` | `Supplier` | `TenantId` | `Tenant` | `TenantId` | No | `Tenant` | `Suppliers` |
| `FK_Warehouses_Branch` | `Warehouse` | `TenantId, BranchId` | `Branch` | `TenantId, BranchId` | No | `Branch` | `Warehouses` |
| `FK_CustomerMemberships_Customer` | `CustomerMembership` | `TenantId, CustomerProfileId` | `CustomerProfile` | `TenantId, CustomerProfileId` | No | `CustomerProfile` | `CustomerMemberships` |
| `FK_CustomerMemberships_Plan` | `CustomerMembership` | `TenantId, MembershipPlanId` | `MembershipPlan` | `TenantId, MembershipPlanId` | No | `MembershipPlan` | `CustomerMemberships` |
| `FK_MembershipPlans_Tenant` | `MembershipPlan` | `TenantId` | `Tenant` | `TenantId` | No | `Tenant` | `MembershipPlans` |
| `FK_ConversationParticipants_ConversationTenant` | `ConversationParticipant` | `TenantId, ConversationId` | `Conversation` | `TenantId, ConversationId` | No | `Conversation` | `ConversationParticipants` |
| `FK_ConversationParticipants_TenantAccess` | `ConversationParticipant` | `UserId, TenantId` | `UserTenantAccess` | `UserId, TenantId` | No | `UserTenantAccess` | `ConversationParticipants` |
| `FK_Conversations_Branch` | `Conversation` | `TenantId, BranchId` | `Branch` | `TenantId, BranchId` | Yes | `Branch` | `Conversations` |
| `FK_Conversations_CreatorTenantAccess` | `Conversation` | `CreatedByUserId, TenantId` | `UserTenantAccess` | `UserId, TenantId` | No | `CreatorTenantAccess` | `Conversations` |
| `FK_Conversations_Tenant` | `Conversation` | `TenantId` | `Tenant` | `TenantId` | No | `Tenant` | `Conversations` |
| `FK_Messages_ConversationParticipant` | `Message` | `ConversationId, SenderUserId` | `ConversationParticipant` | `ConversationId, UserId` | No | `SenderParticipant` | `Messages` |
| `FK_UserNotifications_Tenant` | `UserNotification` | `TenantId` | `Tenant` | `TenantId` | No | `Tenant` | `UserNotifications` |
| `FK_UserNotifications_TenantAccess` | `UserNotification` | `UserId, TenantId` | `UserTenantAccess` | `UserId, TenantId` | No | `RecipientTenantAccess` | `UserNotifications` |
| `FK_BranchServices_Branch` | `BranchService` | `TenantId, BranchId` | `Branch` | `TenantId, BranchId` | No | `Branch` | `BranchServices` |
| `FK_Branches_Tenant` | `Branch` | `TenantId` | `Tenant` | `TenantId` | No | `Tenant` | `Branches` |
| `FK_TenantSettings_Tenant` | `TenantSetting` | `TenantId` | `Tenant` | `TenantId` | No | `Tenant` | `TenantSettings` |
| `FK_TenantSubs_Plan` | `TenantSubscription` | `PlatformPlanId` | `PlatformPlan` | `PlatformPlanId` | No | `PlatformPlan` | `TenantSubscriptions` |
| `FK_TenantSubs_Tenant` | `TenantSubscription` | `TenantId` | `Tenant` | `TenantId` | No | `Tenant` | `TenantSubscriptions` |
| `FK_RolePermissions_Permission` | `RolePermission` | `PermissionId` | `Permission` | `PermissionId` | No | `Permission` | `RolePermissions` |
| `FK_RolePermissions_Role` | `RolePermission` | `RoleId` | `Role` | `RoleId` | No | `Role` | `RolePermissions` |
| `FK_Roles_Tenant` | `Role` | `TenantId` | `Tenant` | `TenantId` | Yes | `Tenant` | `Roles` |
| `FK_UserRoleAssignments_Branch` | `UserRoleAssignment` | `TenantId, BranchId` | `Branch` | `TenantId, BranchId` | Yes | `Branch` | `UserRoleAssignments` |
| `FK_UserRoleAssignments_Role` | `UserRoleAssignment` | `RoleId` | `Role` | `RoleId` | No | `Role` | `UserRoleAssignments` |
| `FK_UserRoleAssignments_Tenant` | `UserRoleAssignment` | `TenantId` | `Tenant` | `TenantId` | No | `Tenant` | `UserRoleAssignments` |
| `FK_UserRoleAssignments_TenantAccess` | `UserRoleAssignment` | `UserId, TenantId` | `UserTenantAccess` | `UserId, TenantId` | No | `UserTenantAccess` | `UserRoleAssignments` |
| `FK_UserTenantAccess_Tenant` | `UserTenantAccess` | `TenantId` | `Tenant` | `TenantId` | No | `Tenant` | `UserTenantAccess` |
| `FK_UserTenantAccess_User` | `UserTenantAccess` | `UserId` | `User` | `UserId` | No | `User` | `UserTenantAccess` |
| `FK_CartItems_CartStorefrontCurrency` | `CartItem` | `TenantId, StorefrontId, CartId, CurrencyCode` | `Cart` | `TenantId, StorefrontId, CartId, CurrencyCode` | No | `Cart` | `CartItems` |
| `FK_CartItems_ListingStorefrontCurrency` | `CartItem` | `TenantId, StorefrontId, ProductListingId, CurrencyCode` | `ProductListing` | `TenantId, StorefrontId, ProductListingId, CurrencyCode` | No | `ProductListing` | `CartItems` |
| `FK_Carts_Customer` | `Cart` | `TenantId, CustomerProfileId` | `CustomerProfile` | `TenantId, CustomerProfileId` | No | `CustomerProfile` | `Carts` |
| `FK_Carts_StorefrontTenant` | `Cart` | `TenantId, StorefrontId` | `Storefront` | `TenantId, StorefrontId` | No | `Storefront` | `Carts` |
| `FK_OrderFulfillments_BranchTenant` | `OrderFulfillment` | `TenantId, BranchId` | `Branch` | `TenantId, BranchId` | Yes | `Branch` | `OrderFulfillments` |
| `FK_OrderFulfillments_OrderTenant` | `OrderFulfillment` | `TenantId, OrderId` | `Order` | `TenantId, OrderId` | No | `Order` | `OrderFulfillmentsAsOrder` |
| `FK_OrderFulfillments_Order_FulfillmentMethod` | `OrderFulfillment` | `TenantId, OrderId, FulfillmentType` | `Order` | `TenantId, OrderId, FulfillmentMethod` | No | `OrderByFulfillmentMethod` | `OrderFulfillmentsAsOrderByFulfillmentMethod` |
| `FK_OrderItems_ListingTenant` | `OrderItem` | `TenantId, ProductListingId` | `ProductListing` | `TenantId, ProductListingId` | No | `ProductListing` | `OrderItems` |
| `FK_OrderItems_OrderStorefrontCurrency` | `OrderItem` | `TenantId, StorefrontId, OrderId, CurrencyCode` | `Order` | `TenantId, StorefrontId, OrderId, CurrencyCode` | No | `Order` | `OrderItems` |
| `FK_Orders_Branch` | `Order` | `TenantId, BranchId` | `Branch` | `TenantId, BranchId` | Yes | `Branch` | `Orders` |
| `FK_Orders_Customer` | `Order` | `TenantId, CustomerProfileId` | `CustomerProfile` | `TenantId, CustomerProfileId` | No | `CustomerProfile` | `Orders` |
| `FK_Orders_StorefrontTenant` | `Order` | `TenantId, StorefrontId` | `Storefront` | `TenantId, StorefrontId` | No | `Storefront` | `Orders` |
| `FK_ProductListings_Product` | `ProductListing` | `TenantId, ProductId` | `Product` | `TenantId, ProductId` | Yes | `Product` | `ProductListings` |
| `FK_ProductListings_Storefront` | `ProductListing` | `TenantId, StorefrontId` | `Storefront` | `TenantId, StorefrontId` | No | `Storefront` | `ProductListings` |
| `FK_Storefronts_Tenant` | `Storefront` | `TenantId` | `Tenant` | `TenantId` | No | `Tenant` | `Storefronts` |
| `FK_EmployeeBranch_Branch` | `EmployeeBranchAssignment` | `TenantId, BranchId` | `Branch` | `TenantId, BranchId` | No | `Branch` | `EmployeeBranchAssignments` |
| `FK_EmployeeBranch_Employee` | `EmployeeBranchAssignment` | `TenantId, EmployeeProfileId` | `EmployeeProfile` | `TenantId, EmployeeProfileId` | No | `EmployeeProfile` | `EmployeeBranchAssignments` |
| `FK_EmployeeProfiles_Tenant` | `EmployeeProfile` | `TenantId` | `Tenant` | `TenantId` | No | `Tenant` | `EmployeeProfiles` |
| `FK_EmployeeProfiles_TenantAccess` | `EmployeeProfile` | `UserId, TenantId` | `UserTenantAccess` | `UserId, TenantId` | No | `UserTenantAccess` | `EmployeeProfiles` |
