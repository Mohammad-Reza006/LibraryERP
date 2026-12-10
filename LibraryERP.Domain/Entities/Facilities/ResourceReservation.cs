using LibraryERP.Domain.Common.Interfaces;
using LibraryERP.Domain.Enums.Facilities;

namespace LibraryERP.Domain.Entities.Facilities;

/// <summary>Domain entity mapped to SQL Server table [facilities].[ResourceReservations].</summary>
public class ResourceReservation : ITenantOwned
{
    /// <summary>SQL primary key: ResourceReservationId.</summary>
    /// <summary>SQL: bigint NOT NULL; identity.</summary>
    public long ResourceReservationId { get; set; }
    /// <summary>SQL: uniqueidentifier NOT NULL.</summary>
    public Guid TenantId { get; set; }
    /// <summary>SQL: bigint NOT NULL.</summary>
    public long ResourceId { get; set; }
    /// <summary>SQL: bigint NOT NULL.</summary>
    public long CustomerProfileId { get; set; }
    /// <summary>SQL: datetime2(3) NOT NULL.</summary>
    public DateTime StartsAtUtc { get; set; }
    /// <summary>SQL: datetime2(3) NOT NULL.</summary>
    public DateTime EndsAtUtc { get; set; }
    /// <summary>SQL: tinyint NOT NULL.</summary>
    public ResourceReservationStatus Status { get; set; }
    /// <summary>SQL: datetime2(3) NOT NULL.</summary>
    public DateTime CreatedAtUtc { get; set; }

    // Navigation properties are CLR-only; map every relationship explicitly in Infrastructure.
    /// <summary>Principal navigation for FK_ResourceReservations_Resource.</summary>
    public global::LibraryERP.Domain.Entities.Facilities.Resource Resource { get; set; } = null!;
    /// <summary>Principal navigation for FK_ResourceReservations_Customer.</summary>
    public global::LibraryERP.Domain.Entities.Crm.CustomerProfile CustomerProfile { get; set; } = null!;
}
