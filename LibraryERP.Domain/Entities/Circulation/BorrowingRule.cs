using LibraryERP.Domain.Common.Interfaces;

namespace LibraryERP.Domain.Entities.Circulation;

/// <summary>Domain entity mapped to SQL Server table [circulation].[BorrowingRules].</summary>
public class BorrowingRule : ITenantOwned
{
    /// <summary>SQL primary key: BorrowingRuleId.</summary>
    /// <summary>SQL: bigint NOT NULL; identity.</summary>
    public long BorrowingRuleId { get; set; }
    /// <summary>SQL: uniqueidentifier NOT NULL.</summary>
    public Guid TenantId { get; set; }
    /// <summary>SQL: bigint NULL.</summary>
    public long? MembershipPlanId { get; set; }
    /// <summary>SQL: int NOT NULL.</summary>
    public int MaxActiveLoans { get; set; }
    /// <summary>SQL: int NOT NULL.</summary>
    public int LoanDurationDays { get; set; }
    /// <summary>SQL: int NOT NULL.</summary>
    public int MaxRenewals { get; set; }
    /// <summary>SQL: decimal(19,4) NOT NULL.</summary>
    public decimal FinePerDay { get; set; }
    /// <summary>SQL: char(3) NOT NULL.</summary>
    public string CurrencyCode { get; set; } = null!;
    /// <summary>SQL: bit NOT NULL.</summary>
    public bool IsActive { get; set; }

    // Navigation properties are CLR-only; map every relationship explicitly in Infrastructure.
    /// <summary>Principal navigation for FK_BorrowingRules_Tenant.</summary>
    public global::LibraryERP.Domain.Entities.Platform.Tenant Tenant { get; set; } = null!;
    /// <summary>Principal navigation for FK_BorrowingRules_Plan.</summary>
    public global::LibraryERP.Domain.Entities.Membership.MembershipPlan? MembershipPlan { get; set; }
}
