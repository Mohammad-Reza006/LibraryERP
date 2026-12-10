namespace LibraryERP.Domain.Common.Interfaces;

/// <summary>Marks an entity whose data belongs to exactly one tenant.</summary>
public interface ITenantOwned
{
    Guid TenantId { get; set; }
}
