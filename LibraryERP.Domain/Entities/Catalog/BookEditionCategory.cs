using LibraryERP.Domain.Common.Interfaces;

namespace LibraryERP.Domain.Entities.Catalog;

/// <summary>Domain entity mapped to SQL Server table [catalog].[BookEditionCategories].</summary>
public class BookEditionCategory
{
    /// <summary>SQL primary key: BookEditionId, CategoryId.</summary>
    /// <summary>SQL: bigint NOT NULL.</summary>
    public long BookEditionId { get; set; }
    /// <summary>SQL: bigint NOT NULL.</summary>
    public long CategoryId { get; set; }

    // Navigation properties are CLR-only; map every relationship explicitly in Infrastructure.
    /// <summary>Principal navigation for FK_BookEditionCategories_Edition.</summary>
    public global::LibraryERP.Domain.Entities.Catalog.BookEdition BookEdition { get; set; } = null!;
    /// <summary>Principal navigation for FK_BookEditionCategories_Category.</summary>
    public global::LibraryERP.Domain.Entities.Catalog.Category Category { get; set; } = null!;
}
