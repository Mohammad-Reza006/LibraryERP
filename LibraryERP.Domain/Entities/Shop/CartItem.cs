using LibraryERP.Domain.Common.Interfaces;

namespace LibraryERP.Domain.Entities.Shop;

/// <summary>Domain entity mapped to SQL Server table [shop].[CartItems].</summary>
public class CartItem : ITenantOwned
{
    /// <summary>SQL primary key: CartItemId.</summary>
    /// <summary>SQL: bigint NOT NULL; identity.</summary>
    public long CartItemId { get; set; }
    /// <summary>SQL: bigint NOT NULL.</summary>
    public long CartId { get; set; }
    /// <summary>SQL: bigint NOT NULL.</summary>
    public long ProductListingId { get; set; }
    /// <summary>SQL: int NOT NULL.</summary>
    public int Quantity { get; set; }
    /// <summary>SQL: decimal(19,4) NOT NULL.</summary>
    public decimal UnitPrice { get; set; }
    /// <summary>SQL: uniqueidentifier NOT NULL.</summary>
    public Guid TenantId { get; set; }
    /// <summary>SQL: bigint NOT NULL.</summary>
    public long StorefrontId { get; set; }
    /// <summary>SQL: char(3) NOT NULL.</summary>
    public string CurrencyCode { get; set; } = null!;

    // Navigation properties are CLR-only; map every relationship explicitly in Infrastructure.
    /// <summary>Principal navigation for FK_CartItems_CartStorefrontCurrency.</summary>
    public global::LibraryERP.Domain.Entities.Shop.Cart Cart { get; set; } = null!;
    /// <summary>Principal navigation for FK_CartItems_ListingStorefrontCurrency.</summary>
    public global::LibraryERP.Domain.Entities.Shop.ProductListing ProductListing { get; set; } = null!;
}
