namespace LibraryERP.Domain.Entities.Inventory;

public class Supplier
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? ContactName { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public DateTime CreatedAtUtc { get; set; }
    public byte[]? RowVersion { get; set; }

    public List<PurchaseOrder> PurchaseOrders { get; set; } = new();
}