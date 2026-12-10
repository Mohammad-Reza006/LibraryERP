using LibraryERP.Domain.Common.Interfaces;
using LibraryERP.Domain.Enums.Platform;

namespace LibraryERP.Domain.Entities.Platform;

/// <summary>Domain entity mapped to SQL Server table [platform].[TenantSubscriptions].</summary>
public class TenantSubscription : ITenantOwned
{
    /// <summary>SQL primary key: TenantSubscriptionId.</summary>
    /// <summary>SQL: bigint NOT NULL; identity.</summary>
    public long TenantSubscriptionId { get; set; }
    /// <summary>SQL: uniqueidentifier NOT NULL.</summary>
    public Guid TenantId { get; set; }
    /// <summary>SQL: bigint NOT NULL.</summary>
    public long PlatformPlanId { get; set; }
    /// <summary>SQL: datetime2(3) NOT NULL.</summary>
    public DateTime StartsAtUtc { get; set; }
    /// <summary>SQL: datetime2(3) NULL.</summary>
    public DateTime? EndsAtUtc { get; set; }
    /// <summary>SQL: tinyint NOT NULL.</summary>
    public TenantSubscriptionStatus Status { get; set; }
    /// <summary>SQL: datetime2(3) NOT NULL.</summary>
    public DateTime CreatedAtUtc { get; set; }

    // Navigation properties are CLR-only; map every relationship explicitly in Infrastructure.
    /// <summary>Principal navigation for FK_TenantSubs_Tenant.</summary>
    public global::LibraryERP.Domain.Entities.Platform.Tenant Tenant { get; set; } = null!;
    /// <summary>Principal navigation for FK_TenantSubs_Plan.</summary>
    public global::LibraryERP.Domain.Entities.Platform.PlatformPlan PlatformPlan { get; set; } = null!;
}
