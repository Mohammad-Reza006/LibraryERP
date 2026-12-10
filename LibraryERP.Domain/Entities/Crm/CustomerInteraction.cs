using LibraryERP.Domain.Common.Interfaces;
using LibraryERP.Domain.Enums.Crm;

namespace LibraryERP.Domain.Entities.Crm;

/// <summary>Domain entity mapped to SQL Server table [crm].[CustomerInteractions].</summary>
public class CustomerInteraction : ITenantOwned
{
    /// <summary>SQL primary key: CustomerInteractionId.</summary>
    /// <summary>SQL: bigint NOT NULL; identity.</summary>
    public long CustomerInteractionId { get; set; }
    /// <summary>SQL: uniqueidentifier NOT NULL.</summary>
    public Guid TenantId { get; set; }
    /// <summary>SQL: bigint NOT NULL.</summary>
    public long CustomerProfileId { get; set; }
    /// <summary>SQL: uniqueidentifier NULL.</summary>
    public Guid? BranchId { get; set; }
    /// <summary>SQL: bigint NULL.</summary>
    public long? EmployeeProfileId { get; set; }
    /// <summary>SQL: tinyint NOT NULL.</summary>
    public CustomerInteractionType InteractionType { get; set; }
    /// <summary>SQL: nvarchar(200) NULL.</summary>
    public string? Subject { get; set; }
    /// <summary>SQL: nvarchar(max) NULL.</summary>
    public string? Notes { get; set; }
    /// <summary>SQL: datetime2(3) NOT NULL.</summary>
    public DateTime OccurredAtUtc { get; set; }

    // Navigation properties are CLR-only; map every relationship explicitly in Infrastructure.
    /// <summary>Principal navigation for FK_CustomerInteractions_Customer.</summary>
    public global::LibraryERP.Domain.Entities.Crm.CustomerProfile CustomerProfile { get; set; } = null!;
    /// <summary>Principal navigation for FK_CustomerInteractions_Branch.</summary>
    public global::LibraryERP.Domain.Entities.Organization.Branch? Branch { get; set; }
    /// <summary>Principal navigation for FK_CustomerInteractions_Employee.</summary>
    public global::LibraryERP.Domain.Entities.Staff.EmployeeProfile? EmployeeProfile { get; set; }
}
