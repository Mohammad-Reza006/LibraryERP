using LibraryERP.Domain.Common.Interfaces;

namespace LibraryERP.Domain.Entities.Notifications;

/// <summary>Domain entity mapped to SQL Server table [notifications].[UserNotifications].</summary>
public class UserNotification : ITenantOwned
{
    /// <summary>SQL primary key: UserNotificationId.</summary>
    /// <summary>SQL: bigint NOT NULL; identity.</summary>
    public long UserNotificationId { get; set; }
    /// <summary>SQL: uniqueidentifier NOT NULL.</summary>
    public Guid TenantId { get; set; }
    /// <summary>SQL: uniqueidentifier NOT NULL.</summary>
    public Guid UserId { get; set; }
    /// <summary>SQL: nvarchar(80) NOT NULL.</summary>
    public string NotificationType { get; set; } = null!;
    /// <summary>SQL: nvarchar(200) NOT NULL.</summary>
    public string Title { get; set; } = null!;
    /// <summary>SQL: nvarchar(1000) NULL.</summary>
    public string? Body { get; set; }
    /// <summary>SQL: nvarchar(max) NULL.</summary>
    public string? PayloadJson { get; set; }
    /// <summary>SQL: datetime2(3) NOT NULL.</summary>
    public DateTime CreatedAtUtc { get; set; }
    /// <summary>SQL: datetime2(3) NULL.</summary>
    public DateTime? ReadAtUtc { get; set; }

    // Navigation properties are CLR-only; map every relationship explicitly in Infrastructure.
    /// <summary>Principal navigation for FK_UserNotifications_Tenant.</summary>
    public global::LibraryERP.Domain.Entities.Platform.Tenant Tenant { get; set; } = null!;
    /// <summary>Principal navigation for FK_UserNotifications_TenantAccess.</summary>
    public global::LibraryERP.Domain.Entities.Security.UserTenantAccess RecipientTenantAccess { get; set; } = null!;
}
