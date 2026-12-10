using LibraryERP.Domain.Common.Interfaces;

namespace LibraryERP.Domain.Entities.Inventory;

/// <summary>Domain entity mapped to SQL Server table [inventory].[Suppliers].</summary>
public class Supplier : ITenantOwned
{
    /// <summary>SQL primary key: SupplierId.</summary>
    /// <summary>SQL: bigint NOT NULL; identity.</summary>
    public long SupplierId { get; set; }
    /// <summary>SQL: uniqueidentifier NOT NULL.</summary>
    public Guid TenantId { get; set; }
    /// <summary>SQL: nvarchar(200) NOT NULL.</summary>
    public string Name { get; set; } = null!;
    /// <summary>SQL: nvarchar(40) NULL.</summary>
    public string? Phone { get; set; }
    /// <summary>SQL: nvarchar(254) NULL.</summary>
    public string? Email { get; set; }
    /// <summary>SQL: bit NOT NULL.</summary>
    public bool IsActive { get; set; }

    // Navigation properties are CLR-only; map every relationship explicitly in Infrastructure.
    /// <summary>Principal navigation for FK_Suppliers_Tenant.</summary>
    public global::LibraryERP.Domain.Entities.Platform.Tenant Tenant { get; set; } = null!;
}
