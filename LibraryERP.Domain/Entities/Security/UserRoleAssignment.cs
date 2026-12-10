using LibraryERP.Domain.Common.Interfaces;

namespace LibraryERP.Domain.Entities.Security;

/// <summary>Domain entity mapped to SQL Server table [security].[UserRoleAssignments].</summary>
public class UserRoleAssignment : ITenantOwned
{
    /// <summary>SQL primary key: UserRoleAssignmentId.</summary>
    /// <summary>SQL: bigint NOT NULL; identity.</summary>
    public long UserRoleAssignmentId { get; set; }
    /// <summary>SQL: uniqueidentifier NOT NULL.</summary>
    public Guid UserId { get; set; }
    /// <summary>SQL: uniqueidentifier NOT NULL.</summary>
    public Guid TenantId { get; set; }
    /// <summary>SQL: uniqueidentifier NULL.</summary>
    public Guid? BranchId { get; set; }
    /// <summary>SQL: bigint NOT NULL.</summary>
    public long RoleId { get; set; }
    /// <summary>SQL: datetime2(3) NOT NULL.</summary>
    public DateTime AssignedAtUtc { get; set; }
    /// <summary>SQL: datetime2(3) NULL.</summary>
    public DateTime? ExpiresAtUtc { get; set; }

    // Navigation properties are CLR-only; map every relationship explicitly in Infrastructure.
    /// <summary>Principal navigation for FK_UserRoleAssignments_Tenant.</summary>
    public global::LibraryERP.Domain.Entities.Platform.Tenant Tenant { get; set; } = null!;
    /// <summary>Principal navigation for FK_UserRoleAssignments_Branch.</summary>
    public global::LibraryERP.Domain.Entities.Organization.Branch? Branch { get; set; }
    /// <summary>Principal navigation for FK_UserRoleAssignments_Role.</summary>
    public global::LibraryERP.Domain.Entities.Security.Role Role { get; set; } = null!;
    /// <summary>Principal navigation for FK_UserRoleAssignments_TenantAccess.</summary>
    public global::LibraryERP.Domain.Entities.Security.UserTenantAccess UserTenantAccess { get; set; } = null!;
}
