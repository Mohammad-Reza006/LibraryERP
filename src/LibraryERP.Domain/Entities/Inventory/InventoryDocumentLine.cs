namespace LibraryERP.Domain.Entities.Inventory;

public class InventoryDocumentLine
{
    public int Id { get; set; }
    public int InventoryDocumentId { get; set; }
    public InventoryDocument? InventoryDocument { get; set; }
    public int ProductId { get; set; }
    public Product? Product { get; set; }
    public int Quantity { get; set; }
    public decimal? UnitCost { get; set; }
}