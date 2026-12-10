using LibraryERP.Domain.Common.Interfaces;

namespace LibraryERP.Domain.Entities.Shop;

/// <summary>Domain entity mapped to SQL Server table [shop].[Storefronts].</summary>
public class Storefront : ITenantOwned
{
    /// <summary>SQL primary key: StorefrontId.</summary>
    /// <summary>SQL: bigint NOT NULL; identity.</summary>
    public long StorefrontId { get; set; }
    /// <summary>SQL: uniqueidentifier NOT NULL.</summary>
    public Guid TenantId { get; set; }
    /// <summary>SQL: nvarchar(150) NOT NULL.</summary>
    public string Name { get; set; } = null!;
    /// <summary>SQL: bit NOT NULL.</summary>
    public bool IsActive { get; set; }

    // Navigation properties are CLR-only; map every relationship explicitly in Infrastructure.
    /// <summary>Principal navigation for FK_Storefronts_Tenant.</summary>
    public global::LibraryERP.Domain.Entities.Platform.Tenant Tenant { get; set; } = null!;
    /// <summary>Collection navigation for FK_ProductListings_Storefront.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Shop.ProductListing> ProductListings { get; set; } = new List<global::LibraryERP.Domain.Entities.Shop.ProductListing>();
    /// <summary>Collection navigation for FK_Carts_StorefrontTenant.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Shop.Cart> Carts { get; set; } = new List<global::LibraryERP.Domain.Entities.Shop.Cart>();
    /// <summary>Collection navigation for FK_Orders_StorefrontTenant.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Shop.Order> Orders { get; set; } = new List<global::LibraryERP.Domain.Entities.Shop.Order>();
}
