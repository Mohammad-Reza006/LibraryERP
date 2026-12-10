using LibraryERP.Domain.Common.Interfaces;

namespace LibraryERP.Domain.Entities.Finance;

/// <summary>Domain entity mapped to SQL Server table [finance].[Expenses].</summary>
public class Expense : ITenantOwned
{
    /// <summary>SQL primary key: ExpenseId.</summary>
    /// <summary>SQL: bigint NOT NULL; identity.</summary>
    public long ExpenseId { get; set; }
    /// <summary>SQL: uniqueidentifier NOT NULL.</summary>
    public Guid TenantId { get; set; }
    /// <summary>SQL: uniqueidentifier NULL.</summary>
    public Guid? BranchId { get; set; }
    /// <summary>SQL: nvarchar(300) NOT NULL.</summary>
    public string Description { get; set; } = null!;
    /// <summary>SQL: nvarchar(100) NOT NULL.</summary>
    public string Category { get; set; } = null!;
    /// <summary>SQL: decimal(19,4) NOT NULL.</summary>
    public decimal Amount { get; set; }
    /// <summary>SQL: char(3) NOT NULL.</summary>
    public string CurrencyCode { get; set; } = null!;
    /// <summary>SQL: date NOT NULL.</summary>
    public DateOnly ExpenseDate { get; set; }
    /// <summary>SQL: datetime2(3) NOT NULL.</summary>
    public DateTime RecordedAtUtc { get; set; }

    // Navigation properties are CLR-only; map every relationship explicitly in Infrastructure.
    /// <summary>Principal navigation for FK_Expenses_Tenant.</summary>
    public global::LibraryERP.Domain.Entities.Platform.Tenant Tenant { get; set; } = null!;
    /// <summary>Principal navigation for FK_Expenses_Branch.</summary>
    public global::LibraryERP.Domain.Entities.Organization.Branch? Branch { get; set; }
}
