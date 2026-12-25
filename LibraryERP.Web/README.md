# LibraryERP.Web

The Web project is the ASP.NET Core API composition root. It references Application and Infrastructure and exposes REST endpoints under `/api/v1`.

The foundation includes controller-based API conventions, `/health` and `/api/v1/health` health endpoints, OpenAPI/Swagger, RFC 7807 problem responses, and consistent validation errors. It does not implement authentication or database-dependent behavior.
