namespace LibraryERP.Domain.Enums.Shop;

/// <summary>Byte-backed code mapping for shop.OrderFulfillments.Status in LibraryERP v0.4.</summary>
public enum FulfillmentStatus : byte
{
    Pending = 1,
    Preparing = 2,
    ReadyForPickup = 3,
    Dispatched = 4,
    Completed = 5,
    Failed = 6,
    Cancelled = 7,
}
