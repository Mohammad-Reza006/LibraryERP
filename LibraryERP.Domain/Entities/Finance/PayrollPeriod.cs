using LibraryERP.Domain.Common.Interfaces;
using LibraryERP.Domain.Enums.Finance;

namespace LibraryERP.Domain.Entities.Finance;

/// <summary>Domain entity mapped to SQL Server table [finance].[PayrollPeriods].</summary>
public class PayrollPeriod : ITenantOwned
{
    /// <summary>SQL primary key: PayrollPeriodId.</summary>
    /// <summary>SQL: bigint NOT NULL; identity.</summary>
    public long PayrollPeriodId { get; set; }
    /// <summary>SQL: uniqueidentifier NOT NULL.</summary>
    public Guid TenantId { get; set; }
    /// <summary>SQL: date NOT NULL.</summary>
    public DateOnly PeriodStart { get; set; }
    /// <summary>SQL: date NOT NULL.</summary>
    public DateOnly PeriodEnd { get; set; }
    /// <summary>SQL: tinyint NOT NULL.</summary>
    public PayrollPeriodStatus Status { get; set; }
    /// <summary>SQL: datetime2(3) NOT NULL.</summary>
    public DateTime CreatedAtUtc { get; set; }

    // Navigation properties are CLR-only; map every relationship explicitly in Infrastructure.
    /// <summary>Principal navigation for FK_PayrollPeriods_Tenant.</summary>
    public global::LibraryERP.Domain.Entities.Platform.Tenant Tenant { get; set; } = null!;
    /// <summary>Collection navigation for FK_Payslips_PeriodTenant.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Finance.Payslip> Payslips { get; set; } = new List<global::LibraryERP.Domain.Entities.Finance.Payslip>();
}
