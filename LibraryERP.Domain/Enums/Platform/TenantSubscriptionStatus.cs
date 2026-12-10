namespace LibraryERP.Domain.Enums.Platform;

/// <summary>Byte-backed code mapping for platform.TenantSubscriptions.Status in LibraryERP v0.4.</summary>
public enum TenantSubscriptionStatus : byte
{
    Pending = 1,
    Trialing = 2,
    Active = 3,
    PastDue = 4,
    Suspended = 5,
    Cancelled = 6,
    Expired = 7,
}
