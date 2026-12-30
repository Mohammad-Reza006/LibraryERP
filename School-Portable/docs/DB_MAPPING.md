# LibraryERP — Local ↔ Central (v0.3) Database Mapping

Local development database: **LibraryERP_Dev** (SQL Server, LocalDB).
Central reference: **LibraryERP central v0.3** schemas `catalog`, `circulation`, `inventory`.
No central v0.3 SQL scripts were present in the workspace; names below follow the schema
names supplied in the specification. This document is the mapping reference and must be
reconciled against the real central scripts before integration.

## Schema → table mapping

### catalog
| Local entity | Local table | Central table (target) | Notes |
|---|---|---|---|
| Author | catalog.Authors | catalog.Authors | Direct |
| Publisher | catalog.Publishers | catalog.Publishers | Direct |
| Category | catalog.Categories | catalog.Categories | Self-referencing ParentId |
| BookWork | catalog.BookWorks | catalog.BookWorks | Title-level work |
| BookEdition | catalog.BookEditions | catalog.BookEditions | ISBN-level; holds CanBeRented/CanBeSold |
| BookCopy | catalog.BookCopies | catalog.BookCopies | One row per physical copy |

### circulation
| Local entity | Local table | Central table (target) | Notes |
|---|---|---|---|
| Member | circulation.Members | circulation.Members | Membership + restrictions |
| BorrowingRule | circulation.BorrowingRules | circulation.BorrowingRules | Loan period, renewals, fine rate |
| Loan | circulation.Loans | circulation.Loans | Rental/return history |
| Reservation | circulation.Reservations | circulation.Reservations | Queue position |
| Fine | circulation.Fines | circulation.Fines | Late fines + payment status |

### inventory
| Local entity | Local table | Central table (target) | Notes |
|---|---|---|---|
| Supplier | inventory.Suppliers | inventory.Suppliers | |
| Product | inventory.Products | inventory.Products | SKU, unit price |
| Warehouse | inventory.Warehouses | inventory.Warehouses | |
| StockBalance | inventory.StockBalances | inventory.StockBalances | Unique (ProductId, WarehouseId) |
| StockMovement | inventory.StockMovements | inventory.StockMovements | Receive/Issue/Transfer/Adjust/Sale |
| PurchaseOrder | inventory.PurchaseOrders | inventory.PurchaseOrders | Purchasing records |
| PurchaseOrderLine | inventory.PurchaseOrderLines | inventory.PurchaseOrderLines | |
| InventoryDocument | inventory.InventoryDocuments | inventory.InventoryDocuments | Receiving/Issuing/Transferring/Adjusting |
| InventoryDocumentLine | inventory.InventoryDocumentLines | inventory.InventoryDocumentLines | |

### audit (local-only, compatible addition)
| Local entity | Local table | Central table (target) | Notes |
|---|---|---|---|
| AuditEntry | audit.AuditEntries | (central: audit log if present) | Append-only history. If central lacks it, keep local. |

## Legacy SQLite → new model mapping (import)

| Legacy (library.db) | New (LibraryERP_Dev) | Rule |
|---|---|---|
| Books.Id | — | Not preserved (new identity). |
| Books.Title | catalog.BookWorks.Title | One work per legacy book. |
| Books.Author | catalog.Authors.FullName | Reused by name. |
| Books.Category | catalog.Categories.Name | Reused by name. |
| Books.Isbn | catalog.BookEditions.Isbn | Dedup key (repeat-safe). |
| Books.Description | catalog.BookWorks.Description | |
| Books.CanBeRented / CanBeSold | catalog.BookEditions.CanBeRented / CanBeSold | |
| Books.TotalQuantity | catalog.BookCopies (N rows) | One copy per unit, Status=Available. |
| Books.RentedQuantity / SoldQuantity | (not imported) | Recomputed from copies/loans. |
| Transactions.Type=0 (Rental) | circulation.Loans | Status=Returned, dates from row. |
| Transactions.Type=1 (Return) | — | Not mapped (no return linkage). |
| Transactions.Type=2 (Sale) | — | Not mapped (no buyer/price). |

### Legacy data that cannot be mapped accurately
- Legacy `Transactions` of type Return and Sale are skipped (missing member, price, and
  return linkage). Only Rental rows become historical Loans.
- Legacy member/return timestamps and quantities are not preserved per-copy.
- Legacy `Books.RentedQuantity` / `SoldQuantity` are not imported; they are derived from
  the new copy/loan model.

## Repeat-safety
- Books: matched by ISBN; existing editions are skipped.
- Transactions: imported once, guarded by an `audit.AuditEntries` sentinel
  (EntityType='LegacyImport', EntityKey='Transactions').

## Concurrency & timestamps
- RowVersion (`rowversion`) on aggregate roots for optimistic concurrency.
- All timestamps stored in UTC (`SYSUTCDATETIME()` defaults).