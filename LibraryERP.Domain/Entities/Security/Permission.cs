using LibraryERP.Domain.Common.Interfaces;

namespace LibraryERP.Domain.Entities.Security;

/// <summary>Domain entity mapped to SQL Server table [security].[Permissions].</summary>
public class Permission
{
    /// <summary>SQL primary key: PermissionId.</summary>
    /// <summary>SQL: bigint NOT NULL; identity.</summary>
    public long PermissionId { get; set; }
    /// <summary>SQL: nvarchar(150) NOT NULL.</summary>
    public string Code { get; set; } = null!;
    /// <summary>SQL: nvarchar(500) NULL.</summary>
    public string? Description { get; set; }

    // Navigation properties are CLR-only; map every relationship explicitly in Infrastructure.
    /// <summary>Collection navigation for FK_RolePermissions_Permission.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Security.RolePermission> RolePermissions { get; set; } = new List<global::LibraryERP.Domain.Entities.Security.RolePermission>();
}
