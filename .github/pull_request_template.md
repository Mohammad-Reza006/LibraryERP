## Summary

Describe the change and why it is required.

## Affected layer(s)

- [ ] Domain
- [ ] Infrastructure
- [ ] Application
- [ ] Web
- [ ] SQL/database contract

## Validation

- [ ] Repository structure/.NET 8 policy validator passes.
- [ ] Domain/schema validator passes (when Domain or schema is affected).
- [ ] `dotnet restore LibraryERP.sln` succeeds.
- [ ] Release build succeeds with .NET 8.
- [ ] Database migration/schema impact reviewed, if applicable.

## Compatibility and review

- [ ] No target framework other than `net8.0` was introduced.
- [ ] No duplicate Domain entity or enum definitions were added.
- [ ] Persisted enum numeric values were not silently changed.
- [ ] Shared contracts and affected teammates were notified.
