# SQL Server to C# type mapping

The Domain project is persistence-framework independent. The following CLR mappings were used when generating entities from the v0.4 SQL contract:

| SQL Server type | C# type | Notes for Infrastructure / EF Core 8 |
|---|---|---|
| `uniqueidentifier` | `Guid` / `Guid?` | Map SQL defaults such as `NEWSEQUENTIALID()` in Fluent API. |
| `bigint` | `long` / `long?` | Identity columns use `ValueGeneratedOnAdd()`. |
| `int` | `int` / `int?` | |
| `smallint` | `short` / `short?` | |
| `tinyint` | `byte` / module enum | Use `.HasConversion<byte>()`; mirror SQL CHECK allowed values. |
| `bit` | `bool` / `bool?` | |
| `decimal(p,s)` | `decimal` / `decimal?` | Configure exact precision/scale, especially `decimal(19,4)`, `decimal(9,6)`, `decimal(5,2)`. |
| `datetime2(3)` | `DateTime` / `DateTime?` | Domain convention requires UTC values; SQL does not persist `DateTime.Kind`. |
| `date` | `DateOnly` / `DateOnly?` | EF Core 8 SQL Server provider supports DateOnly. |
| `char(n)`, `nvarchar(n)`, `nvarchar(max)` | `string` / `string?` | Configure max lengths and fixed-length columns in Fluent API. |
| `rowversion` | `byte[]` | Configure `.IsRowVersion()` / concurrency token. |

## Enum policy

- The 35 enums in `Enums/` were generated from the final v0.4 status/type dictionary with explicit numeric values and `byte` underlying type.
- `crm.CustomerProfiles.Gender` maps to `Gender : byte` (`NotSpecified=0`, `Male=1`, `Female=2`, `Other=3`).
- `platform.Tenants.Status` remains `byte` intentionally. Its SQL CHECK permits 1–4, but the final v0.4 dictionary says the semantic names have not been confirmed. Do not invent a `TenantStatus` enum until the team confirms those values.
- Derived/reserved status values are not included in enums. For example, overdue invoice, refunded payment, expired membership and incident escalation are derived/workflow concepts per the v0.4 dictionary.

## Defaults and generated values

SQL default constraints are intentionally not encoded as property initializers in Domain. Configure them in Infrastructure with `HasDefaultValue` / `HasDefaultValueSql`, identity generation, and rowversion configuration. This avoids making the Domain assembly depend on database generation behavior.
