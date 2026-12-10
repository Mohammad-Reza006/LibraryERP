using LibraryERP.Domain.Common.Interfaces;
using LibraryERP.Domain.Enums.Inventory;

namespace LibraryERP.Domain.Entities.Inventory;

/// <summary>Domain entity mapped to SQL Server table [inventory].[StockMovements].</summary>
public class StockMovement : ITenantOwned
{
    /// <summary>SQL primary key: StockMovementId.</summary>
    /// <summary>SQL: bigint NOT NULL; identity.</summary>
    public long StockMovementId { get; set; }
    /// <summary>SQL: uniqueidentifier NOT NULL.</summary>
    public Guid TenantId { get; set; }
    /// <summary>SQL: bigint NOT NULL.</summary>
    public long WarehouseId { get; set; }
    /// <summary>SQL: bigint NOT NULL.</summary>
    public long ProductId { get; set; }
    /// <summary>SQL: tinyint NOT NULL.</summary>
    public StockMovementType MovementType { get; set; }
    /// <summary>SQL: decimal(19,4) NOT NULL.</summary>
    public decimal Quantity { get; set; }
    /// <summary>SQL: nvarchar(50) NULL.</summary>
    public string? ReferenceType { get; set; }
    /// <summary>SQL: nvarchar(100) NULL.</summary>
    public string? ReferenceId { get; set; }
    /// <summary>SQL: datetime2(3) NOT NULL.</summary>
    public DateTime OccurredAtUtc { get; set; }
    /// <summary>SQL: uniqueidentifier NULL.</summary>
    public Guid? CreatedByUserId { get; set; }
    /// <summary>SQL: nvarchar(500) NULL.</summary>
    public string? Notes { get; set; }

    // Navigation properties are CLR-only; map every relationship explicitly in Infrastructure.
    /// <summary>Principal navigation for FK_StockMovements_Warehouse.</summary>
    public global::LibraryERP.Domain.Entities.Inventory.Warehouse Warehouse { get; set; } = null!;
    /// <summary>Principal navigation for FK_StockMovements_Product.</summary>
    public global::LibraryERP.Domain.Entities.Inventory.Product Product { get; set; } = null!;
    /// <summary>Principal navigation for FK_StockMovements_TenantAccess.</summary>
    public global::LibraryERP.Domain.Entities.Security.UserTenantAccess? CreatorTenantAccess { get; set; }
}
