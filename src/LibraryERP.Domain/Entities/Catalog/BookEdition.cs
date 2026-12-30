using LibraryERP.Domain.Entities.Circulation;

namespace LibraryERP.Domain.Entities.Catalog;

// A specific edition of a work (ISBN-level). Holds rental/sale eligibility.
public class BookEdition
{
    public int Id { get; set; }
    public int WorkId { get; set; }
    public BookWork? Work { get; set; }
    public string Isbn { get; set; } = string.Empty;
    public int? EditionNumber { get; set; }
    public int? PublicationYear { get; set; }
    public string? Format { get; set; }
    public int? PageCount { get; set; }
    public string? Language { get; set; }
    public int PublisherId { get; set; }
    public Publisher? Publisher { get; set; }

    // Rental / sale eligibility for this edition.
    public bool CanBeRented { get; set; }
    public bool CanBeSold { get; set; }

    public DateTime CreatedAtUtc { get; set; }
    public byte[]? RowVersion { get; set; }

    public List<BookCopy> Copies { get; set; } = new();
    public List<Reservation> Reservations { get; set; } = new();
}