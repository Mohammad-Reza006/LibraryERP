using LibraryERP.Domain.Enums;

namespace LibraryERP.Domain.Entities.Inventory;

// Inventory document header (receiving / issuing / transferring / adjusting).
public class InventoryDocument
{
    public int Id { get; set; }
    public InventoryDocumentType DocumentType { get; set; }
    public int WarehouseId { get; set; }
    public Warehouse? Warehouse { get; set; }
    public string? Reference { get; set; }
    public DateTime OccurredAtUtc { get; set; }
    public string? Notes { get; set; }
    public byte[]? RowVersion { get; set; }

    public List<InventoryDocumentLine> Lines { get; set; } = new();
}