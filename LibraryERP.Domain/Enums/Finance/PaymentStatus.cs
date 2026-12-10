namespace LibraryERP.Domain.Enums.Finance;

/// <summary>Byte-backed code mapping for finance.Payments.PaymentStatus in LibraryERP v0.4.</summary>
public enum PaymentStatus : byte
{
    Pending = 1,
    Authorized = 2,
    Captured = 3,
    Failed = 4,
    Cancelled = 5,
}
