using LibraryERP.Domain.Common.Interfaces;
using LibraryERP.Domain.Enums.Circulation;

namespace LibraryERP.Domain.Entities.Circulation;

/// <summary>Domain entity mapped to SQL Server table [circulation].[BookCopies].</summary>
public class BookCopy : ITenantOwned, ISoftDeletable, IConcurrencyTracked
{
    /// <summary>SQL primary key: BookCopyId.</summary>
    /// <summary>SQL: bigint NOT NULL; identity.</summary>
    public long BookCopyId { get; set; }
    /// <summary>SQL: uniqueidentifier NOT NULL.</summary>
    public Guid TenantId { get; set; }
    /// <summary>SQL: uniqueidentifier NOT NULL.</summary>
    public Guid BranchId { get; set; }
    /// <summary>SQL: bigint NOT NULL.</summary>
    public long BookEditionId { get; set; }
    /// <summary>SQL: nvarchar(100) NOT NULL.</summary>
    public string Barcode { get; set; } = null!;
    /// <summary>SQL: date NULL.</summary>
    public DateOnly? AcquisitionDate { get; set; }
    /// <summary>SQL: decimal(19,4) NULL.</summary>
    public decimal? AcquisitionCost { get; set; }
    /// <summary>SQL: tinyint NOT NULL.</summary>
    public BookCopyCondition ConditionStatus { get; set; }
    /// <summary>SQL: tinyint NOT NULL.</summary>
    public BookCopyCirculationStatus CirculationStatus { get; set; }
    /// <summary>SQL: bit NOT NULL.</summary>
    public bool IsDeleted { get; set; }
    /// <summary>SQL: rowversion NOT NULL; rowversion.</summary>
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();

    // Navigation properties are CLR-only; map every relationship explicitly in Infrastructure.
    /// <summary>Principal navigation for FK_BookCopies_Branch.</summary>
    public global::LibraryERP.Domain.Entities.Organization.Branch Branch { get; set; } = null!;
    /// <summary>Principal navigation for FK_BookCopies_Edition.</summary>
    public global::LibraryERP.Domain.Entities.Catalog.BookEdition BookEdition { get; set; } = null!;
    /// <summary>Collection navigation for FK_Loans_Copy.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Circulation.Loan> Loans { get; set; } = new List<global::LibraryERP.Domain.Entities.Circulation.Loan>();
}
