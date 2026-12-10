namespace LibraryERP.Domain.Common.Interfaces;

/// <summary>Marks an entity that uses the database IsDeleted flag.</summary>
public interface ISoftDeletable
{
    bool IsDeleted { get; set; }
}
