# LibraryERP repository structure

This is one shared repository for the LibraryERP solution. It is not a set of independent repositories.

```text
LibraryERP/
├── LibraryERP.sln
├── LibraryERP.Domain/
├── LibraryERP.Application/
├── LibraryERP.Infrastructure/
├── LibraryERP.Web/
├── LibraryERP.MigrationsHost/
├── LibraryERP.Application.Tests/
├── LibraryERP.Web.Tests/
├── docs/
├── scripts/
└── .github/
```

All seven listed projects are implemented and included in `LibraryERP.sln`. Keep solution entries and actual project files in sync.

## Intended responsibility boundaries

- Domain: business entities, enums, and domain contracts; no project references.
- Application: use cases and application contracts; depends on Domain.
- Infrastructure: database, EF Core, migrations, and external technical adapters; depends on Domain only.
- Web: ASP.NET Core host and composition root; wires Application and Infrastructure together.
- MigrationsHost: tooling-only EF startup and model verifier; depends on Infrastructure.
- Application.Tests and Web.Tests: test their corresponding production projects.

The repository validator enforces this project-reference graph and the `net8.0` target for every production and test project.

## Adding or changing projects

Update the project file and solution together, preserve the project-reference boundaries, and run the repository validator:

```powershell
python .\scripts\validate-repository.py
```

Keep all projects at `net8.0`; the root build guard rejects other target frameworks and multi-targeting.
