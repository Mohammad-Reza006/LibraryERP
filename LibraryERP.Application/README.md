# LibraryERP.Application

The Application project is the foundation for feature-oriented use cases. It has no Infrastructure or Web dependency and references only Domain.

It provides lightweight CQRS contracts, a sender for resolving handlers from dependency injection, and FluentValidation registration. It does not contain business features or repositories yet.
