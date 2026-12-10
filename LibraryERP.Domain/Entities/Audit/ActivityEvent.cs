using LibraryERP.Domain.Common.Interfaces;

namespace LibraryERP.Domain.Entities.Audit;

/// <summary>Domain entity mapped to SQL Server table [audit].[ActivityEvents].</summary>
public class ActivityEvent : IGlobalOrTenantScoped
{
    /// <summary>SQL primary key: ActivityEventId.</summary>
    /// <summary>SQL: bigint NOT NULL; identity.</summary>
    public long ActivityEventId { get; set; }
    /// <summary>SQL: uniqueidentifier NULL.</summary>
    public Guid? TenantId { get; set; }
    /// <summary>SQL: uniqueidentifier NULL.</summary>
    public Guid? UserId { get; set; }
    /// <summary>SQL: nvarchar(100) NOT NULL.</summary>
    public string EventType { get; set; } = null!;
    /// <summary>SQL: nvarchar(128) NULL.</summary>
    public string? EntitySchema { get; set; }
    /// <summary>SQL: nvarchar(128) NULL.</summary>
    public string? EntityName { get; set; }
    /// <summary>SQL: nvarchar(200) NULL.</summary>
    public string? EntityKey { get; set; }
    /// <summary>SQL: datetime2(3) NOT NULL.</summary>
    public DateTime OccurredAtUtc { get; set; }
    /// <summary>SQL: nvarchar(64) NULL.</summary>
    public string? IpAddress { get; set; }
    /// <summary>SQL: uniqueidentifier NULL.</summary>
    public Guid? CorrelationId { get; set; }
    /// <summary>SQL: nvarchar(max) NULL.</summary>
    public string? DetailsJson { get; set; }

    // Navigation properties are CLR-only; map every relationship explicitly in Infrastructure.
    /// <summary>Principal navigation for FK_ActivityEvents_Tenant.</summary>
    public global::LibraryERP.Domain.Entities.Platform.Tenant? Tenant { get; set; }
    /// <summary>Principal navigation for FK_ActivityEvents_User.</summary>
    public global::LibraryERP.Domain.Entities.Identity.User? User { get; set; }
    /// <summary>Principal navigation for FK_ActivityEvents_UserTenantAccess.</summary>
    public global::LibraryERP.Domain.Entities.Security.UserTenantAccess? UserTenantAccess { get; set; }
}
