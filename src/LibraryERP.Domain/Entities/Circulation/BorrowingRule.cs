namespace LibraryERP.Domain.Entities.Circulation;

// Borrowing rules / membership-related restrictions.
public class BorrowingRule
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int MaxActiveLoans { get; set; }
    public int LoanPeriodDays { get; set; }
    public int MaxRenewals { get; set; }
    public decimal DailyFineRate { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAtUtc { get; set; }
    public byte[]? RowVersion { get; set; }
}