# Domain Entity Inventory

| SQL schema.table | C# entity | Columns | Primary key |
|---|---|---:|---|
| `platform.Tenants` | `Tenant` | 11 | `TenantId` |
| `platform.PlatformPlans` | `PlatformPlan` | 5 | `PlatformPlanId` |
| `platform.TenantSubscriptions` | `TenantSubscription` | 7 | `TenantSubscriptionId` |
| `organization.Branches` | `Branch` | 17 | `BranchId` |
| `organization.TenantSettings` | `TenantSetting` | 5 | `TenantSettingId` |
| `organization.BranchServices` | `BranchService` | 6 | `BranchServiceId` |
| `identity.Users` | `User` | 11 | `UserId` |
| `security.Roles` | `Role` | 6 | `RoleId` |
| `security.Permissions` | `Permission` | 3 | `PermissionId` |
| `security.RolePermissions` | `RolePermission` | 2 | `RoleId, PermissionId` |
| `security.UserTenantAccess` | `UserTenantAccess` | 5 | `UserTenantAccessId` |
| `security.UserRoleAssignments` | `UserRoleAssignment` | 7 | `UserRoleAssignmentId` |
| `staff.EmployeeProfiles` | `EmployeeProfile` | 9 | `EmployeeProfileId` |
| `staff.EmployeeBranchAssignments` | `EmployeeBranchAssignment` | 7 | `EmployeeBranchAssignmentId` |
| `crm.CustomerProfiles` | `CustomerProfile` | 16 | `CustomerProfileId` |
| `crm.CustomerContacts` | `CustomerContact` | 7 | `CustomerContactId` |
| `crm.CustomerAddresses` | `CustomerAddress` | 10 | `CustomerAddressId` |
| `crm.CustomerTags` | `CustomerTag` | 4 | `CustomerTagId` |
| `crm.CustomerTagAssignments` | `CustomerTagAssignment` | 3 | `CustomerProfileId, CustomerTagId` |
| `crm.CustomerInteractions` | `CustomerInteraction` | 9 | `CustomerInteractionId` |
| `crm.ServiceRequests` | `ServiceRequest` | 14 | `ServiceRequestId` |
| `catalog.Publishers` | `Publisher` | 3 | `PublisherId` |
| `catalog.Authors` | `Author` | 2 | `AuthorId` |
| `catalog.BookWorks` | `BookWork` | 6 | `BookWorkId` |
| `catalog.BookWorkAuthors` | `BookWorkAuthor` | 3 | `BookWorkId, AuthorId` |
| `catalog.BookEditions` | `BookEdition` | 9 | `BookEditionId` |
| `catalog.Categories` | `Category` | 3 | `CategoryId` |
| `catalog.BookEditionCategories` | `BookEditionCategory` | 2 | `BookEditionId, CategoryId` |
| `circulation.BookCopies` | `BookCopy` | 11 | `BookCopyId` |
| `membership.MembershipPlans` | `MembershipPlan` | 8 | `MembershipPlanId` |
| `membership.CustomerMemberships` | `CustomerMembership` | 8 | `CustomerMembershipId` |
| `circulation.BorrowingRules` | `BorrowingRule` | 9 | `BorrowingRuleId` |
| `circulation.Loans` | `Loan` | 12 | `LoanId` |
| `circulation.BookReservations` | `BookReservation` | 9 | `BookReservationId` |
| `inventory.Products` | `Product` | 8 | `ProductId` |
| `inventory.Warehouses` | `Warehouse` | 6 | `WarehouseId` |
| `inventory.StockBalances` | `StockBalance` | 7 | `StockBalanceId` |
| `inventory.StockMovements` | `StockMovement` | 11 | `StockMovementId` |
| `inventory.Suppliers` | `Supplier` | 6 | `SupplierId` |
| `shop.Storefronts` | `Storefront` | 4 | `StorefrontId` |
| `shop.ProductListings` | `ProductListing` | 10 | `ProductListingId` |
| `shop.Carts` | `Cart` | 8 | `CartId` |
| `shop.CartItems` | `CartItem` | 8 | `CartItemId` |
| `shop.Orders` | `Order` | 15 | `OrderId` |
| `shop.OrderItems` | `OrderItem` | 11 | `OrderItemId` |
| `shop.OrderFulfillments` | `OrderFulfillment` | 11 | `OrderFulfillmentId` |
| `finance.Invoices` | `Invoice` | 14 | `InvoiceId` |
| `finance.Payments` | `Payment` | 11 | `PaymentId` |
| `finance.PaymentAttempts` | `PaymentAttempt` | 10 | `PaymentAttemptId` |
| `finance.Refunds` | `Refund` | 9 | `RefundId` |
| `finance.Expenses` | `Expense` | 9 | `ExpenseId` |
| `finance.PayrollPeriods` | `PayrollPeriod` | 6 | `PayrollPeriodId` |
| `finance.EmployeeSalaryRecords` | `EmployeeSalaryRecord` | 8 | `EmployeeSalaryRecordId` |
| `finance.Payslips` | `Payslip` | 10 | `PayslipId` |
| `messaging.Conversations` | `Conversation` | 8 | `ConversationId` |
| `messaging.ConversationParticipants` | `ConversationParticipant` | 7 | `ConversationParticipantId` |
| `messaging.Messages` | `Message` | 8 | `MessageId` |
| `notifications.UserNotifications` | `UserNotification` | 9 | `UserNotificationId` |
| `files.FileAssets` | `FileAsset` | 12 | `FileAssetId` |
| `devices.Devices` | `Device` | 12 | `DeviceId` |
| `devices.Cameras` | `Camera` | 7 | `CameraId` |
| `devices.DeviceCommands` | `DeviceCommand` | 10 | `DeviceCommandId` |
| `devices.SecurityIncidents` | `SecurityIncident` | 12 | `SecurityIncidentId` |
| `devices.VideoEvidenceClips` | `VideoEvidenceClip` | 9 | `VideoEvidenceClipId` |
| `facilities.Resources` | `Resource` | 9 | `ResourceId` |
| `facilities.ResourceReservations` | `ResourceReservation` | 8 | `ResourceReservationId` |
| `audit.ActivityEvents` | `ActivityEvent` | 11 | `ActivityEventId` |
