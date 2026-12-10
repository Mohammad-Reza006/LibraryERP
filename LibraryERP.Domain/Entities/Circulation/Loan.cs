using LibraryERP.Domain.Common.Interfaces;
using LibraryERP.Domain.Enums.Circulation;

namespace LibraryERP.Domain.Entities.Circulation;

/// <summary>Domain entity mapped to SQL Server table [circulation].[Loans].</summary>
public class Loan : ITenantOwned, IConcurrencyTracked
{
    /// <summary>SQL primary key: LoanId.</summary>
    /// <summary>SQL: bigint NOT NULL; identity.</summary>
    public long LoanId { get; set; }
    /// <summary>SQL: uniqueidentifier NOT NULL.</summary>
    public Guid TenantId { get; set; }
    /// <summary>SQL: uniqueidentifier NOT NULL.</summary>
    public Guid BranchId { get; set; }
    /// <summary>SQL: bigint NOT NULL.</summary>
    public long BookCopyId { get; set; }
    /// <summary>SQL: bigint NOT NULL.</summary>
    public long CustomerProfileId { get; set; }
    /// <summary>SQL: bigint NULL.</summary>
    public long? CheckedOutByEmployeeId { get; set; }
    /// <summary>SQL: datetime2(3) NOT NULL.</summary>
    public DateTime CheckedOutAtUtc { get; set; }
    /// <summary>SQL: datetime2(3) NOT NULL.</summary>
    public DateTime DueAtUtc { get; set; }
    /// <summary>SQL: datetime2(3) NULL.</summary>
    public DateTime? ReturnedAtUtc { get; set; }
    /// <summary>SQL: uniqueidentifier NULL.</summary>
    public Guid? ReturnedToBranchId { get; set; }
    /// <summary>SQL: tinyint NOT NULL.</summary>
    public LoanStatus LoanStatus { get; set; }
    /// <summary>SQL: rowversion NOT NULL; rowversion.</summary>
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();

    // Navigation properties are CLR-only; map every relationship explicitly in Infrastructure.
    /// <summary>Principal navigation for FK_Loans_Copy.</summary>
    public global::LibraryERP.Domain.Entities.Circulation.BookCopy BookCopy { get; set; } = null!;
    /// <summary>Principal navigation for FK_Loans_Customer.</summary>
    public global::LibraryERP.Domain.Entities.Crm.CustomerProfile CustomerProfile { get; set; } = null!;
    /// <summary>Principal navigation for FK_Loans_Branch.</summary>
    public global::LibraryERP.Domain.Entities.Organization.Branch Branch { get; set; } = null!;
    /// <summary>Principal navigation for FK_Loans_ReturnBranch.</summary>
    public global::LibraryERP.Domain.Entities.Organization.Branch? ReturnedToBranch { get; set; }
    /// <summary>Principal navigation for FK_Loans_CheckedOutByEmployee.</summary>
    public global::LibraryERP.Domain.Entities.Staff.EmployeeProfile? CheckedOutByEmployee { get; set; }
}
