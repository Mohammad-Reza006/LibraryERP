namespace LibraryERP.Domain.Enums.Shop;

/// <summary>Byte-backed code mapping for shop.OrderFulfillments.FulfillmentType in LibraryERP v0.4.</summary>
[Obsolete("Use FulfillmentMethod. The v0.4 fulfillment FK uses the same semantic codes on both sides, so the CLR key properties share FulfillmentMethod.")]
public enum FulfillmentType : byte
{
    Pickup = 1,
    Delivery = 2,
}
