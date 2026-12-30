namespace LibraryERP.Domain.Entities.Catalog;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int? ParentId { get; set; }
    public Category? Parent { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public byte[]? RowVersion { get; set; }

    public List<Category> Children { get; set; } = new();
    public List<BookWork> Works { get; set; } = new();
}