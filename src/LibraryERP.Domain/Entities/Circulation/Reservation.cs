using LibraryERP.Domain.Entities.Catalog;
using LibraryERP.Domain.Enums;

namespace LibraryERP.Domain.Entities.Circulation;

public class Reservation
{
    public int Id { get; set; }
    public int WorkId { get; set; }
    public BookWork? Work { get; set; }
    public int EditionId { get; set; }
    public BookEdition? Edition { get; set; }
    public int MemberId { get; set; }
    public Member? Member { get; set; }
    public DateTime ReservedAtUtc { get; set; }
    public int QueuePosition { get; set; }
    public ReservationStatus Status { get; set; } = ReservationStatus.Waiting;
    public DateTime? FulfilledAtUtc { get; set; }
    public byte[]? RowVersion { get; set; }
}