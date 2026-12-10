namespace LibraryERP.Domain.Enums.Finance;

/// <summary>Byte-backed code mapping for finance.PayrollPeriods.Status in LibraryERP v0.4.</summary>
public enum PayrollPeriodStatus : byte
{
    Draft = 1,
    Open = 2,
    Processing = 3,
    Closed = 4,
    Paid = 5,
}
