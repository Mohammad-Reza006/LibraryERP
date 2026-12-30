namespace LibraryERP.Domain.Entities.Inventory;

public class Product
{
    public int Id { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal UnitPrice { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public byte[]? RowVersion { get; set; }

    public List<StockBalance> Balances { get; set; } = new();
    public List<StockMovement> Movements { get; set; } = new();
}