using LibraryERP.Domain.Common.Interfaces;

namespace LibraryERP.Domain.Entities.Shop;

/// <summary>Domain entity mapped to SQL Server table [shop].[OrderItems].</summary>
public class OrderItem : ITenantOwned
{
    /// <summary>SQL primary key: OrderItemId.</summary>
    /// <summary>SQL: bigint NOT NULL; identity.</summary>
    public long OrderItemId { get; set; }
    /// <summary>SQL: bigint NOT NULL.</summary>
    public long OrderId { get; set; }
    /// <summary>SQL: bigint NOT NULL.</summary>
    public long ProductListingId { get; set; }
    /// <summary>SQL: nvarchar(250) NOT NULL.</summary>
    public string ItemNameSnapshot { get; set; } = null!;
    /// <summary>SQL: nvarchar(80) NULL.</summary>
    public string? SKUOrISBN { get; set; }
    /// <summary>SQL: int NOT NULL.</summary>
    public int Quantity { get; set; }
    /// <summary>SQL: decimal(19,4) NOT NULL.</summary>
    public decimal UnitPrice { get; set; }
    /// <summary>SQL: decimal(19,4) NOT NULL.</summary>
    public decimal LineTotal { get; set; }
    /// <summary>SQL: uniqueidentifier NOT NULL.</summary>
    public Guid TenantId { get; set; }
    /// <summary>SQL: bigint NOT NULL.</summary>
    public long StorefrontId { get; set; }
    /// <summary>SQL: char(3) NOT NULL.</summary>
    public string CurrencyCode { get; set; } = null!;

    // Navigation properties are CLR-only; map every relationship explicitly in Infrastructure.
    /// <summary>Principal navigation for FK_OrderItems_ListingTenant.</summary>
    public global::LibraryERP.Domain.Entities.Shop.ProductListing ProductListing { get; set; } = null!;
    /// <summary>Principal navigation for FK_OrderItems_OrderStorefrontCurrency.</summary>
    public global::LibraryERP.Domain.Entities.Shop.Order Order { get; set; } = null!;
}
