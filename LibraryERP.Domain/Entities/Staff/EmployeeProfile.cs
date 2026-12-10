using LibraryERP.Domain.Common.Interfaces;
using LibraryERP.Domain.Enums.Staff;

namespace LibraryERP.Domain.Entities.Staff;

/// <summary>Domain entity mapped to SQL Server table [staff].[EmployeeProfiles].</summary>
public class EmployeeProfile : ITenantOwned
{
    /// <summary>SQL primary key: EmployeeProfileId.</summary>
    /// <summary>SQL: bigint NOT NULL; identity.</summary>
    public long EmployeeProfileId { get; set; }
    /// <summary>SQL: uniqueidentifier NOT NULL.</summary>
    public Guid TenantId { get; set; }
    /// <summary>SQL: uniqueidentifier NOT NULL.</summary>
    public Guid UserId { get; set; }
    /// <summary>SQL: nvarchar(60) NOT NULL.</summary>
    public string EmployeeNumber { get; set; } = null!;
    /// <summary>SQL: nvarchar(100) NOT NULL.</summary>
    public string FirstName { get; set; } = null!;
    /// <summary>SQL: nvarchar(100) NOT NULL.</summary>
    public string LastName { get; set; } = null!;
    /// <summary>SQL: tinyint NOT NULL.</summary>
    public EmploymentStatus EmploymentStatus { get; set; }
    /// <summary>SQL: date NULL.</summary>
    public DateOnly? HireDate { get; set; }
    /// <summary>SQL: datetime2(3) NOT NULL.</summary>
    public DateTime CreatedAtUtc { get; set; }

    // Navigation properties are CLR-only; map every relationship explicitly in Infrastructure.
    /// <summary>Principal navigation for FK_EmployeeProfiles_Tenant.</summary>
    public global::LibraryERP.Domain.Entities.Platform.Tenant Tenant { get; set; } = null!;
    /// <summary>Principal navigation for FK_EmployeeProfiles_TenantAccess.</summary>
    public global::LibraryERP.Domain.Entities.Security.UserTenantAccess UserTenantAccess { get; set; } = null!;
    /// <summary>Collection navigation for FK_EmployeeBranch_Employee.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Staff.EmployeeBranchAssignment> EmployeeBranchAssignments { get; set; } = new List<global::LibraryERP.Domain.Entities.Staff.EmployeeBranchAssignment>();
    /// <summary>Collection navigation for FK_EmployeeSalary_Employee.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Finance.EmployeeSalaryRecord> EmployeeSalaryRecords { get; set; } = new List<global::LibraryERP.Domain.Entities.Finance.EmployeeSalaryRecord>();
    /// <summary>Collection navigation for FK_Payslips_Employee.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Finance.Payslip> Payslips { get; set; } = new List<global::LibraryERP.Domain.Entities.Finance.Payslip>();
    /// <summary>Collection navigation for FK_CustomerInteractions_Employee.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Crm.CustomerInteraction> CustomerInteractions { get; set; } = new List<global::LibraryERP.Domain.Entities.Crm.CustomerInteraction>();
    /// <summary>Collection navigation for FK_ServiceRequests_AssignedEmployee.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Crm.ServiceRequest> ServiceRequests { get; set; } = new List<global::LibraryERP.Domain.Entities.Crm.ServiceRequest>();
    /// <summary>Collection navigation for FK_Loans_CheckedOutByEmployee.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Circulation.Loan> Loans { get; set; } = new List<global::LibraryERP.Domain.Entities.Circulation.Loan>();
}
