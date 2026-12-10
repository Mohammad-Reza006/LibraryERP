using LibraryERP.Domain.Common.Interfaces;

namespace LibraryERP.Domain.Entities.Catalog;

/// <summary>Domain entity mapped to SQL Server table [catalog].[BookWorkAuthors].</summary>
public class BookWorkAuthor
{
    /// <summary>SQL primary key: BookWorkId, AuthorId.</summary>
    /// <summary>SQL: bigint NOT NULL.</summary>
    public long BookWorkId { get; set; }
    /// <summary>SQL: bigint NOT NULL.</summary>
    public long AuthorId { get; set; }
    /// <summary>SQL: smallint NOT NULL.</summary>
    public short AuthorOrder { get; set; }

    // Navigation properties are CLR-only; map every relationship explicitly in Infrastructure.
    /// <summary>Principal navigation for FK_BookWorkAuthors_Work.</summary>
    public global::LibraryERP.Domain.Entities.Catalog.BookWork BookWork { get; set; } = null!;
    /// <summary>Principal navigation for FK_BookWorkAuthors_Author.</summary>
    public global::LibraryERP.Domain.Entities.Catalog.Author Author { get; set; } = null!;
}
