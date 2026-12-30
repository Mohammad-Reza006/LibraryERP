using LibraryERP.Domain.Entities.Catalog;

namespace LibraryERP.Application.Abstractions;

public interface IBookRepository
{
    Task<List<BookEdition>> SearchAsync(string? search, CancellationToken cancellationToken = default);
    Task<List<BookEdition>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<BookEdition?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<Author> GetOrCreateAuthorAsync(string fullName, CancellationToken cancellationToken = default);
    Task<Category> GetOrCreateCategoryAsync(string name, CancellationToken cancellationToken = default);
    Task<Publisher> GetOrCreateDefaultPublisherAsync(CancellationToken cancellationToken = default);

    Task AddWorkAsync(BookWork work, CancellationToken cancellationToken = default);
    void UpdateEdition(BookEdition edition);
    void RemoveWork(BookWork work);
    Task RemoveWithHistoryAsync(BookEdition edition, CancellationToken cancellationToken = default);
}