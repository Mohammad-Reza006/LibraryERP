namespace LibraryERP.Domain.Enums.Circulation;

/// <summary>Byte-backed code mapping for circulation.BookCopies.CirculationStatus in LibraryERP v0.4.</summary>
public enum BookCopyCirculationStatus : byte
{
    Available = 1,
    OnLoan = 2,
    Reserved = 3,
    UnderMaintenance = 4,
    Lost = 5,
    Withdrawn = 6,
}
