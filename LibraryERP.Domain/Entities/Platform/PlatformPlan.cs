using LibraryERP.Domain.Common.Interfaces;

namespace LibraryERP.Domain.Entities.Platform;

/// <summary>Domain entity mapped to SQL Server table [platform].[PlatformPlans].</summary>
public class PlatformPlan
{
    /// <summary>SQL primary key: PlatformPlanId.</summary>
    /// <summary>SQL: bigint NOT NULL; identity.</summary>
    public long PlatformPlanId { get; set; }
    /// <summary>SQL: nvarchar(50) NOT NULL.</summary>
    public string Code { get; set; } = null!;
    /// <summary>SQL: nvarchar(150) NOT NULL.</summary>
    public string Name { get; set; } = null!;
    /// <summary>SQL: nvarchar(1000) NULL.</summary>
    public string? Description { get; set; }
    /// <summary>SQL: bit NOT NULL.</summary>
    public bool IsActive { get; set; }

    // Navigation properties are CLR-only; map every relationship explicitly in Infrastructure.
    /// <summary>Collection navigation for FK_TenantSubs_Plan.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Platform.TenantSubscription> TenantSubscriptions { get; set; } = new List<global::LibraryERP.Domain.Entities.Platform.TenantSubscription>();
}
