namespace LibraryERP.Domain.Enums.Finance;

/// <summary>Byte-backed code mapping for finance.PaymentAttempts.Status in LibraryERP v0.4.</summary>
public enum PaymentAttemptStatus : byte
{
    Pending = 1,
    Succeeded = 2,
    Failed = 3,
    TimedOut = 4,
    Cancelled = 5,
}
