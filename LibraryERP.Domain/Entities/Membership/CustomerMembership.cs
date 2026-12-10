using LibraryERP.Domain.Common.Interfaces;
using LibraryERP.Domain.Enums.Membership;

namespace LibraryERP.Domain.Entities.Membership;

/// <summary>Domain entity mapped to SQL Server table [membership].[CustomerMemberships].</summary>
public class CustomerMembership : ITenantOwned
{
    /// <summary>SQL primary key: CustomerMembershipId.</summary>
    /// <summary>SQL: bigint NOT NULL; identity.</summary>
    public long CustomerMembershipId { get; set; }
    /// <summary>SQL: uniqueidentifier NOT NULL.</summary>
    public Guid TenantId { get; set; }
    /// <summary>SQL: bigint NOT NULL.</summary>
    public long CustomerProfileId { get; set; }
    /// <summary>SQL: bigint NOT NULL.</summary>
    public long MembershipPlanId { get; set; }
    /// <summary>SQL: datetime2(3) NOT NULL.</summary>
    public DateTime StartsAtUtc { get; set; }
    /// <summary>SQL: datetime2(3) NOT NULL.</summary>
    public DateTime EndsAtUtc { get; set; }
    /// <summary>SQL: tinyint NOT NULL.</summary>
    public CustomerMembershipStatus Status { get; set; }
    /// <summary>SQL: datetime2(3) NOT NULL.</summary>
    public DateTime CreatedAtUtc { get; set; }

    // Navigation properties are CLR-only; map every relationship explicitly in Infrastructure.
    /// <summary>Principal navigation for FK_CustomerMemberships_Customer.</summary>
    public global::LibraryERP.Domain.Entities.Crm.CustomerProfile CustomerProfile { get; set; } = null!;
    /// <summary>Principal navigation for FK_CustomerMemberships_Plan.</summary>
    public global::LibraryERP.Domain.Entities.Membership.MembershipPlan MembershipPlan { get; set; } = null!;
}
