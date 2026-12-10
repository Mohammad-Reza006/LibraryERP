using LibraryERP.Domain.Common.Interfaces;

namespace LibraryERP.Domain.Entities.Membership;

/// <summary>Domain entity mapped to SQL Server table [membership].[MembershipPlans].</summary>
public class MembershipPlan : ITenantOwned
{
    /// <summary>SQL primary key: MembershipPlanId.</summary>
    /// <summary>SQL: bigint NOT NULL; identity.</summary>
    public long MembershipPlanId { get; set; }
    /// <summary>SQL: uniqueidentifier NOT NULL.</summary>
    public Guid TenantId { get; set; }
    /// <summary>SQL: nvarchar(150) NOT NULL.</summary>
    public string Name { get; set; } = null!;
    /// <summary>SQL: nvarchar(1000) NULL.</summary>
    public string? Description { get; set; }
    /// <summary>SQL: int NOT NULL.</summary>
    public int DurationDays { get; set; }
    /// <summary>SQL: decimal(19,4) NOT NULL.</summary>
    public decimal Price { get; set; }
    /// <summary>SQL: char(3) NOT NULL.</summary>
    public string CurrencyCode { get; set; } = null!;
    /// <summary>SQL: bit NOT NULL.</summary>
    public bool IsActive { get; set; }

    // Navigation properties are CLR-only; map every relationship explicitly in Infrastructure.
    /// <summary>Principal navigation for FK_MembershipPlans_Tenant.</summary>
    public global::LibraryERP.Domain.Entities.Platform.Tenant Tenant { get; set; } = null!;
    /// <summary>Collection navigation for FK_CustomerMemberships_Plan.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Membership.CustomerMembership> CustomerMemberships { get; set; } = new List<global::LibraryERP.Domain.Entities.Membership.CustomerMembership>();
    /// <summary>Collection navigation for FK_BorrowingRules_Plan.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Circulation.BorrowingRule> BorrowingRules { get; set; } = new List<global::LibraryERP.Domain.Entities.Circulation.BorrowingRule>();
}
