namespace LibraryERP.Domain.Enums.Finance;

/// <summary>Byte-backed code mapping for finance.Payments.PaymentMethod in LibraryERP v0.4.</summary>
public enum PaymentMethod : byte
{
    Cash = 1,
    Card = 2,
    BankTransfer = 3,
    OnlineGateway = 4,
    Other = 5,
}
