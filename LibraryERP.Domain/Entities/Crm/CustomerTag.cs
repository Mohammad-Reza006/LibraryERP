using LibraryERP.Domain.Common.Interfaces;

namespace LibraryERP.Domain.Entities.Crm;

/// <summary>Domain entity mapped to SQL Server table [crm].[CustomerTags].</summary>
public class CustomerTag : ITenantOwned
{
    /// <summary>SQL primary key: CustomerTagId.</summary>
    /// <summary>SQL: bigint NOT NULL; identity.</summary>
    public long CustomerTagId { get; set; }
    /// <summary>SQL: uniqueidentifier NOT NULL.</summary>
    public Guid TenantId { get; set; }
    /// <summary>SQL: nvarchar(80) NOT NULL.</summary>
    public string Name { get; set; } = null!;
    /// <summary>SQL: char(7) NULL.</summary>
    public string? ColorHex { get; set; }

    // Navigation properties are CLR-only; map every relationship explicitly in Infrastructure.
    /// <summary>Principal navigation for FK_CustomerTags_Tenant.</summary>
    public global::LibraryERP.Domain.Entities.Platform.Tenant Tenant { get; set; } = null!;
    /// <summary>Collection navigation for FK_CustomerTagAssignments_TagTenant.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Crm.CustomerTagAssignment> CustomerTagAssignments { get; set; } = new List<global::LibraryERP.Domain.Entities.Crm.CustomerTagAssignment>();
}
