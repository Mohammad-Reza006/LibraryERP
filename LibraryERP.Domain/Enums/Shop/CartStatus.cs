namespace LibraryERP.Domain.Enums.Shop;

/// <summary>Byte-backed code mapping for shop.Carts.Status in LibraryERP v0.4.</summary>
public enum CartStatus : byte
{
    Active = 1,
    ConvertedToOrder = 2,
    Abandoned = 3,
    Expired = 4,
}
