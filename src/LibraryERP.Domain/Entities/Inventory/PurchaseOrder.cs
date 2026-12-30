namespace LibraryERP.Domain.Entities.Inventory;

public class PurchaseOrder
{
    public int Id { get; set; }
    public int SupplierId { get; set; }
    public Supplier? Supplier { get; set; }
    public DateTime OrderedAtUtc { get; set; }
    public string? Status { get; set; }
    public decimal TotalAmount { get; set; }
    public byte[]? RowVersion { get; set; }

    public List<PurchaseOrderLine> Lines { get; set; } = new();
}