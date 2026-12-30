namespace LibraryERP.Domain.Entities.Circulation;

public class Member
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string MembershipNumber { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public DateTime JoinedAtUtc { get; set; }
    public DateTime? ExpiresAtUtc { get; set; }
    public byte[]? RowVersion { get; set; }

    public List<Loan> Loans { get; set; } = new();
    public List<Reservation> Reservations { get; set; } = new();
    public List<Fine> Fines { get; set; } = new();
}