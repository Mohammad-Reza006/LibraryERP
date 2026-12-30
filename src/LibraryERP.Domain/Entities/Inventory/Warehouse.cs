namespace LibraryERP.Domain.Entities.Inventory;

public class Warehouse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Location { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAtUtc { get; set; }
    public byte[]? RowVersion { get; set; }

    public List<StockBalance> Balances { get; set; } = new();
    public List<StockMovement> Movements { get; set; } = new();
}