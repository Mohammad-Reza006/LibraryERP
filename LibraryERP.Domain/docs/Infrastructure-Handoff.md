# Infrastructure implementation handoff

This deliverable contains **only the Domain layer**. It deliberately has no Entity Framework Core package references, attributes, DbContext, migrations, repositories, DTOs or database connections.

When creating `LibraryERP.Infrastructure`, target .NET 8 and use the matching EF Core 8 SQL Server provider/tooling. Configure mappings explicitly from the final SQL source; do not rely exclusively on EF Core conventions.

## Required Fluent API work

1. Configure all **67 entities** with exact SQL schema and table names.
2. Configure all **67 primary keys**, including composite keys on join tables.
3. Configure all **117 active foreign keys** from `Entity-Relationship-Matrix.md`, including composite alternate-key relationships and both navigation-property ends.
4. Configure all **61 unique constraints** and **24 standalone indexes**, including filtered predicates, sort direction, INCLUDE columns and uniqueness.
5. Configure all **109 CHECK constraints**. Keep the 35 status/type enums and separate `Gender` enum synchronized with SQL `tinyint` constraints.
6. Configure SQL Server types, maximum lengths, fixed-length `CHAR`, decimal precision/scale, `datetime2(3)`, DATE/DateOnly, UTC defaults, identity generation and GUID defaults.
7. Configure all **7 rowversion** properties using `.IsRowVersion()`.
8. Reproduce `IsDeleted` flags as ordinary entity properties; define query filters only after tenant scope, admin access and soft-delete bypass behavior are agreed.
9. Keep global-versus-tenant-scoped semantics for Roles, FileAssets and ActivityEvents.
10. Ensure global/tenant role-scope authorization, active tenant membership checks, message participant lifecycle checks, global book-cover file rules and audit append-only permissions are enforced in the appropriate Application/Infrastructure services.

Use `docs/SqlSchemaModel.json` for entity/column/key/FK metadata and `docs/Sql-Persistence-Catalog.json` plus `docs/Sql-Persistence-Catalog.md` for the final UQ/CHECK/index inventory. The SQL source in `docs/source/` remains authoritative if any documentation disagrees with it.

## Navigation-property note

The generated navigation properties are ordinary CLR properties and do not reference EF Core. The relationship matrix identifies both the dependent navigation and inverse collection. Because the model includes multiple relationships between the same entity types (for example Loan → Branch and Loan → ReturnedToBranch; OrderFulfillment → Order via both order and fulfillment-method keys), explicitly configure each relationship with its exact `HasForeignKey` / `HasPrincipalKey`. Avoid shadow FKs.

## Aggregate roots and value objects

No aggregate roots or value objects are assigned speculatively in this initial persistence-aligned Domain baseline. They require a separate business-workflow review. Do not treat every table as an aggregate root. In particular, finance totals, refunds, stock balance/movement synchronization, book-copy circulation status, and order fulfillment transitions require domain/application services and transactional boundaries.
