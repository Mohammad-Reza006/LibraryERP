using LibraryERP.Domain.Common.Interfaces;

namespace LibraryERP.Domain.Entities.Security;

/// <summary>Domain entity mapped to SQL Server table [security].[UserTenantAccess].</summary>
public class UserTenantAccess : ITenantOwned
{
    /// <summary>SQL primary key: UserTenantAccessId.</summary>
    /// <summary>SQL: bigint NOT NULL; identity.</summary>
    public long UserTenantAccessId { get; set; }
    /// <summary>SQL: uniqueidentifier NOT NULL.</summary>
    public Guid UserId { get; set; }
    /// <summary>SQL: uniqueidentifier NOT NULL.</summary>
    public Guid TenantId { get; set; }
    /// <summary>SQL: bit NOT NULL.</summary>
    public bool IsActive { get; set; }
    /// <summary>SQL: datetime2(3) NOT NULL.</summary>
    public DateTime JoinedAtUtc { get; set; }

    // Navigation properties are CLR-only; map every relationship explicitly in Infrastructure.
    /// <summary>Principal navigation for FK_UserTenantAccess_User.</summary>
    public global::LibraryERP.Domain.Entities.Identity.User User { get; set; } = null!;
    /// <summary>Principal navigation for FK_UserTenantAccess_Tenant.</summary>
    public global::LibraryERP.Domain.Entities.Platform.Tenant Tenant { get; set; } = null!;
    /// <summary>Collection navigation for FK_UserRoleAssignments_TenantAccess.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Security.UserRoleAssignment> UserRoleAssignments { get; set; } = new List<global::LibraryERP.Domain.Entities.Security.UserRoleAssignment>();
    /// <summary>Collection navigation for FK_EmployeeProfiles_TenantAccess.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Staff.EmployeeProfile> EmployeeProfiles { get; set; } = new List<global::LibraryERP.Domain.Entities.Staff.EmployeeProfile>();
    /// <summary>Collection navigation for FK_CustomerProfiles_TenantAccess.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Crm.CustomerProfile> CustomerProfiles { get; set; } = new List<global::LibraryERP.Domain.Entities.Crm.CustomerProfile>();
    /// <summary>Collection navigation for FK_Conversations_CreatorTenantAccess.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Messaging.Conversation> Conversations { get; set; } = new List<global::LibraryERP.Domain.Entities.Messaging.Conversation>();
    /// <summary>Collection navigation for FK_ConversationParticipants_TenantAccess.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Messaging.ConversationParticipant> ConversationParticipants { get; set; } = new List<global::LibraryERP.Domain.Entities.Messaging.ConversationParticipant>();
    /// <summary>Collection navigation for FK_UserNotifications_TenantAccess.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Notifications.UserNotification> UserNotifications { get; set; } = new List<global::LibraryERP.Domain.Entities.Notifications.UserNotification>();
    /// <summary>Collection navigation for FK_StockMovements_TenantAccess.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Inventory.StockMovement> StockMovements { get; set; } = new List<global::LibraryERP.Domain.Entities.Inventory.StockMovement>();
    /// <summary>Collection navigation for FK_DeviceCommands_TenantAccess.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Devices.DeviceCommand> DeviceCommands { get; set; } = new List<global::LibraryERP.Domain.Entities.Devices.DeviceCommand>();
    /// <summary>Collection navigation for FK_SecurityIncidents_ReviewerTenantAccess.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Devices.SecurityIncident> SecurityIncidents { get; set; } = new List<global::LibraryERP.Domain.Entities.Devices.SecurityIncident>();
    /// <summary>Collection navigation for FK_FileAssets_UploaderTenantAccess.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Files.FileAsset> FileAssets { get; set; } = new List<global::LibraryERP.Domain.Entities.Files.FileAsset>();
    /// <summary>Collection navigation for FK_ActivityEvents_UserTenantAccess.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Audit.ActivityEvent> ActivityEvents { get; set; } = new List<global::LibraryERP.Domain.Entities.Audit.ActivityEvent>();
}
