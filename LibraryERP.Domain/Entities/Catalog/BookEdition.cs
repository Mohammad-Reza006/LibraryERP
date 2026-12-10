using LibraryERP.Domain.Common.Interfaces;

namespace LibraryERP.Domain.Entities.Catalog;

/// <summary>Domain entity mapped to SQL Server table [catalog].[BookEditions].</summary>
public class BookEdition
{
    /// <summary>SQL primary key: BookEditionId.</summary>
    /// <summary>SQL: bigint NOT NULL; identity.</summary>
    public long BookEditionId { get; set; }
    /// <summary>SQL: bigint NOT NULL.</summary>
    public long BookWorkId { get; set; }
    /// <summary>SQL: bigint NULL.</summary>
    public long? PublisherId { get; set; }
    /// <summary>SQL: nvarchar(50) NULL.</summary>
    public string? EditionNumber { get; set; }
    /// <summary>SQL: char(13) NULL.</summary>
    public string? ISBN13 { get; set; }
    /// <summary>SQL: smallint NULL.</summary>
    public short? PublicationYear { get; set; }
    /// <summary>SQL: nvarchar(10) NULL.</summary>
    public string? LanguageCode { get; set; }
    /// <summary>SQL: int NULL.</summary>
    public int? PageCount { get; set; }
    /// <summary>SQL: bigint NULL.</summary>
    public long? CoverFileId { get; set; }

    // Navigation properties are CLR-only; map every relationship explicitly in Infrastructure.
    /// <summary>Principal navigation for FK_BookEditions_Work.</summary>
    public global::LibraryERP.Domain.Entities.Catalog.BookWork BookWork { get; set; } = null!;
    /// <summary>Principal navigation for FK_BookEditions_Publisher.</summary>
    public global::LibraryERP.Domain.Entities.Catalog.Publisher? Publisher { get; set; }
    /// <summary>Principal navigation for FK_BookEditions_CoverFile.</summary>
    public global::LibraryERP.Domain.Entities.Files.FileAsset? CoverFile { get; set; }
    /// <summary>Collection navigation for FK_BookEditionCategories_Edition.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Catalog.BookEditionCategory> BookEditionCategories { get; set; } = new List<global::LibraryERP.Domain.Entities.Catalog.BookEditionCategory>();
    /// <summary>Collection navigation for FK_BookCopies_Edition.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Circulation.BookCopy> BookCopies { get; set; } = new List<global::LibraryERP.Domain.Entities.Circulation.BookCopy>();
    /// <summary>Collection navigation for FK_BookReservations_Edition.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Circulation.BookReservation> BookReservations { get; set; } = new List<global::LibraryERP.Domain.Entities.Circulation.BookReservation>();
    /// <summary>Collection navigation for FK_Products_BookEdition.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Inventory.Product> Products { get; set; } = new List<global::LibraryERP.Domain.Entities.Inventory.Product>();
}
