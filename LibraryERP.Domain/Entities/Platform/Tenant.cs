using LibraryERP.Domain.Common.Interfaces;

namespace LibraryERP.Domain.Entities.Platform;

/// <summary>Domain entity mapped to SQL Server table [platform].[Tenants].</summary>
public class Tenant : ITenantOwned, ISoftDeletable
{
    /// <summary>SQL primary key: TenantId.</summary>
    /// <summary>SQL: uniqueidentifier NOT NULL.</summary>
    public Guid TenantId { get; set; }
    /// <summary>SQL: nvarchar(50) NOT NULL.</summary>
    public string TenantCode { get; set; } = null!;
    /// <summary>SQL: nvarchar(200) NOT NULL.</summary>
    public string Name { get; set; } = null!;
    /// <summary>SQL: nvarchar(250) NULL.</summary>
    public string? LegalName { get; set; }
    /// <summary>SQL: char(2) NOT NULL.</summary>
    public string CountryCode { get; set; } = null!;
    /// <summary>SQL: char(3) NOT NULL.</summary>
    public string DefaultCurrency { get; set; } = null!;
    /// <summary>SQL: nvarchar(100) NOT NULL.</summary>
    public string DefaultTimeZoneId { get; set; } = null!;
    /// <summary>SQL: tinyint NOT NULL.</summary>
    public byte Status { get; set; }
    /// <summary>SQL: datetime2(3) NOT NULL.</summary>
    public DateTime CreatedAtUtc { get; set; }
    /// <summary>SQL: datetime2(3) NULL.</summary>
    public DateTime? UpdatedAtUtc { get; set; }
    /// <summary>SQL: bit NOT NULL.</summary>
    public bool IsDeleted { get; set; }

    // Navigation properties are CLR-only; map every relationship explicitly in Infrastructure.
    /// <summary>Collection navigation for FK_TenantSubs_Tenant.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Platform.TenantSubscription> TenantSubscriptions { get; set; } = new List<global::LibraryERP.Domain.Entities.Platform.TenantSubscription>();
    /// <summary>Collection navigation for FK_Branches_Tenant.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Organization.Branch> Branches { get; set; } = new List<global::LibraryERP.Domain.Entities.Organization.Branch>();
    /// <summary>Collection navigation for FK_TenantSettings_Tenant.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Organization.TenantSetting> TenantSettings { get; set; } = new List<global::LibraryERP.Domain.Entities.Organization.TenantSetting>();
    /// <summary>Collection navigation for FK_UserTenantAccess_Tenant.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Security.UserTenantAccess> UserTenantAccess { get; set; } = new List<global::LibraryERP.Domain.Entities.Security.UserTenantAccess>();
    /// <summary>Collection navigation for FK_UserRoleAssignments_Tenant.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Security.UserRoleAssignment> UserRoleAssignments { get; set; } = new List<global::LibraryERP.Domain.Entities.Security.UserRoleAssignment>();
    /// <summary>Collection navigation for FK_EmployeeProfiles_Tenant.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Staff.EmployeeProfile> EmployeeProfiles { get; set; } = new List<global::LibraryERP.Domain.Entities.Staff.EmployeeProfile>();
    /// <summary>Collection navigation for FK_CustomerProfiles_Tenant.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Crm.CustomerProfile> CustomerProfiles { get; set; } = new List<global::LibraryERP.Domain.Entities.Crm.CustomerProfile>();
    /// <summary>Collection navigation for FK_CustomerTags_Tenant.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Crm.CustomerTag> CustomerTags { get; set; } = new List<global::LibraryERP.Domain.Entities.Crm.CustomerTag>();
    /// <summary>Collection navigation for FK_MembershipPlans_Tenant.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Membership.MembershipPlan> MembershipPlans { get; set; } = new List<global::LibraryERP.Domain.Entities.Membership.MembershipPlan>();
    /// <summary>Collection navigation for FK_BorrowingRules_Tenant.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Circulation.BorrowingRule> BorrowingRules { get; set; } = new List<global::LibraryERP.Domain.Entities.Circulation.BorrowingRule>();
    /// <summary>Collection navigation for FK_Products_Tenant.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Inventory.Product> Products { get; set; } = new List<global::LibraryERP.Domain.Entities.Inventory.Product>();
    /// <summary>Collection navigation for FK_Suppliers_Tenant.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Inventory.Supplier> Suppliers { get; set; } = new List<global::LibraryERP.Domain.Entities.Inventory.Supplier>();
    /// <summary>Collection navigation for FK_Storefronts_Tenant.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Shop.Storefront> Storefronts { get; set; } = new List<global::LibraryERP.Domain.Entities.Shop.Storefront>();
    /// <summary>Collection navigation for FK_Invoices_Tenant.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Finance.Invoice> Invoices { get; set; } = new List<global::LibraryERP.Domain.Entities.Finance.Invoice>();
    /// <summary>Collection navigation for FK_Payments_Tenant.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Finance.Payment> Payments { get; set; } = new List<global::LibraryERP.Domain.Entities.Finance.Payment>();
    /// <summary>Collection navigation for FK_Refunds_Tenant.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Finance.Refund> Refunds { get; set; } = new List<global::LibraryERP.Domain.Entities.Finance.Refund>();
    /// <summary>Collection navigation for FK_Expenses_Tenant.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Finance.Expense> Expenses { get; set; } = new List<global::LibraryERP.Domain.Entities.Finance.Expense>();
    /// <summary>Collection navigation for FK_PayrollPeriods_Tenant.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Finance.PayrollPeriod> PayrollPeriods { get; set; } = new List<global::LibraryERP.Domain.Entities.Finance.PayrollPeriod>();
    /// <summary>Collection navigation for FK_Conversations_Tenant.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Messaging.Conversation> Conversations { get; set; } = new List<global::LibraryERP.Domain.Entities.Messaging.Conversation>();
    /// <summary>Collection navigation for FK_UserNotifications_Tenant.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Notifications.UserNotification> UserNotifications { get; set; } = new List<global::LibraryERP.Domain.Entities.Notifications.UserNotification>();
    /// <summary>Collection navigation for FK_FileAssets_Tenant.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Files.FileAsset> FileAssets { get; set; } = new List<global::LibraryERP.Domain.Entities.Files.FileAsset>();
    /// <summary>Collection navigation for FK_ActivityEvents_Tenant.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Audit.ActivityEvent> ActivityEvents { get; set; } = new List<global::LibraryERP.Domain.Entities.Audit.ActivityEvent>();
    /// <summary>Collection navigation for FK_Roles_Tenant.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Security.Role> Roles { get; set; } = new List<global::LibraryERP.Domain.Entities.Security.Role>();
}
