using LibraryERP.Domain.Entities.Circulation;

namespace LibraryERP.Domain.Entities.Catalog;

// The abstract "work" (title-level concept). Groups editions.
public class BookWork
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Subtitle { get; set; }
    public string? Description { get; set; }
    public int AuthorId { get; set; }
    public Author? Author { get; set; }
    public int CategoryId { get; set; }
    public Category? Category { get; set; }
    public int? FirstPublishedYear { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public byte[]? RowVersion { get; set; }

    public List<BookEdition> Editions { get; set; } = new();
    public List<Reservation> Reservations { get; set; } = new();
}