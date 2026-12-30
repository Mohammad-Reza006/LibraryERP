using LibraryERP.Domain.Enums;

namespace LibraryERP.Domain.Entities.Circulation;

public class Fine
{
    public int Id { get; set; }
    public int LoanId { get; set; }
    public Loan? Loan { get; set; }
    public int MemberId { get; set; }
    public Member? Member { get; set; }
    public decimal Amount { get; set; }
    public string? Reason { get; set; }
    public DateTime IssuedAtUtc { get; set; }
    public DateTime? PaidAtUtc { get; set; }
    public FineStatus Status { get; set; } = FineStatus.Unpaid;
    public byte[]? RowVersion { get; set; }
}