using LibraryERP.Domain.Common.Interfaces;

namespace LibraryERP.Domain.Entities.Catalog;

/// <summary>Domain entity mapped to SQL Server table [catalog].[Categories].</summary>
public class Category
{
    /// <summary>SQL primary key: CategoryId.</summary>
    /// <summary>SQL: bigint NOT NULL; identity.</summary>
    public long CategoryId { get; set; }
    /// <summary>SQL: bigint NULL.</summary>
    public long? ParentCategoryId { get; set; }
    /// <summary>SQL: nvarchar(150) NOT NULL.</summary>
    public string Name { get; set; } = null!;

    // Navigation properties are CLR-only; map every relationship explicitly in Infrastructure.
    /// <summary>Principal navigation for FK_Categories_Parent.</summary>
    public global::LibraryERP.Domain.Entities.Catalog.Category? ParentCategory { get; set; }
    /// <summary>Collection navigation for FK_Categories_Parent.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Catalog.Category> Categories { get; set; } = new List<global::LibraryERP.Domain.Entities.Catalog.Category>();
    /// <summary>Collection navigation for FK_BookEditionCategories_Category.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Catalog.BookEditionCategory> BookEditionCategories { get; set; } = new List<global::LibraryERP.Domain.Entities.Catalog.BookEditionCategory>();
}
