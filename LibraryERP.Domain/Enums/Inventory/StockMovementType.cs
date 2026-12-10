namespace LibraryERP.Domain.Enums.Inventory;

/// <summary>Byte-backed code mapping for inventory.StockMovements.MovementType in LibraryERP v0.4.</summary>
public enum StockMovementType : byte
{
    Receipt = 1,
    Sale = 2,
    CustomerReturn = 3,
    Reservation = 4,
    ReservationRelease = 5,
    AdjustmentIncrease = 6,
    AdjustmentDecrease = 7,
    TransferIn = 8,
    TransferOut = 9,
    WriteOff = 10,
}
