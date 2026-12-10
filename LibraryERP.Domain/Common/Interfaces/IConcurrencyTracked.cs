namespace LibraryERP.Domain.Common.Interfaces;

/// <summary>Marks an entity carrying a SQL Server rowversion concurrency token.</summary>
public interface IConcurrencyTracked
{
    byte[] RowVersion { get; set; }
}
