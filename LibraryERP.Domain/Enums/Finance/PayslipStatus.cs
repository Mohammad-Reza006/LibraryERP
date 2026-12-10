namespace LibraryERP.Domain.Enums.Finance;

/// <summary>Byte-backed code mapping for finance.Payslips.Status in LibraryERP v0.4.</summary>
public enum PayslipStatus : byte
{
    Draft = 1,
    Approved = 2,
    Paid = 3,
    Voided = 4,
}
