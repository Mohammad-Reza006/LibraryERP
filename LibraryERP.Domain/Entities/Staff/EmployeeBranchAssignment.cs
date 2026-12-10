using LibraryERP.Domain.Common.Interfaces;

namespace LibraryERP.Domain.Entities.Staff;

/// <summary>Domain entity mapped to SQL Server table [staff].[EmployeeBranchAssignments].</summary>
public class EmployeeBranchAssignment : ITenantOwned
{
    /// <summary>SQL primary key: EmployeeBranchAssignmentId.</summary>
    /// <summary>SQL: bigint NOT NULL; identity.</summary>
    public long EmployeeBranchAssignmentId { get; set; }
    /// <summary>SQL: uniqueidentifier NOT NULL.</summary>
    public Guid TenantId { get; set; }
    /// <summary>SQL: bigint NOT NULL.</summary>
    public long EmployeeProfileId { get; set; }
    /// <summary>SQL: uniqueidentifier NOT NULL.</summary>
    public Guid BranchId { get; set; }
    /// <summary>SQL: date NOT NULL.</summary>
    public DateOnly StartsOn { get; set; }
    /// <summary>SQL: date NULL.</summary>
    public DateOnly? EndsOn { get; set; }
    /// <summary>SQL: bit NOT NULL.</summary>
    public bool IsPrimary { get; set; }

    // Navigation properties are CLR-only; map every relationship explicitly in Infrastructure.
    /// <summary>Principal navigation for FK_EmployeeBranch_Employee.</summary>
    public global::LibraryERP.Domain.Entities.Staff.EmployeeProfile EmployeeProfile { get; set; } = null!;
    /// <summary>Principal navigation for FK_EmployeeBranch_Branch.</summary>
    public global::LibraryERP.Domain.Entities.Organization.Branch Branch { get; set; } = null!;
}
