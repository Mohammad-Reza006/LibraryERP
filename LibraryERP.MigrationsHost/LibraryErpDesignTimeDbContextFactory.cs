using LibraryERP.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace LibraryERP.MigrationsHost;

/// <summary>Design-time factory for EF CLI migrations. Reads a local environment variable only.</summary>
public sealed class LibraryErpDesignTimeDbContextFactory : IDesignTimeDbContextFactory<LibraryErpDbContext>
{
    public LibraryErpDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("LIBRARYERP_DESIGN_TIME_CONNECTION");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Set LIBRARYERP_DESIGN_TIME_CONNECTION to a local SQL Server connection string before running dotnet ef.");
        }

        var options = new DbContextOptionsBuilder<LibraryErpDbContext>()
            .UseSqlServer(
                connectionString,
                sqlServer => sqlServer.MigrationsAssembly(typeof(LibraryErpDbContext).Assembly.GetName().Name))
            .Options;

        return new LibraryErpDbContext(options);
    }
}
