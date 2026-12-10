using LibraryERP.Domain.Common.Interfaces;

namespace LibraryERP.Domain.Entities.Inventory;

/// <summary>Domain entity mapped to SQL Server table [inventory].[Warehouses].</summary>
public class Warehouse : ITenantOwned
{
    /// <summary>SQL primary key: WarehouseId.</summary>
    /// <summary>SQL: bigint NOT NULL; identity.</summary>
    public long WarehouseId { get; set; }
    /// <summary>SQL: uniqueidentifier NOT NULL.</summary>
    public Guid TenantId { get; set; }
    /// <summary>SQL: uniqueidentifier NOT NULL.</summary>
    public Guid BranchId { get; set; }
    /// <summary>SQL: nvarchar(50) NOT NULL.</summary>
    public string Code { get; set; } = null!;
    /// <summary>SQL: nvarchar(150) NOT NULL.</summary>
    public string Name { get; set; } = null!;
    /// <summary>SQL: bit NOT NULL.</summary>
    public bool IsActive { get; set; }

    // Navigation properties are CLR-only; map every relationship explicitly in Infrastructure.
    /// <summary>Principal navigation for FK_Warehouses_Branch.</summary>
    public global::LibraryERP.Domain.Entities.Organization.Branch Branch { get; set; } = null!;
    /// <summary>Collection navigation for FK_StockBalances_Warehouse.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Inventory.StockBalance> StockBalances { get; set; } = new List<global::LibraryERP.Domain.Entities.Inventory.StockBalance>();
    /// <summary>Collection navigation for FK_StockMovements_Warehouse.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Inventory.StockMovement> StockMovements { get; set; } = new List<global::LibraryERP.Domain.Entities.Inventory.StockMovement>();
}
