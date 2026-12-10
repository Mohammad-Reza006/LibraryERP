namespace LibraryERP.Domain.Enums.Circulation;

/// <summary>Byte-backed code mapping for circulation.BookReservations.Status in LibraryERP v0.4.</summary>
public enum BookReservationStatus : byte
{
    Waiting = 1,
    ReadyForPickup = 2,
    Fulfilled = 3,
    Cancelled = 4,
    Expired = 5,
}
