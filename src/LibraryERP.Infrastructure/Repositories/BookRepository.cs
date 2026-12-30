using LibraryERP.Application.Abstractions;
using LibraryERP.Domain.Entities.Catalog;
using LibraryERP.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LibraryERP.Infrastructure.Repositories;

public class BookRepository : IBookRepository
{
    private readonly LibraryDbContext _db;

    public BookRepository(LibraryDbContext db)
    {
        _db = db;
    }

    private IQueryable<BookEdition> IncludeAll()
    {
        return _db.Editions
            .Include(e => e.Work).ThenInclude(w => w!.Author)
            .Include(e => e.Work).ThenInclude(w => w!.Category)
            .Include(e => e.Copies);
    }

    public async Task<List<BookEdition>> SearchAsync(string? search, CancellationToken cancellationToken = default)
    {
        var query = IncludeAll().AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim();
            query = query.Where(e =>
                EF.Functions.Like(e.Work!.Title, $"%{term}%") ||
                EF.Functions.Like(e.Work.Author!.FullName, $"%{term}%"));
        }

        return await query.OrderBy(e => e.Work!.Title).ToListAsync(cancellationToken);
    }

    public async Task<List<BookEdition>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await IncludeAll().AsNoTracking().OrderBy(e => e.Work!.Title).ToListAsync(cancellationToken);
    }

    public async Task<BookEdition?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await IncludeAll().FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
    }

    public async Task<Author> GetOrCreateAuthorAsync(string fullName, CancellationToken cancellationToken = default)
    {
        var author = await _db.Authors.FirstOrDefaultAsync(a => a.FullName == fullName, cancellationToken);
        if (author is null)
        {
            author = new Author { FullName = fullName, CreatedAtUtc = DateTime.UtcNow };
            await _db.Authors.AddAsync(author, cancellationToken);
            await _db.SaveChangesAsync(cancellationToken);
        }

        return author;
    }

    public async Task<Category> GetOrCreateCategoryAsync(string name, CancellationToken cancellationToken = default)
    {
        var category = await _db.Categories.FirstOrDefaultAsync(c => c.Name == name, cancellationToken);
        if (category is null)
        {
            category = new Category { Name = name, CreatedAtUtc = DateTime.UtcNow };
            await _db.Categories.AddAsync(category, cancellationToken);
            await _db.SaveChangesAsync(cancellationToken);
        }

        return category;
    }

    public async Task<Publisher> GetOrCreateDefaultPublisherAsync(CancellationToken cancellationToken = default)
    {
        var publisher = await _db.Publishers.FirstOrDefaultAsync(cancellationToken);
        if (publisher is null)
        {
            publisher = new Publisher { Name = "Default Publisher", CreatedAtUtc = DateTime.UtcNow };
            await _db.Publishers.AddAsync(publisher, cancellationToken);
            await _db.SaveChangesAsync(cancellationToken);
        }

        return publisher;
    }

    public async Task AddWorkAsync(BookWork work, CancellationToken cancellationToken = default)
    {
        await _db.Works.AddAsync(work, cancellationToken);
    }

    public void UpdateEdition(BookEdition edition)
    {
        _db.Editions.Update(edition);
    }

    public void RemoveWork(BookWork work)
    {
        _db.Works.Remove(work);
    }

    public async Task RemoveWithHistoryAsync(BookEdition edition, CancellationToken cancellationToken = default)
    {
        var copyIds = edition.Copies.Select(c => c.Id).ToList();
        var loans = await _db.Loans.Where(l => copyIds.Contains(l.CopyId)).ToListAsync(cancellationToken);
        var loanIds = loans.Select(l => l.Id).ToList();
        var fines = await _db.Fines.Where(f => loanIds.Contains(f.LoanId)).ToListAsync(cancellationToken);

        _db.Fines.RemoveRange(fines);
        _db.Loans.RemoveRange(loans);
        _db.Works.Remove(edition.Work!);
    }
}