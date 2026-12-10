namespace LibraryERP.Domain.Common.Interfaces;

/// <summary>Marks an entity that may be platform-global or tenant-scoped.</summary>
public interface IGlobalOrTenantScoped
{
    Guid? TenantId { get; set; }
}
