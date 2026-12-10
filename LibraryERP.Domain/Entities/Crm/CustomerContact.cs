using LibraryERP.Domain.Common.Interfaces;
using LibraryERP.Domain.Enums.Crm;

namespace LibraryERP.Domain.Entities.Crm;

/// <summary>Domain entity mapped to SQL Server table [crm].[CustomerContacts].</summary>
public class CustomerContact : ITenantOwned
{
    /// <summary>SQL primary key: CustomerContactId.</summary>
    /// <summary>SQL: bigint NOT NULL; identity.</summary>
    public long CustomerContactId { get; set; }
    /// <summary>SQL: uniqueidentifier NOT NULL.</summary>
    public Guid TenantId { get; set; }
    /// <summary>SQL: bigint NOT NULL.</summary>
    public long CustomerProfileId { get; set; }
    /// <summary>SQL: tinyint NOT NULL.</summary>
    public CustomerContactType ContactType { get; set; }
    /// <summary>SQL: nvarchar(300) NOT NULL.</summary>
    public string ContactValue { get; set; } = null!;
    /// <summary>SQL: bit NOT NULL.</summary>
    public bool IsPrimary { get; set; }
    /// <summary>SQL: bit NOT NULL.</summary>
    public bool IsVerified { get; set; }

    // Navigation properties are CLR-only; map every relationship explicitly in Infrastructure.
    /// <summary>Principal navigation for FK_CustomerContacts_Customer.</summary>
    public global::LibraryERP.Domain.Entities.Crm.CustomerProfile CustomerProfile { get; set; } = null!;
}
