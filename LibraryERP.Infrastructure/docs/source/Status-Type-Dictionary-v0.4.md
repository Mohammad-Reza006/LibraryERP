# LibraryERP v0.4 — Final Status and Type Dictionary

**Status:** Implemented in the Phase 8 fresh-deployment SQL script as the v0.4 fixed system-code contract.
**Important:** These numeric mappings were not present in the original SQL as named meanings. They are adopted from the Phase 8 draft and its refinements to complete the database contract. They must be compared with the team’s existing API/frontend/C# code before production release. Never renumber or reuse a published code.

## Representation policy
- All 35 code fields are fixed, system-controlled `byte`-backed enums for the MVP; no tenant-configurable lookup tables are introduced.
- SQL Server stores these values as `tinyint` and enforces allowed values with CHECK constraints.
- Existing defaults are preserved exactly. No new defaults are added to code fields.
- State transitions remain Application/Domain rules; CHECK constraints only validate the value set.
- Derived/reserved states are not accepted as persisted enum values.

## Existing constrained code field outside the 35-field dictionary

`platform.Tenants.Status` already has a SQL CHECK allowing values `(1, 2, 3, 4)` in the frozen v0.3 schema. The source SQL does not define the names or meanings of those four values. Phase 8 preserves that existing constraint unchanged and does not invent a `TenantStatus` enum mapping. Before Phase 9 C# conversion, reconcile those four meanings with the team's existing tenant lifecycle code. `crm.CustomerProfiles.Gender` is separately defined by the approved Phase 2 contract as `NotSpecified=0, Male=1, Female=2, Other=3`.

## Final 35-field mapping

| # | SQL field | C# enum | Accepted numeric values | Existing default |
|---:|---|---|---|---:|
| 1 | `platform.TenantSubscriptions.Status` | `TenantSubscriptionStatus : byte` | Pending=1, Trialing=2, Active=3, PastDue=4, Suspended=5, Cancelled=6, Expired=7 | None |
| 2 | `staff.EmployeeProfiles.EmploymentStatus` | `EmploymentStatus : byte` | Active=1, OnLeave=2, Suspended=3, Terminated=4 | 1 |
| 3 | `crm.CustomerProfiles.Status` | `CustomerStatus : byte` | Active=1, Inactive=2, Blocked=3, Archived=4 | 1 |
| 4 | `crm.CustomerContacts.ContactType` | `CustomerContactType : byte` | Email=1, Phone=2, WhatsApp=3, Other=4 | None |
| 5 | `crm.CustomerInteractions.InteractionType` | `CustomerInteractionType : byte` | InPerson=1, PhoneCall=2, Email=3, Messaging=4, Other=5 | None |
| 6 | `crm.ServiceRequests.Priority` | `ServiceRequestPriority : byte` | Low=1, Normal=2, High=3, Urgent=4 | 2 |
| 7 | `crm.ServiceRequests.Status` | `ServiceRequestStatus : byte` | Open=1, InProgress=2, WaitingForCustomer=3, Resolved=4, Closed=5, Cancelled=6 | 1 |
| 8 | `circulation.BookCopies.ConditionStatus` | `BookCopyCondition : byte` | New=1, Good=2, Fair=3, Poor=4, Damaged=5 | 1 |
| 9 | `circulation.BookCopies.CirculationStatus` | `BookCopyCirculationStatus : byte` | Available=1, OnLoan=2, Reserved=3, UnderMaintenance=4, Lost=5, Withdrawn=6 | 1 |
| 10 | `membership.CustomerMemberships.Status` | `CustomerMembershipStatus : byte` | Pending=1, Active=2, Suspended=4, Cancelled=5; code 3 (Expired) is reserved/derived from EndsAtUtc | None |
| 11 | `circulation.Loans.LoanStatus` | `LoanStatus : byte` | Active=1, Returned=2, Lost=3, Cancelled=4; overdue is derived from DueAtUtc | None |
| 12 | `circulation.BookReservations.Status` | `BookReservationStatus : byte` | Waiting=1, ReadyForPickup=2, Fulfilled=3, Cancelled=4, Expired=5 | None |
| 13 | `inventory.Products.ProductType` | `ProductType : byte` | GeneralMerchandise=1, Book=2 | None |
| 14 | `inventory.StockMovements.MovementType` | `StockMovementType : byte` | Receipt=1, Sale=2, CustomerReturn=3, Reservation=4, ReservationRelease=5, AdjustmentIncrease=6, AdjustmentDecrease=7, TransferIn=8, TransferOut=9, WriteOff=10 | None |
| 15 | `shop.Carts.Status` | `CartStatus : byte` | Active=1, ConvertedToOrder=2, Abandoned=3, Expired=4 | None |
| 16 | `shop.Orders.FulfillmentMethod` | `FulfillmentMethod : byte` | Pickup=1, Delivery=2 | None |
| 17 | `shop.Orders.OrderStatus` | `OrderStatus : byte` | PendingPayment=1, Confirmed=2, Processing=3, ReadyForPickup=4, Dispatched=5, Completed=6, Cancelled=7 | None |
| 18 | `shop.OrderFulfillments.FulfillmentType` | `FulfillmentMethod : byte` | Pickup=1, Delivery=2; reuses Orders.FulfillmentMethod CLR enum so both sides of the composite FK have the same CLR key type | None |
| 19 | `shop.OrderFulfillments.Status` | `FulfillmentStatus : byte` | Pending=1, Preparing=2, ReadyForPickup=3, Dispatched=4, Completed=5, Failed=6, Cancelled=7 | None |
| 20 | `finance.Invoices.InvoiceType` | `InvoiceType : byte` | Membership=1, ShopOrder=2, ServiceRequest=3, Other=4 | None |
| 21 | `finance.Invoices.Status` | `InvoiceStatus : byte` | Draft=1, Issued=2, PartiallyPaid=3, Paid=4, Cancelled=6; code 5 (Overdue) is reserved because overdue is derived from due date and outstanding balance | None |
| 22 | `finance.Payments.PaymentMethod` | `PaymentMethod : byte` | Cash=1, Card=2, BankTransfer=3, OnlineGateway=4, Other=5 | None |
| 23 | `finance.Payments.PaymentStatus` | `PaymentStatus : byte` | Pending=1, Authorized=2, Captured=3, Failed=4, Cancelled=5; codes 6 and 7 (PartiallyRefunded/Refunded) are reserved because refund state is derived from successful Refunds | None |
| 24 | `finance.PaymentAttempts.Status` | `PaymentAttemptStatus : byte` | Pending=1, Succeeded=2, Failed=3, TimedOut=4, Cancelled=5 | None |
| 25 | `finance.Refunds.Status` | `RefundStatus : byte` | Requested=1, Processing=2, Succeeded=3, Failed=4, Cancelled=5 | None |
| 26 | `finance.PayrollPeriods.Status` | `PayrollPeriodStatus : byte` | Draft=1, Open=2, Processing=3, Closed=4, Paid=5; Paid is a transactionally maintained aggregate of payslip states | None |
| 27 | `finance.Payslips.Status` | `PayslipStatus : byte` | Draft=1, Approved=2, Paid=3, Voided=4 | None |
| 28 | `messaging.Conversations.ConversationType` | `ConversationType : byte` | Direct=1, Group=2, Support=3 | None |
| 29 | `messaging.Messages.MessageType` | `MessageType : byte` | Text=1, System=4; codes 2 (Image) and 3 (File) are reserved until MessageAttachments is implemented | None |
| 30 | `files.FileAssets.Classification` | `FileClassification : byte` | Public=1, Internal=2, Confidential=3, Restricted=4 | None |
| 31 | `devices.Devices.Status` | `DeviceStatus : byte` | Active=1, Inactive=2, Maintenance=3, Faulty=4, Retired=5 | None |
| 32 | `devices.DeviceCommands.Status` | `DeviceCommandStatus : byte` | Pending=1, Running=2, Succeeded=3, Failed=4, Cancelled=5, TimedOut=6 | None |
| 33 | `devices.SecurityIncidents.DetectionSource` | `IncidentDetectionSource : byte` | AI=1, Manual=2 | None |
| 34 | `devices.SecurityIncidents.Status` | `SecurityIncidentStatus : byte` | New=1, UnderReview=2, Confirmed=3, FalsePositive=4, Resolved=5; escalation is recorded as an audit event, not a lifecycle status | None |
| 35 | `facilities.ResourceReservations.Status` | `ResourceReservationStatus : byte` | Pending=1, Confirmed=2, CheckedIn=3, Completed=4, Cancelled=5, NoShow=6 | None |

## Reserved or derived values

| Field | Reserved value(s) | Reason |
|---|---|---|
| `membership.CustomerMemberships.Status` | 3 | Expiration is derived from `EndsAtUtc`; do not store a competing Expired state. |
| `finance.Invoices.Status` | 5 | Overdue is derived from due date and outstanding balance. |
| `finance.Payments.PaymentStatus` | 6, 7 | PartiallyRefunded and Refunded are derived from successful refunds and captured amounts. |
| `messaging.Messages.MessageType` | 2, 3 | Image and File types are reserved until a MessageAttachments model exists. Only Text and System are enabled in the MVP. |
| `devices.SecurityIncidents.Status` | 6 | Escalation is an audit event/metadata, not a mutually exclusive lifecycle status. |

Reserved values must never be reassigned to a different meaning. To activate a reserved capability, use a future versioned schema/application change and add the value to the SQL CHECK constraint intentionally.

## Existing SQL defaults preserved

| Field | Default | Meaning adopted by the dictionary |
|---|---:|---|
| `staff.EmployeeProfiles.EmploymentStatus` | 1 | Active |
| `crm.CustomerProfiles.Status` | 1 | Active |
| `crm.ServiceRequests.Priority` | 2 | Normal |
| `crm.ServiceRequests.Status` | 1 | Open |
| `circulation.BookCopies.ConditionStatus` | 1 | New |
| `circulation.BookCopies.CirculationStatus` | 1 | Available |
| `crm.CustomerProfiles.Gender` | 0 | NotSpecified; existing Phase 2 check already allows 0–3. |

No other defaults were introduced.

## Cross-field/database consistency rules added in Phase 8

1. `inventory.Products.ProductType`: `1` GeneralMerchandise requires `BookEditionId IS NULL`; `2` Book requires `BookEditionId IS NOT NULL`.
2. `shop.OrderFulfillments.FulfillmentType` must equal the parent `shop.Orders.FulfillmentMethod` through a composite unique key and foreign key. This disallows mixed fulfillment methods within a single order for the MVP; multiple fulfillment rows of the same type remain possible.
3. `shop.OrderFulfillments.Status`: Pickup (`FulfillmentType=1`) may use Pending, Preparing, ReadyForPickup, Completed, Failed, Cancelled; Delivery (`FulfillmentType=2`) may use Pending, Preparing, Dispatched, Completed, Failed, Cancelled.
4. A payslip in Paid status (3) must have `PaidAtUtc` populated. A later void may retain the historical payment timestamp.
5. Invoice overdue, payment refund progress, membership expiration and incident escalation are not persisted as competing status values; they are derived or represented by workflow/audit events.

## Workflow rules that remain in Application/Domain

- Enforce valid transitions for subscription, employee, customer, service request, circulation, membership, shop, finance, payroll, messaging, device, incident and reservation statuses.
- Synchronize `BookCopies.CirculationStatus` with loans, reservations, maintenance, loss and withdrawal within a transaction.
- Derive invoice overdue from `DueAtUtc` and outstanding amount.
- Derive payment refund state from captured amount and successful refund totals.
- Derive membership expiry from `EndsAtUtc`.
- Maintain `PayrollPeriods.Status = Paid` as a transactionally updated aggregate only when all payslips are paid, or derive it in queries.
- Recompute order-level `OrderStatus` from payments and fulfillment state through explicit workflow rules.
- Validate positive stock movement quantity and apply movement direction according to MovementType; pair transfers atomically.
- Message Image/File attachments are out of MVP; do not emit MessageType 2/3 until attachments are modeled.
- `FileClassification` must be connected to authorization policy; the enum alone does not grant access.
- Security escalation must be recorded as an audit event; no Escalated enum state exists in the v0.4 lifecycle.

## Future C# mapping

Create module-scoped enums under `LibraryERP.Domain/Enums/<Module>/` with explicit byte values exactly as listed. The Domain project must not reference EF Core. Infrastructure maps enums to `tinyint` and mirrors SQL CHECK constraints. Do not define a generic global `Status` enum.
