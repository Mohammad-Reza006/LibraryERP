using LibraryERP.Application.Abstractions;
using LibraryERP.Application.Dtos;
using LibraryERP.Domain.Entities.Catalog;
using LibraryERP.Domain.Enums;

namespace LibraryERP.Application.Books;

public class BookService
{
    private readonly IBookRepository _books;
    private readonly IUnitOfWork _unitOfWork;

    public BookService(IBookRepository books, IUnitOfWork unitOfWork)
    {
        _books = books;
        _unitOfWork = unitOfWork;
    }

    public async Task<List<BookDto>> SearchAsync(string? search, CancellationToken cancellationToken = default)
    {
        var editions = await _books.SearchAsync(search, cancellationToken);
        return editions.Select(MapToDto).ToList();
    }

    public async Task<BookDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var edition = await _books.GetByIdAsync(id, cancellationToken);
        return edition is null ? null : MapToDto(edition);
    }

    public async Task<UpdateBookDto?> GetForEditAsync(int id, CancellationToken cancellationToken = default)
    {
        var edition = await _books.GetByIdAsync(id, cancellationToken);
        if (edition is null)
        {
            return null;
        }

        return new UpdateBookDto
        {
            Id = edition.Id,
            Title = edition.Work?.Title ?? string.Empty,
            Author = edition.Work?.Author?.FullName ?? string.Empty,
            Isbn = edition.Isbn,
            Category = edition.Work?.Category?.Name ?? string.Empty,
            Description = edition.Work?.Description,
            CanBeRented = edition.CanBeRented,
            CanBeSold = edition.CanBeSold,
            TotalQuantity = edition.Copies.Count
        };
    }

    public async Task CreateAsync(CreateBookDto dto, CancellationToken cancellationToken = default)
    {
        var author = await _books.GetOrCreateAuthorAsync(dto.Author, cancellationToken);
        var category = await _books.GetOrCreateCategoryAsync(dto.Category, cancellationToken);
        var publisher = await _books.GetOrCreateDefaultPublisherAsync(cancellationToken);

        var work = new BookWork
        {
            Title = dto.Title,
            Description = dto.Description,
            AuthorId = author.Id,
            CategoryId = category.Id,
            CreatedAtUtc = DateTime.UtcNow
        };

        var edition = new BookEdition
        {
            Isbn = dto.Isbn,
            PublisherId = publisher.Id,
            CanBeRented = dto.CanBeRented,
            CanBeSold = dto.CanBeSold,
            CreatedAtUtc = DateTime.UtcNow,
            Work = work
        };

        for (var i = 0; i < dto.TotalQuantity; i++)
        {
            edition.Copies.Add(new BookCopy
            {
                Barcode = BuildBarcode(dto.Isbn),
                Status = CopyStatus.Available,
                AddedAtUtc = DateTime.UtcNow
            });
        }

        work.Editions.Add(edition);
        await _books.AddWorkAsync(work, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(UpdateBookDto dto, CancellationToken cancellationToken = default)
    {
        var edition = await _books.GetByIdAsync(dto.Id, cancellationToken);
        if (edition is null || edition.Work is null)
        {
            throw new NotFoundException($"Book with id {dto.Id} was not found.");
        }

        var author = await _books.GetOrCreateAuthorAsync(dto.Author, cancellationToken);
        var category = await _books.GetOrCreateCategoryAsync(dto.Category, cancellationToken);

        edition.Work.Title = dto.Title;
        edition.Work.Description = dto.Description;
        edition.Work.AuthorId = author.Id;
        edition.Work.CategoryId = category.Id;
        edition.Isbn = dto.Isbn;
        edition.CanBeRented = dto.CanBeRented;
        edition.CanBeSold = dto.CanBeSold;

        // Note: the number of physical copies is managed via inventory transactions,
        // not edited here, to avoid removing copies that have loan history.
        // The edition and work are tracked, so SaveChanges persists the changes.
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var edition = await _books.GetByIdAsync(id, cancellationToken);
        if (edition is null || edition.Work is null)
        {
            throw new NotFoundException($"Book with id {id} was not found.");
        }

        await _books.RemoveWithHistoryAsync(edition, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private static string BuildBarcode(string isbn)
    {
        var barcode = $"{isbn}-{Guid.NewGuid():N}";
        return barcode.Length > 50 ? barcode.Substring(0, 50) : barcode;
    }

    private static BookDto MapToDto(BookEdition edition)
    {
        var copies = edition.Copies;
        var total = copies.Count;
        var rented = copies.Count(c => c.Status == CopyStatus.Rented);
        var sold = copies.Count(c => c.Status == CopyStatus.Sold);
        var available = copies.Count(c => c.Status == CopyStatus.Available);

        return new BookDto
        {
            Id = edition.Id,
            Title = edition.Work?.Title ?? string.Empty,
            Author = edition.Work?.Author?.FullName ?? string.Empty,
            Isbn = edition.Isbn,
            Category = edition.Work?.Category?.Name ?? string.Empty,
            Description = edition.Work?.Description,
            CanBeRented = edition.CanBeRented,
            CanBeSold = edition.CanBeSold,
            TotalQuantity = total,
            RentedQuantity = rented,
            SoldQuantity = sold,
            AvailableQuantity = available,
            IsAvailable = available > 0
        };
    }
}