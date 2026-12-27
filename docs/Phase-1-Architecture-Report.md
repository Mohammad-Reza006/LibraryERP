# Phase 1 Architecture Report

## State

Phase 1 adds the Application and Web foundation projects on the existing .NET 8, EF Core 8, SQL Server repository baseline.

## Project references

- Domain: no project references.
- Application: references Domain.
- Infrastructure: references Domain only.
- Web: references Application and Infrastructure.
- MigrationsHost: references Infrastructure.
- Application.Tests: references Application.
- Web.Tests: references Web.

No reverse dependency direction was introduced.

## Application

- Lightweight command/query contracts and generic command/query handlers.
- `ISender` resolves handlers through dependency injection without a mediator package.
- Concrete handlers and their closed generic interfaces are discovered and registered from the Application assembly and explicitly supplied feature assemblies. Duplicate handler interfaces are rejected across those assemblies.
- Missing and ambiguous handler resolution is explicit and deterministic.
- `Sender` validates requests and throws `ApplicationValidationException` before dispatch.
- `Dto` is a minimal DTO convention base record.
- FluentValidation is registered from the Application assembly.
- FluentValidation validators run asynchronously before dispatch; all failures are aggregated and the handler is not called when validation fails.
- No repository abstraction, customer feature, CRM endpoint, authentication, or business implementation was added.

## Web

- ASP.NET Core Web API composition root.
- Application and Infrastructure DI extensions are registered in `Program.cs`.
- Controllers are organized under `Controllers`.
- Versioned routes use `/api/v1`.
- Health routes are available at `/health` and `/api/v1/health`.
- Swagger/OpenAPI is enabled in Development.
- Global exception handling returns RFC 7807 Problem Details for application validation and unexpected exceptions.
- Model-state and application validation failures share status, type, title, instance, trace ID, validation errors, and `application/problem+json` response metadata.
- Production responses do not include exception details.

## Configuration

- Connection settings are supplied through configuration.
- `appsettings.json` contains no connection string or secret.
- No real credentials or secrets are stored.

## Packages

No framework or EF Core package was upgraded. Added:

- FluentValidation 11.11.0
- FluentValidation.DependencyInjectionExtensions 11.11.0
- Swashbuckle.AspNetCore 6.6.2
- Microsoft.AspNetCore.Mvc.Testing 8.0.34
- Microsoft.NET.Test.Sdk 17.12.0
- xunit 2.9.2
- xunit.runner.visualstudio 2.8.2
- Microsoft.Extensions.DependencyInjection 8.0.1

Existing EF Core 8.0.34 packages remain pinned.

## Validation

The repository validator enforces the exact project-reference graph, project inventory, and `net8.0` targets. The Domain, FK CLR compatibility, Infrastructure, and deep Infrastructure validators also pass.

The Release solution build passes with zero warnings and zero errors.

Application.Tests passes 9 tests; Web.Tests passes 8 tests.

Runtime verification passed for process startup, `/health`, `/api/v1/health`, and `/swagger/v1/swagger.json`.

The runtime EF model verifier reports 67 entity types, 553 properties, and 117 foreign keys, with all FK CLR types matching and zero shadow properties.

## Limitations

- No database connection is required or made by the health endpoints.
- No migrations, database updates, business features, authentication, CRM endpoints, or React implementation were added.
