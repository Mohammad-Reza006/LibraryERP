using LibraryERP.Domain.Common.Interfaces;

namespace LibraryERP.Domain.Entities.Crm;

/// <summary>Domain entity mapped to SQL Server table [crm].[CustomerAddresses].</summary>
public class CustomerAddress : ITenantOwned
{
    /// <summary>SQL primary key: CustomerAddressId.</summary>
    /// <summary>SQL: bigint NOT NULL; identity.</summary>
    public long CustomerAddressId { get; set; }
    /// <summary>SQL: uniqueidentifier NOT NULL.</summary>
    public Guid TenantId { get; set; }
    /// <summary>SQL: bigint NOT NULL.</summary>
    public long CustomerProfileId { get; set; }
    /// <summary>SQL: nvarchar(80) NULL.</summary>
    public string? AddressLabel { get; set; }
    /// <summary>SQL: nvarchar(500) NOT NULL.</summary>
    public string AddressLine { get; set; } = null!;
    /// <summary>SQL: nvarchar(100) NOT NULL.</summary>
    public string City { get; set; } = null!;
    /// <summary>SQL: nvarchar(100) NULL.</summary>
    public string? Region { get; set; }
    /// <summary>SQL: nvarchar(30) NULL.</summary>
    public string? PostalCode { get; set; }
    /// <summary>SQL: char(2) NOT NULL.</summary>
    public string CountryCode { get; set; } = null!;
    /// <summary>SQL: bit NOT NULL.</summary>
    public bool IsDefault { get; set; }

    // Navigation properties are CLR-only; map every relationship explicitly in Infrastructure.
    /// <summary>Principal navigation for FK_CustomerAddresses_Customer.</summary>
    public global::LibraryERP.Domain.Entities.Crm.CustomerProfile CustomerProfile { get; set; } = null!;
}
