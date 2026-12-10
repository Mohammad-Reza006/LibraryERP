namespace LibraryERP.Domain.Enums.Facilities;

/// <summary>Byte-backed code mapping for facilities.ResourceReservations.Status in LibraryERP v0.4.</summary>
public enum ResourceReservationStatus : byte
{
    Pending = 1,
    Confirmed = 2,
    CheckedIn = 3,
    Completed = 4,
    Cancelled = 5,
    NoShow = 6,
}
