# LibraryERP repository structure

This is one shared repository for the four-part LibraryERP solution. It is not four independent repositories.

```text
LibraryERP/
├── LibraryERP.sln
├── LibraryERP.Domain/          # implemented and included in the solution
├── LibraryERP.Infrastructure/  # reserved; not implemented yet
├── LibraryERP.Application/     # reserved; not implemented yet
├── LibraryERP.Web/             # reserved; not implemented yet
├── docs/
├── scripts/
└── .github/
```

Only `LibraryERP.Domain` is currently a real project and appears in `LibraryERP.sln`. The three reserved folders contain a README only. Do not create empty project files or fake solution entries. Add each actual project and reference only when its layer is implemented and reviewed.

## Intended responsibility boundaries

- Domain: business entities, enums, and domain contracts; no project references.
- Application: use cases and application contracts; depends on Domain.
- Infrastructure: database, EF Core, migrations, and external technical adapters; depends on Domain and the application abstractions it implements.
- Web: ASP.NET Core host and composition root; wires Application and Infrastructure together.

The final project-reference graph should be confirmed when Application and Infrastructure interfaces are designed. Preserve the key rule: Domain must never depend on Infrastructure, Application, or Web.

## Adding the next project

From the repository root, after creating a real project:

```powershell
dotnet sln .\LibraryERP.sln add .\LibraryERP.Infrastructure\LibraryERP.Infrastructure.csproj
```

Keep all new project files at `net8.0`; the root build guard rejects other target frameworks and multi-targeting.
