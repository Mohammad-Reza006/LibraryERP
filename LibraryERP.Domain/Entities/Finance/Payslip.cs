using LibraryERP.Domain.Common.Interfaces;
using LibraryERP.Domain.Enums.Finance;

namespace LibraryERP.Domain.Entities.Finance;

/// <summary>Domain entity mapped to SQL Server table [finance].[Payslips].</summary>
public class Payslip : ITenantOwned
{
    /// <summary>SQL primary key: PayslipId.</summary>
    /// <summary>SQL: bigint NOT NULL; identity.</summary>
    public long PayslipId { get; set; }
    /// <summary>SQL: uniqueidentifier NOT NULL.</summary>
    public Guid TenantId { get; set; }
    /// <summary>SQL: bigint NOT NULL.</summary>
    public long PayrollPeriodId { get; set; }
    /// <summary>SQL: bigint NOT NULL.</summary>
    public long EmployeeProfileId { get; set; }
    /// <summary>SQL: decimal(19,4) NOT NULL.</summary>
    public decimal GrossPay { get; set; }
    /// <summary>SQL: decimal(19,4) NOT NULL.</summary>
    public decimal Deductions { get; set; }
    /// <summary>SQL: decimal(19,4) NOT NULL.</summary>
    public decimal NetPay { get; set; }
    /// <summary>SQL: char(3) NOT NULL.</summary>
    public string CurrencyCode { get; set; } = null!;
    /// <summary>SQL: tinyint NOT NULL.</summary>
    public PayslipStatus Status { get; set; }
    /// <summary>SQL: datetime2(3) NULL.</summary>
    public DateTime? PaidAtUtc { get; set; }

    // Navigation properties are CLR-only; map every relationship explicitly in Infrastructure.
    /// <summary>Principal navigation for FK_Payslips_Employee.</summary>
    public global::LibraryERP.Domain.Entities.Staff.EmployeeProfile EmployeeProfile { get; set; } = null!;
    /// <summary>Principal navigation for FK_Payslips_PeriodTenant.</summary>
    public global::LibraryERP.Domain.Entities.Finance.PayrollPeriod PayrollPeriod { get; set; } = null!;
}
