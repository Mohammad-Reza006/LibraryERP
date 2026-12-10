using LibraryERP.Domain.Common.Interfaces;
using LibraryERP.Domain.Enums.Inventory;

namespace LibraryERP.Domain.Entities.Inventory;

/// <summary>Domain entity mapped to SQL Server table [inventory].[Products].</summary>
public class Product : ITenantOwned
{
    /// <summary>SQL primary key: ProductId.</summary>
    /// <summary>SQL: bigint NOT NULL; identity.</summary>
    public long ProductId { get; set; }
    /// <summary>SQL: uniqueidentifier NOT NULL.</summary>
    public Guid TenantId { get; set; }
    /// <summary>SQL: nvarchar(80) NOT NULL.</summary>
    public string SKU { get; set; } = null!;
    /// <summary>SQL: nvarchar(200) NOT NULL.</summary>
    public string Name { get; set; } = null!;
    /// <summary>SQL: tinyint NOT NULL.</summary>
    public ProductType ProductType { get; set; }
    /// <summary>SQL: nvarchar(30) NOT NULL.</summary>
    public string UnitOfMeasure { get; set; } = null!;
    /// <summary>SQL: bit NOT NULL.</summary>
    public bool IsActive { get; set; }
    /// <summary>SQL: bigint NULL.</summary>
    public long? BookEditionId { get; set; }

    // Navigation properties are CLR-only; map every relationship explicitly in Infrastructure.
    /// <summary>Principal navigation for FK_Products_Tenant.</summary>
    public global::LibraryERP.Domain.Entities.Platform.Tenant Tenant { get; set; } = null!;
    /// <summary>Principal navigation for FK_Products_BookEdition.</summary>
    public global::LibraryERP.Domain.Entities.Catalog.BookEdition? BookEdition { get; set; }
    /// <summary>Collection navigation for FK_StockBalances_Product.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Inventory.StockBalance> StockBalances { get; set; } = new List<global::LibraryERP.Domain.Entities.Inventory.StockBalance>();
    /// <summary>Collection navigation for FK_StockMovements_Product.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Inventory.StockMovement> StockMovements { get; set; } = new List<global::LibraryERP.Domain.Entities.Inventory.StockMovement>();
    /// <summary>Collection navigation for FK_ProductListings_Product.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Shop.ProductListing> ProductListings { get; set; } = new List<global::LibraryERP.Domain.Entities.Shop.ProductListing>();
}
