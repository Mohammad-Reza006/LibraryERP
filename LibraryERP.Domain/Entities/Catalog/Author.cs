using LibraryERP.Domain.Common.Interfaces;

namespace LibraryERP.Domain.Entities.Catalog;

/// <summary>Domain entity mapped to SQL Server table [catalog].[Authors].</summary>
public class Author
{
    /// <summary>SQL primary key: AuthorId.</summary>
    /// <summary>SQL: bigint NOT NULL; identity.</summary>
    public long AuthorId { get; set; }
    /// <summary>SQL: nvarchar(200) NOT NULL.</summary>
    public string DisplayName { get; set; } = null!;

    // Navigation properties are CLR-only; map every relationship explicitly in Infrastructure.
    /// <summary>Collection navigation for FK_BookWorkAuthors_Author.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Catalog.BookWorkAuthor> BookWorkAuthors { get; set; } = new List<global::LibraryERP.Domain.Entities.Catalog.BookWorkAuthor>();
}
