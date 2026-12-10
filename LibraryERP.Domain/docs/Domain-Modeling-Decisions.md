# Domain Modeling Decisions — Phase 9

## Scope

This Phase 9 deliverable establishes the complete SQL-aligned C# Domain baseline for LibraryERP v0.4. It is intentionally a first domain implementation, not a claim that every business workflow or aggregate boundary has been fully modeled.

## Entity strategy

- One C# entity class per SQL table (67 classes).
- Entities are placed under `LibraryERP.Domain.Entities.<Schema>`.
- SQL scalar columns are represented with CLR types and nullability matching the final v0.4 SQL schema.
- Composite primary keys are represented by their component properties; their EF Core configuration belongs in Infrastructure.
- All 117 active SQL foreign keys have dependent and inverse CLR navigation properties.
- SQL Server defaults, precision, fixed-length character configuration, filtered indexes, check constraints, alternate keys and rowversion configuration belong in Infrastructure.

## Why there is no generic `Entity<T>` base class

The schema uses different key strategies, including `Guid`, `long` identity keys and composite keys. A generic base class would either obscure these differences or add artificial abstractions. The initial Domain model therefore keeps each entity's real key properties explicit.

## Why there are no EF Core attributes or packages

`LibraryERP.Domain` must not depend on Infrastructure or EF Core. The project contains no `DbContext`, migration, persistence repository, connection string, EF Core data annotation or EF Core NuGet package. `LibraryERP.Infrastructure` owns all SQL-specific configuration.

## Why aggregate roots and value objects are not assigned yet

A SQL table is not automatically an aggregate root. Decisions about aggregate boundaries need workflow-level rules for operations such as:

- customer registration and contact verification;
- employee/branch assignment;
- circulation checkout, return, reservation and copy-state synchronization;
- stock balances and stock movements;
- order, payment, refund and fulfillment orchestration;
- membership purchase and renewal;
- incident review and evidence retention.

Those boundaries should be designed with the relevant Application workflows, not inferred solely from table relationships. No speculative aggregate roots or value objects were introduced in this baseline.

## Enum policy

- 35 status/type enums are generated from the final v0.4 status/type dictionary, each with explicit numeric values and `: byte` backing.
- `Gender : byte` maps the approved Phase 2 values.
- `platform.Tenants.Status` remains `byte` because the meanings for database values 1–4 were not provided in the final dictionary. Do not rename or re-number those values until the team's tenant lifecycle definition is confirmed.
- Reserved/derived status concepts are not added as enum members. See `Status-Type-Dictionary-v0.4.md`.

The 35 proposed mappings must be reconciled with existing API, frontend, seed-data and C# constants before production rollout; the dictionary itself records that requirement.

## Nullability and navigation properties

- SQL nullable scalar columns map to nullable CLR value/reference types.
- Required reference navigation properties use `= null!` to support EF materialization while preserving C# nullable-reference warnings.
- Optional navigation properties are nullable.
- Collection navigation properties are initialized to empty lists.
- Exact relationships must be configured using explicit `HasForeignKey` and `HasPrincipalKey` calls. Do not rely on EF conventions for the multiple relationships and composite alternate keys in this database.

## Time and concurrency

- SQL `date` maps to `DateOnly`.
- SQL `datetime2(3)` maps to `DateTime`. Fields suffixed `Utc` must be populated and interpreted as UTC by Application/Infrastructure; SQL Server does not persist `DateTime.Kind`.
- SQL `rowversion` maps to `byte[]` and the entity implements `IConcurrencyTracked`. Infrastructure must configure `.IsRowVersion()`.

## Tenant and soft-delete markers

- Non-null TenantId entities implement `ITenantOwned`.
- Nullable TenantId entities representing global-or-tenant scope implement `IGlobalOrTenantScoped`.
- Entities with `IsDeleted` implement `ISoftDeletable`.
- These interfaces are domain markers, not authorization or query-filter implementations. Tenant filtering and soft-delete bypass rules must be designed explicitly in Application/Infrastructure.
