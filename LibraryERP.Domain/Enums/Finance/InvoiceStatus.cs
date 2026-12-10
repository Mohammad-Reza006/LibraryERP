namespace LibraryERP.Domain.Enums.Finance;

/// <summary>Byte-backed code mapping for finance.Invoices.Status in LibraryERP v0.4.</summary>
public enum InvoiceStatus : byte
{
    Draft = 1,
    Issued = 2,
    PartiallyPaid = 3,
    Paid = 4,
    Cancelled = 6,
}
