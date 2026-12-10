# LibraryERP.Domain — second-pass review report

**Review date:** 2026-12-10  
**Scope:** Actual `LibraryERP.Domain_Reviewed_Fixed_Package.zip`, its source SQL, project/solution metadata, entity and enum source, interfaces, documentation and validation script.

## Result

The Domain source passed its deep static validator again. No entity scalar mapping, navigation-property type, nullability, enum numeric value, marker-interface contract, or SQL source provenance defect was found. The 67 entities, 553 scalar columns, 117 active foreign keys and 234 dependent/inverse navigation properties remain consistent with the authoritative Phase 8 SQL source.

One concrete tooling defect was corrected: the Domain package did not include `global.json`, and its build scripts did not check the active SDK major version. They could therefore be invoked under a newer SDK despite the explicit .NET 8-only project requirement.

## Correction made

1. Added `global.json` requesting SDK `8.0.400`, with `latestFeature` roll-forward constrained to the .NET 8 SDK feature bands and prerelease SDKs disabled.
2. Updated `build.ps1` to enter the project directory, resolve the SDK under `global.json`, and fail unless `dotnet --version` is 8.x.
3. Updated `build.sh` to change to the project directory before SDK resolution and fail unless the active SDK is 8.x.
4. Kept `LibraryERP.Domain.csproj` at `net8.0`, C# 12, nullable enabled, implicit usings enabled, with no external package references.
5. No entity, enum, interface, namespace, property, navigation, or business behavior source file was changed.

## Recheck inventory

| Check | Result |
|---|---:|
| Domain entities | 67 |
| SQL scalar columns mapped | 553 |
| Active SQL foreign keys | 117 |
| Dependent + inverse navigation properties | 234 |
| Byte-backed enums | 36 (35 dictionary + Gender) |
| Marker interfaces | 4 |
| EF Core references / attributes | 0 |
| SQL source SHA-256 match | PASS |
| Domain deep static validator | PASS |
| C# lexical error tokens | 0 |

Authoritative SQL source SHA-256:

`7e037c765f75636bcef6134106824df00bfe968b38f9c47e0bd5ed29e689b535`

The packaged SQL source and the current final database script have identical SHA-256 hashes.

## Architecture assessment

This is a persistence-aligned Domain baseline, not a fully behavior-rich domain model. It correctly keeps EF Core, SQL Server configuration, precision, defaults, indexes, CHECK constraints, migrations, DbContext, repositories, DTOs and connection strings out of Domain. The four marker interfaces describe persistence-related capabilities without implementing authorization or tenant isolation.

Aggregate roots, value objects, state-transition methods and domain services have not been added because the current artifacts do not provide sufficient approved workflow rules to assign them safely. The 35 dictionary enums still require reconciliation against any pre-existing team API/frontend/seed-data constants before production release; the source report already identifies that dependency.

## Validation limitation

No .NET SDK, Roslyn compiler or MSBuild is available in this environment. The Python deep validator and source inspections passed, but a real `dotnet restore` and Release compilation were not executed. Run `./build.sh` or `./build.ps1` on a machine with the .NET 8 SDK installed.

## Infrastructure review status

The prior generated `LibraryERP_Net8_Redesign.zip` / Infrastructure source package was not present among the accessible current conversation files or Library files during this second-pass review. The only accessible implementation package was the reviewed Domain ZIP. Therefore this report makes **no claim** that Infrastructure was re-audited or fixed. The exact latest Infrastructure package/source is required to complete the requested Infrastructure review without guessing from a previous summary.
