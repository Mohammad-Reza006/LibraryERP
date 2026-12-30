namespace LibraryERP.Domain.Entities.Catalog;

public class Publisher
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Country { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public byte[]? RowVersion { get; set; }

    public List<BookEdition> Editions { get; set; } = new();
}