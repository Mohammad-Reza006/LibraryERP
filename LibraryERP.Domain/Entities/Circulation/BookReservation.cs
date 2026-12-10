using LibraryERP.Domain.Common.Interfaces;
using LibraryERP.Domain.Enums.Circulation;

namespace LibraryERP.Domain.Entities.Circulation;

/// <summary>Domain entity mapped to SQL Server table [circulation].[BookReservations].</summary>
public class BookReservation : ITenantOwned
{
    /// <summary>SQL primary key: BookReservationId.</summary>
    /// <summary>SQL: bigint NOT NULL; identity.</summary>
    public long BookReservationId { get; set; }
    /// <summary>SQL: uniqueidentifier NOT NULL.</summary>
    public Guid TenantId { get; set; }
    /// <summary>SQL: bigint NOT NULL.</summary>
    public long CustomerProfileId { get; set; }
    /// <summary>SQL: bigint NOT NULL.</summary>
    public long BookEditionId { get; set; }
    /// <summary>SQL: uniqueidentifier NOT NULL.</summary>
    public Guid PickupBranchId { get; set; }
    /// <summary>SQL: int NULL.</summary>
    public int? QueuePosition { get; set; }
    /// <summary>SQL: tinyint NOT NULL.</summary>
    public BookReservationStatus Status { get; set; }
    /// <summary>SQL: datetime2(3) NOT NULL.</summary>
    public DateTime RequestedAtUtc { get; set; }
    /// <summary>SQL: datetime2(3) NULL.</summary>
    public DateTime? ExpiresAtUtc { get; set; }

    // Navigation properties are CLR-only; map every relationship explicitly in Infrastructure.
    /// <summary>Principal navigation for FK_BookReservations_Customer.</summary>
    public global::LibraryERP.Domain.Entities.Crm.CustomerProfile CustomerProfile { get; set; } = null!;
    /// <summary>Principal navigation for FK_BookReservations_Edition.</summary>
    public global::LibraryERP.Domain.Entities.Catalog.BookEdition BookEdition { get; set; } = null!;
    /// <summary>Principal navigation for FK_BookReservations_Branch.</summary>
    public global::LibraryERP.Domain.Entities.Organization.Branch PickupBranch { get; set; } = null!;
}
