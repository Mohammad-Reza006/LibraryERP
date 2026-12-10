using LibraryERP.Domain.Common.Interfaces;

namespace LibraryERP.Domain.Entities.Finance;

/// <summary>Domain entity mapped to SQL Server table [finance].[EmployeeSalaryRecords].</summary>
public class EmployeeSalaryRecord : ITenantOwned
{
    /// <summary>SQL primary key: EmployeeSalaryRecordId.</summary>
    /// <summary>SQL: bigint NOT NULL; identity.</summary>
    public long EmployeeSalaryRecordId { get; set; }
    /// <summary>SQL: uniqueidentifier NOT NULL.</summary>
    public Guid TenantId { get; set; }
    /// <summary>SQL: bigint NOT NULL.</summary>
    public long EmployeeProfileId { get; set; }
    /// <summary>SQL: date NOT NULL.</summary>
    public DateOnly EffectiveFrom { get; set; }
    /// <summary>SQL: date NULL.</summary>
    public DateOnly? EffectiveTo { get; set; }
    /// <summary>SQL: decimal(19,4) NOT NULL.</summary>
    public decimal BaseSalary { get; set; }
    /// <summary>SQL: char(3) NOT NULL.</summary>
    public string CurrencyCode { get; set; } = null!;
    /// <summary>SQL: datetime2(3) NOT NULL.</summary>
    public DateTime CreatedAtUtc { get; set; }

    // Navigation properties are CLR-only; map every relationship explicitly in Infrastructure.
    /// <summary>Principal navigation for FK_EmployeeSalary_Employee.</summary>
    public global::LibraryERP.Domain.Entities.Staff.EmployeeProfile EmployeeProfile { get; set; } = null!;
}
