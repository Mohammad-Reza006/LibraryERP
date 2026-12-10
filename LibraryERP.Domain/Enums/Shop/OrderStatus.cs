namespace LibraryERP.Domain.Enums.Shop;

/// <summary>Byte-backed code mapping for shop.Orders.OrderStatus in LibraryERP v0.4.</summary>
public enum OrderStatus : byte
{
    PendingPayment = 1,
    Confirmed = 2,
    Processing = 3,
    ReadyForPickup = 4,
    Dispatched = 5,
    Completed = 6,
    Cancelled = 7,
}
