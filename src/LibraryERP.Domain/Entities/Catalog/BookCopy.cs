using LibraryERP.Domain.Entities.Circulation;
using LibraryERP.Domain.Enums;

namespace LibraryERP.Domain.Entities.Catalog;

// A single physical copy of an edition.
public class BookCopy
{
    public int Id { get; set; }
    public int EditionId { get; set; }
    public BookEdition? Edition { get; set; }
    public string Barcode { get; set; } = string.Empty;
    public CopyStatus Status { get; set; } = CopyStatus.Available;
    public string? Location { get; set; }
    public string? Condition { get; set; }
    public DateTime AddedAtUtc { get; set; }
    public byte[]? RowVersion { get; set; }

    public List<Loan> Loans { get; set; } = new();
}