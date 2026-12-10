using LibraryERP.Domain.Common.Interfaces;

namespace LibraryERP.Domain.Entities.Security;

/// <summary>Domain entity mapped to SQL Server table [security].[Roles].</summary>
public class Role : IGlobalOrTenantScoped
{
    /// <summary>SQL primary key: RoleId.</summary>
    /// <summary>SQL: bigint NOT NULL; identity.</summary>
    public long RoleId { get; set; }
    /// <summary>SQL: uniqueidentifier NULL.</summary>
    public Guid? TenantId { get; set; }
    /// <summary>SQL: nvarchar(80) NOT NULL.</summary>
    public string Code { get; set; } = null!;
    /// <summary>SQL: nvarchar(150) NOT NULL.</summary>
    public string Name { get; set; } = null!;
    /// <summary>SQL: nvarchar(500) NULL.</summary>
    public string? Description { get; set; }
    /// <summary>SQL: bit NOT NULL.</summary>
    public bool IsSystemRole { get; set; }

    // Navigation properties are CLR-only; map every relationship explicitly in Infrastructure.
    /// <summary>Principal navigation for FK_Roles_Tenant.</summary>
    public global::LibraryERP.Domain.Entities.Platform.Tenant? Tenant { get; set; }
    /// <summary>Collection navigation for FK_RolePermissions_Role.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Security.RolePermission> RolePermissions { get; set; } = new List<global::LibraryERP.Domain.Entities.Security.RolePermission>();
    /// <summary>Collection navigation for FK_UserRoleAssignments_Role.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Security.UserRoleAssignment> UserRoleAssignments { get; set; } = new List<global::LibraryERP.Domain.Entities.Security.UserRoleAssignment>();
}
