using LibraryERP.Domain.Common.Interfaces;

namespace LibraryERP.Domain.Entities.Shop;

/// <summary>Domain entity mapped to SQL Server table [shop].[ProductListings].</summary>
public class ProductListing : ITenantOwned
{
    /// <summary>SQL primary key: ProductListingId.</summary>
    /// <summary>SQL: bigint NOT NULL; identity.</summary>
    public long ProductListingId { get; set; }
    /// <summary>SQL: uniqueidentifier NOT NULL.</summary>
    public Guid TenantId { get; set; }
    /// <summary>SQL: bigint NOT NULL.</summary>
    public long StorefrontId { get; set; }
    /// <summary>SQL: bigint NULL.</summary>
    public long? ProductId { get; set; }
    /// <summary>SQL: bigint NULL.</summary>
    public long? BookEditionId { get; set; }
    /// <summary>SQL: nvarchar(250) NOT NULL.</summary>
    public string DisplayName { get; set; } = null!;
    /// <summary>SQL: nvarchar(max) NULL.</summary>
    public string? Description { get; set; }
    /// <summary>SQL: decimal(19,4) NOT NULL.</summary>
    public decimal Price { get; set; }
    /// <summary>SQL: char(3) NOT NULL.</summary>
    public string CurrencyCode { get; set; } = null!;
    /// <summary>SQL: bit NOT NULL.</summary>
    public bool IsPublished { get; set; }

    // Navigation properties are CLR-only; map every relationship explicitly in Infrastructure.
    /// <summary>Principal navigation for FK_ProductListings_Storefront.</summary>
    public global::LibraryERP.Domain.Entities.Shop.Storefront Storefront { get; set; } = null!;
    /// <summary>Principal navigation for FK_ProductListings_Product.</summary>
    public global::LibraryERP.Domain.Entities.Inventory.Product? Product { get; set; }
    /// <summary>Collection navigation for FK_OrderItems_ListingTenant.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Shop.OrderItem> OrderItems { get; set; } = new List<global::LibraryERP.Domain.Entities.Shop.OrderItem>();
    /// <summary>Collection navigation for FK_CartItems_ListingStorefrontCurrency.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Shop.CartItem> CartItems { get; set; } = new List<global::LibraryERP.Domain.Entities.Shop.CartItem>();
}
