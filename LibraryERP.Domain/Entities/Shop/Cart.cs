using LibraryERP.Domain.Common.Interfaces;
using LibraryERP.Domain.Enums.Shop;

namespace LibraryERP.Domain.Entities.Shop;

/// <summary>Domain entity mapped to SQL Server table [shop].[Carts].</summary>
public class Cart : ITenantOwned
{
    /// <summary>SQL primary key: CartId.</summary>
    /// <summary>SQL: bigint NOT NULL; identity.</summary>
    public long CartId { get; set; }
    /// <summary>SQL: uniqueidentifier NOT NULL.</summary>
    public Guid TenantId { get; set; }
    /// <summary>SQL: bigint NOT NULL.</summary>
    public long CustomerProfileId { get; set; }
    /// <summary>SQL: tinyint NOT NULL.</summary>
    public CartStatus Status { get; set; }
    /// <summary>SQL: datetime2(3) NOT NULL.</summary>
    public DateTime CreatedAtUtc { get; set; }
    /// <summary>SQL: datetime2(3) NULL.</summary>
    public DateTime? ExpiresAtUtc { get; set; }
    /// <summary>SQL: bigint NOT NULL.</summary>
    public long StorefrontId { get; set; }
    /// <summary>SQL: char(3) NOT NULL.</summary>
    public string CurrencyCode { get; set; } = null!;

    // Navigation properties are CLR-only; map every relationship explicitly in Infrastructure.
    /// <summary>Principal navigation for FK_Carts_Customer.</summary>
    public global::LibraryERP.Domain.Entities.Crm.CustomerProfile CustomerProfile { get; set; } = null!;
    /// <summary>Principal navigation for FK_Carts_StorefrontTenant.</summary>
    public global::LibraryERP.Domain.Entities.Shop.Storefront Storefront { get; set; } = null!;
    /// <summary>Collection navigation for FK_CartItems_CartStorefrontCurrency.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Shop.CartItem> CartItems { get; set; } = new List<global::LibraryERP.Domain.Entities.Shop.CartItem>();
}
