namespace LibraryERP.Domain.Enums.Circulation;

/// <summary>Byte-backed code mapping for circulation.Loans.LoanStatus in LibraryERP v0.4.</summary>
public enum LoanStatus : byte
{
    Active = 1,
    Returned = 2,
    Lost = 3,
    Cancelled = 4,
}
