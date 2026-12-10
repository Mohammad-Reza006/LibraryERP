namespace LibraryERP.Domain.Enums.Finance;

/// <summary>Byte-backed code mapping for finance.Refunds.Status in LibraryERP v0.4.</summary>
public enum RefundStatus : byte
{
    Requested = 1,
    Processing = 2,
    Succeeded = 3,
    Failed = 4,
    Cancelled = 5,
}
