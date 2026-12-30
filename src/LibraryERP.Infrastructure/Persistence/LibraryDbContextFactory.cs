using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace LibraryERP.Infrastructure.Persistence;

// Used by EF Core tools (migrations) so the Web project does not need the Design package.
public class LibraryDbContextFactory : IDesignTimeDbContextFactory<LibraryDbContext>
{
    public LibraryDbContext CreateDbContext(string[] args)
    {
        var connection = "Server=(localdb)\\MSSQLLocalDB;Database=LibraryERP_Dev;Trusted_Connection=True;MultipleActiveResultSets=true";

        var options = new DbContextOptionsBuilder<LibraryDbContext>()
            .UseSqlServer(connection)
            .Options;

        return new LibraryDbContext(options);
    }
}