using LibraryERP.Domain.Entities.Catalog;
using LibraryERP.Domain.Enums;

namespace LibraryERP.Domain.Entities.Circulation;

public class Loan
{
    public int Id { get; set; }
    public int CopyId { get; set; }
    public BookCopy? Copy { get; set; }
    public int MemberId { get; set; }
    public Member? Member { get; set; }
    public DateTime BorrowedAtUtc { get; set; }
    public DateTime DueAtUtc { get; set; }
    public DateTime? ReturnedAtUtc { get; set; }
    public int RenewalCount { get; set; }
    public LoanStatus Status { get; set; } = LoanStatus.Active;
    public byte[]? RowVersion { get; set; }

    public List<Fine> Fines { get; set; } = new();
}