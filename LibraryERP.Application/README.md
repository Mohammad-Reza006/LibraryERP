# LibraryERP.Application

The Application project is the foundation for feature-oriented use cases. It has no Infrastructure or Web dependency and references only Domain.

It provides lightweight CQRS contracts, automatic discovery of command/query handlers and validators, asynchronous handler dispatch with cancellation, missing/ambiguous handler errors, and aggregated FluentValidation failures. It does not contain business features or repositories yet.
