using LibraryERP.Domain.Common.Interfaces;

namespace LibraryERP.Domain.Entities.Organization;

/// <summary>Domain entity mapped to SQL Server table [organization].[BranchServices].</summary>
public class BranchService : ITenantOwned
{
    /// <summary>SQL primary key: BranchServiceId.</summary>
    /// <summary>SQL: bigint NOT NULL; identity.</summary>
    public long BranchServiceId { get; set; }
    /// <summary>SQL: uniqueidentifier NOT NULL.</summary>
    public Guid TenantId { get; set; }
    /// <summary>SQL: uniqueidentifier NOT NULL.</summary>
    public Guid BranchId { get; set; }
    /// <summary>SQL: nvarchar(60) NOT NULL.</summary>
    public string ServiceCode { get; set; } = null!;
    /// <summary>SQL: bit NOT NULL.</summary>
    public bool IsEnabled { get; set; }
    /// <summary>SQL: nvarchar(max) NULL.</summary>
    public string? ConfigurationJson { get; set; }

    // Navigation properties are CLR-only; map every relationship explicitly in Infrastructure.
    /// <summary>Principal navigation for FK_BranchServices_Branch.</summary>
    public global::LibraryERP.Domain.Entities.Organization.Branch Branch { get; set; } = null!;
}
