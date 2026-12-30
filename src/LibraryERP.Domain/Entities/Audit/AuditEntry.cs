namespace LibraryERP.Domain.Entities.Audit;

// Append-only audit history for sensitive operations.
public class AuditEntry
{
    public int Id { get; set; }
    public string EntityType { get; set; } = string.Empty;
    public string EntityKey { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public string? Details { get; set; }
    public string? PerformedBy { get; set; }
    public DateTime ChangedAtUtc { get; set; }
}