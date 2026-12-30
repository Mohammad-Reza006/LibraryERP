using LibraryERP.Application.Abstractions;
using LibraryERP.Infrastructure.Persistence;

namespace LibraryERP.Infrastructure.Persistence;

public class UnitOfWork : IUnitOfWork
{
    private readonly LibraryDbContext _db;

    public UnitOfWork(LibraryDbContext db)
    {
        _db = db;
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return _db.SaveChangesAsync(cancellationToken);
    }
}