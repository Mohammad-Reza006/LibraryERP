using LibraryERP.Domain.Common.Interfaces;

namespace LibraryERP.Domain.Entities.Catalog;

/// <summary>Domain entity mapped to SQL Server table [catalog].[Publishers].</summary>
public class Publisher
{
    /// <summary>SQL primary key: PublisherId.</summary>
    /// <summary>SQL: bigint NOT NULL; identity.</summary>
    public long PublisherId { get; set; }
    /// <summary>SQL: nvarchar(200) NOT NULL.</summary>
    public string Name { get; set; } = null!;
    /// <summary>SQL: char(2) NULL.</summary>
    public string? CountryCode { get; set; }

    // Navigation properties are CLR-only; map every relationship explicitly in Infrastructure.
    /// <summary>Collection navigation for FK_BookEditions_Publisher.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Catalog.BookEdition> BookEditions { get; set; } = new List<global::LibraryERP.Domain.Entities.Catalog.BookEdition>();
}
