using LibraryERP.Domain.Common.Interfaces;

namespace LibraryERP.Domain.Entities.Identity;

/// <summary>Domain entity mapped to SQL Server table [identity].[Users].</summary>
public class User : IConcurrencyTracked
{
    /// <summary>SQL primary key: UserId.</summary>
    /// <summary>SQL: uniqueidentifier NOT NULL.</summary>
    public Guid UserId { get; set; }
    /// <summary>SQL: nvarchar(254) NULL.</summary>
    public string? Email { get; set; }
    /// <summary>SQL: nvarchar(40) NULL.</summary>
    public string? PhoneNumber { get; set; }
    /// <summary>SQL: nvarchar(100) NOT NULL.</summary>
    public string UserName { get; set; } = null!;
    /// <summary>SQL: nvarchar(500) NULL.</summary>
    public string? PasswordHash { get; set; }
    /// <summary>SQL: bit NOT NULL.</summary>
    public bool EmailConfirmed { get; set; }
    /// <summary>SQL: bit NOT NULL.</summary>
    public bool PhoneConfirmed { get; set; }
    /// <summary>SQL: bit NOT NULL.</summary>
    public bool IsActive { get; set; }
    /// <summary>SQL: datetime2(3) NOT NULL.</summary>
    public DateTime CreatedAtUtc { get; set; }
    /// <summary>SQL: datetime2(3) NULL.</summary>
    public DateTime? LastLoginAtUtc { get; set; }
    /// <summary>SQL: rowversion NOT NULL; rowversion.</summary>
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();

    // Navigation properties are CLR-only; map every relationship explicitly in Infrastructure.
    /// <summary>Collection navigation for FK_UserTenantAccess_User.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Security.UserTenantAccess> UserTenantAccess { get; set; } = new List<global::LibraryERP.Domain.Entities.Security.UserTenantAccess>();
    /// <summary>Collection navigation for FK_FileAssets_Uploader.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Files.FileAsset> FileAssets { get; set; } = new List<global::LibraryERP.Domain.Entities.Files.FileAsset>();
    /// <summary>Collection navigation for FK_ActivityEvents_User.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Audit.ActivityEvent> ActivityEvents { get; set; } = new List<global::LibraryERP.Domain.Entities.Audit.ActivityEvent>();
}
