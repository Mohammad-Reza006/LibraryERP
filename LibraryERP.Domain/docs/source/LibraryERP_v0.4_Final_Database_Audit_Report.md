# LibraryERP v0.4 — Final phases 0–8 audit and handoff

## Deliverable

`LibraryERP_v0.4_Create_All_Tables_Phase8.sql` is the authoritative full fresh-deployment script. `LibraryERP_v0.4_Create_All_Tables_Final.sql` is an identical convenience copy. Both start from the preserved v0.3 baseline and include Phases 1–8.

## Final expected SQL Server inventory

| Object | Expected count |
|---|---:|
| Schemas | 18 |
| Tables | 67 |
| Primary keys | 67 |
| Foreign keys | 117 |
| Unique constraints | 61 |
| CHECK constraints | 109 |
| Standalone indexes (excluding PK/UQ backing indexes) | 24 |
| `tinyint` fields | 37 |
| `rowversion` fields | 7 |
| New Phase 8 code dictionary checks | 35 |

## Phase 8 implementation

- 35 CHECK constraints define the allowed values for fixed MVP code fields.
- 3 additional cross-field checks validate ProductType/BookEditionId, Paid payslip timestamp, and fulfillment status/type compatibility.
- 1 Orders alternate key and 1 composite OrderFulfillments FK ensure a fulfillment row matches its order's method.
- No new tables, columns, defaults or standalone indexes.
- Existing Tenant status and Customer Gender checks are preserved.

## Status dictionary qualification

The 35 new numeric mappings were not named in the original SQL and no existing team C# enum/API contract was supplied. They were adopted from the Phase 8 draft and design refinements to complete the v0.4 database contract. Compare these mappings with the team's actual API/frontend/C# definitions before production. `platform.Tenants.Status` already allows 1–4 in v0.3, but its meanings are not specified in the SQL; Phase 8 preserves that check and deliberately does not invent a `TenantStatus` mapping. This one semantic mapping must be reconciled before the Phase 9 C# enum is generated.

Reserved/derived values documented in the dictionary include overdue invoice, partial/fully refunded payment, expired membership, escalated incident, and image/file message types.

## Preservation proof

- Frozen v0.3 baseline SHA-256: `191fced41a4cf16892930fd61a468a7b4dfa64fadda41bc075a0544d406d81ee`.
- Prior Phase 7 full-script SHA-256: `d40ef2e7108cb849bf04f91f8be0cab93c116d93a687934dd39bddbbc2a5080c`.
- Consolidated Phase 8 full-script SHA-256: `7e037c765f75636bcef6134106824df00bfe968b38f9c47e0bd5ed29e689b535`.
- The full Phase 7 script is preserved in the Phase 8 script except the outer header wording and final success message; the Phase 8 block is inserted before the final outer commit. No earlier phase DDL, table, column, PK, FK, UQ, CHECK or index was modified in Phase 8.
- Original uploaded SQL and frozen baseline are byte-for-byte identical.

## Static verification performed in this build

- Confirmed 18 schemas, 67 tables and all original table definitions retained.
- Confirmed 35 code dictionary fields match the Phase 7 expected field inventory and each source column is `tinyint`.
- Confirmed all Phase 8 constraint names are unique and do not collide with prior constraints.
- Confirmed every added FK references an existing candidate key and has matching SQL types.
- Confirmed 35 dictionary checks, 3 cross-field checks, 1 alternate key and 1 composite FK are present.
- Confirmed no new tables, columns, defaults or standalone indexes in Phase 8.
- Confirmed quote/comment/parenthesis lexical balance in the full SQL file.
- Confirmed the source and frozen baseline hash matches.
- Created an enhanced verifier that checks constraint ownership by schema/table/name, not only global names.

## Runtime status and limits

No SQL Server engine is available in this build environment. The full script has **not** been executed here. The user must run the full script in a new empty SQL Server database and execute `LibraryERP_v0.4_Verification_Final.sql`. Also run `LibraryERP_v0.4_Phase7_Audit_Check_Behavior_Tests.sql`. The audit permissions deployment script must be run separately after creating the real application database principal and adding it to `LibraryERP_AuditWriter`; do not run the application as dbo/db_owner/sysadmin.

## Deployment instructions

1. Create a NEW, EMPTY SQL Server user database.
2. Select it in SSMS.
3. Run `LibraryERP_v0.4_Create_All_Tables_Phase8.sql` only once.
4. Run `LibraryERP_v0.4_Verification_Final.sql` and require `PASS`.
5. Run the Phase 7 audit behavior test script and require `PASS`.
6. Configure `LibraryERP_AuditWriter` for the actual application SQL principal using the separate deployment script.
7. Reconcile all code values—including Tenant.Status values 1–4—with the team's existing code before starting C# enum generation.

Do not run a full fresh-deployment script over an existing v0.4 database. Do not execute a phase delta after the full script.
