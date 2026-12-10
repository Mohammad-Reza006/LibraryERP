using LibraryERP.Domain.Common.Interfaces;

namespace LibraryERP.Domain.Entities.Crm;

/// <summary>Domain entity mapped to SQL Server table [crm].[CustomerTagAssignments].</summary>
public class CustomerTagAssignment : ITenantOwned
{
    /// <summary>SQL primary key: CustomerProfileId, CustomerTagId.</summary>
    /// <summary>SQL: bigint NOT NULL.</summary>
    public long CustomerProfileId { get; set; }
    /// <summary>SQL: bigint NOT NULL.</summary>
    public long CustomerTagId { get; set; }
    /// <summary>SQL: uniqueidentifier NOT NULL.</summary>
    public Guid TenantId { get; set; }

    // Navigation properties are CLR-only; map every relationship explicitly in Infrastructure.
    /// <summary>Principal navigation for FK_CustomerTagAssignments_CustomerTenant.</summary>
    public global::LibraryERP.Domain.Entities.Crm.CustomerProfile CustomerProfile { get; set; } = null!;
    /// <summary>Principal navigation for FK_CustomerTagAssignments_TagTenant.</summary>
    public global::LibraryERP.Domain.Entities.Crm.CustomerTag CustomerTag { get; set; } = null!;
}
