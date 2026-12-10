using LibraryERP.Domain.Common.Interfaces;

namespace LibraryERP.Domain.Entities.Security;

/// <summary>Domain entity mapped to SQL Server table [security].[RolePermissions].</summary>
public class RolePermission
{
    /// <summary>SQL primary key: RoleId, PermissionId.</summary>
    /// <summary>SQL: bigint NOT NULL.</summary>
    public long RoleId { get; set; }
    /// <summary>SQL: bigint NOT NULL.</summary>
    public long PermissionId { get; set; }

    // Navigation properties are CLR-only; map every relationship explicitly in Infrastructure.
    /// <summary>Principal navigation for FK_RolePermissions_Role.</summary>
    public global::LibraryERP.Domain.Entities.Security.Role Role { get; set; } = null!;
    /// <summary>Principal navigation for FK_RolePermissions_Permission.</summary>
    public global::LibraryERP.Domain.Entities.Security.Permission Permission { get; set; } = null!;
}
