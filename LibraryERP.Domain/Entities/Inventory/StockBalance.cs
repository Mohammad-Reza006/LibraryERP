using LibraryERP.Domain.Common.Interfaces;

namespace LibraryERP.Domain.Entities.Inventory;

/// <summary>Domain entity mapped to SQL Server table [inventory].[StockBalances].</summary>
public class StockBalance : ITenantOwned, IConcurrencyTracked
{
    /// <summary>SQL primary key: StockBalanceId.</summary>
    /// <summary>SQL: bigint NOT NULL; identity.</summary>
    public long StockBalanceId { get; set; }
    /// <summary>SQL: uniqueidentifier NOT NULL.</summary>
    public Guid TenantId { get; set; }
    /// <summary>SQL: bigint NOT NULL.</summary>
    public long WarehouseId { get; set; }
    /// <summary>SQL: bigint NOT NULL.</summary>
    public long ProductId { get; set; }
    /// <summary>SQL: decimal(19,4) NOT NULL.</summary>
    public decimal QuantityOnHand { get; set; }
    /// <summary>SQL: decimal(19,4) NOT NULL.</summary>
    public decimal QuantityReserved { get; set; }
    /// <summary>SQL: rowversion NOT NULL; rowversion.</summary>
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();

    // Navigation properties are CLR-only; map every relationship explicitly in Infrastructure.
    /// <summary>Principal navigation for FK_StockBalances_Warehouse.</summary>
    public global::LibraryERP.Domain.Entities.Inventory.Warehouse Warehouse { get; set; } = null!;
    /// <summary>Principal navigation for FK_StockBalances_Product.</summary>
    public global::LibraryERP.Domain.Entities.Inventory.Product Product { get; set; } = null!;
}
