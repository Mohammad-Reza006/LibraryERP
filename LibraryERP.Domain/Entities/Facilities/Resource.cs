using LibraryERP.Domain.Common.Interfaces;

namespace LibraryERP.Domain.Entities.Facilities;

/// <summary>Domain entity mapped to SQL Server table [facilities].[Resources].</summary>
public class Resource : ITenantOwned
{
    /// <summary>SQL primary key: ResourceId.</summary>
    /// <summary>SQL: bigint NOT NULL; identity.</summary>
    public long ResourceId { get; set; }
    /// <summary>SQL: uniqueidentifier NOT NULL.</summary>
    public Guid TenantId { get; set; }
    /// <summary>SQL: uniqueidentifier NOT NULL.</summary>
    public Guid BranchId { get; set; }
    /// <summary>SQL: nvarchar(80) NOT NULL.</summary>
    public string ResourceType { get; set; } = null!;
    /// <summary>SQL: nvarchar(80) NOT NULL.</summary>
    public string ResourceCode { get; set; } = null!;
    /// <summary>SQL: nvarchar(150) NOT NULL.</summary>
    public string Name { get; set; } = null!;
    /// <summary>SQL: int NULL.</summary>
    public int? Capacity { get; set; }
    /// <summary>SQL: bit NOT NULL.</summary>
    public bool IsReservable { get; set; }
    /// <summary>SQL: bit NOT NULL.</summary>
    public bool IsActive { get; set; }

    // Navigation properties are CLR-only; map every relationship explicitly in Infrastructure.
    /// <summary>Principal navigation for FK_Resources_Branch.</summary>
    public global::LibraryERP.Domain.Entities.Organization.Branch Branch { get; set; } = null!;
    /// <summary>Collection navigation for FK_ResourceReservations_Resource.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Facilities.ResourceReservation> ResourceReservations { get; set; } = new List<global::LibraryERP.Domain.Entities.Facilities.ResourceReservation>();
}
