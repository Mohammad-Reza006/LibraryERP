namespace LibraryERP.Domain.Entities.Catalog;

public class Author
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string? Bio { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public byte[]? RowVersion { get; set; }

    public List<BookWork> Works { get; set; } = new();
}