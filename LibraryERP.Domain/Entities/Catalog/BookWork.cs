using LibraryERP.Domain.Common.Interfaces;

namespace LibraryERP.Domain.Entities.Catalog;

/// <summary>Domain entity mapped to SQL Server table [catalog].[BookWorks].</summary>
public class BookWork
{
    /// <summary>SQL primary key: BookWorkId.</summary>
    /// <summary>SQL: bigint NOT NULL; identity.</summary>
    public long BookWorkId { get; set; }
    /// <summary>SQL: nvarchar(500) NOT NULL.</summary>
    public string Title { get; set; } = null!;
    /// <summary>SQL: nvarchar(500) NULL.</summary>
    public string? Subtitle { get; set; }
    /// <summary>SQL: nvarchar(max) NULL.</summary>
    public string? Description { get; set; }
    /// <summary>SQL: nvarchar(10) NULL.</summary>
    public string? OriginalLanguageCode { get; set; }
    /// <summary>SQL: datetime2(3) NOT NULL.</summary>
    public DateTime CreatedAtUtc { get; set; }

    // Navigation properties are CLR-only; map every relationship explicitly in Infrastructure.
    /// <summary>Collection navigation for FK_BookWorkAuthors_Work.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Catalog.BookWorkAuthor> BookWorkAuthors { get; set; } = new List<global::LibraryERP.Domain.Entities.Catalog.BookWorkAuthor>();
    /// <summary>Collection navigation for FK_BookEditions_Work.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Catalog.BookEdition> BookEditions { get; set; } = new List<global::LibraryERP.Domain.Entities.Catalog.BookEdition>();
}
