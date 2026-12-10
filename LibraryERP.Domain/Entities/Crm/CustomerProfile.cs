using LibraryERP.Domain.Common.Interfaces;
using LibraryERP.Domain.Enums.Crm;

namespace LibraryERP.Domain.Entities.Crm;

/// <summary>Domain entity mapped to SQL Server table [crm].[CustomerProfiles].</summary>
public class CustomerProfile : ITenantOwned, ISoftDeletable, IConcurrencyTracked
{
    /// <summary>SQL primary key: CustomerProfileId.</summary>
    /// <summary>SQL: bigint NOT NULL; identity.</summary>
    public long CustomerProfileId { get; set; }
    /// <summary>SQL: uniqueidentifier NOT NULL.</summary>
    public Guid TenantId { get; set; }
    /// <summary>SQL: uniqueidentifier NULL.</summary>
    public Guid? UserId { get; set; }
    /// <summary>SQL: nvarchar(60) NOT NULL.</summary>
    public string CustomerNumber { get; set; } = null!;
    /// <summary>SQL: nvarchar(100) NOT NULL.</summary>
    public string FirstName { get; set; } = null!;
    /// <summary>SQL: nvarchar(100) NOT NULL.</summary>
    public string LastName { get; set; } = null!;
    /// <summary>SQL: date NULL.</summary>
    public DateOnly? DateOfBirth { get; set; }
    /// <summary>SQL: nvarchar(10) NULL.</summary>
    public string? PreferredLanguageCode { get; set; }
    /// <summary>SQL: tinyint NOT NULL.</summary>
    public CustomerStatus Status { get; set; }
    /// <summary>SQL: datetime2(3) NOT NULL.</summary>
    public DateTime CreatedAtUtc { get; set; }
    /// <summary>SQL: datetime2(3) NULL.</summary>
    public DateTime? UpdatedAtUtc { get; set; }
    /// <summary>SQL: bit NOT NULL.</summary>
    public bool IsDeleted { get; set; }
    /// <summary>SQL: rowversion NOT NULL; rowversion.</summary>
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();
    /// <summary>SQL: nvarchar(100) NULL.</summary>
    public string? NationalIN { get; set; }
    /// <summary>SQL: tinyint NOT NULL.</summary>
    public Gender Gender { get; set; }
    /// <summary>SQL: nvarchar(max) NULL.</summary>
    public string? Notes { get; set; }

    // Navigation properties are CLR-only; map every relationship explicitly in Infrastructure.
    /// <summary>Principal navigation for FK_CustomerProfiles_Tenant.</summary>
    public global::LibraryERP.Domain.Entities.Platform.Tenant Tenant { get; set; } = null!;
    /// <summary>Principal navigation for FK_CustomerProfiles_TenantAccess.</summary>
    public global::LibraryERP.Domain.Entities.Security.UserTenantAccess? UserTenantAccess { get; set; }
    /// <summary>Collection navigation for FK_CustomerContacts_Customer.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Crm.CustomerContact> CustomerContacts { get; set; } = new List<global::LibraryERP.Domain.Entities.Crm.CustomerContact>();
    /// <summary>Collection navigation for FK_CustomerAddresses_Customer.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Crm.CustomerAddress> CustomerAddresses { get; set; } = new List<global::LibraryERP.Domain.Entities.Crm.CustomerAddress>();
    /// <summary>Collection navigation for FK_CustomerInteractions_Customer.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Crm.CustomerInteraction> CustomerInteractions { get; set; } = new List<global::LibraryERP.Domain.Entities.Crm.CustomerInteraction>();
    /// <summary>Collection navigation for FK_ServiceRequests_Customer.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Crm.ServiceRequest> ServiceRequests { get; set; } = new List<global::LibraryERP.Domain.Entities.Crm.ServiceRequest>();
    /// <summary>Collection navigation for FK_CustomerMemberships_Customer.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Membership.CustomerMembership> CustomerMemberships { get; set; } = new List<global::LibraryERP.Domain.Entities.Membership.CustomerMembership>();
    /// <summary>Collection navigation for FK_Loans_Customer.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Circulation.Loan> Loans { get; set; } = new List<global::LibraryERP.Domain.Entities.Circulation.Loan>();
    /// <summary>Collection navigation for FK_BookReservations_Customer.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Circulation.BookReservation> BookReservations { get; set; } = new List<global::LibraryERP.Domain.Entities.Circulation.BookReservation>();
    /// <summary>Collection navigation for FK_Carts_Customer.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Shop.Cart> Carts { get; set; } = new List<global::LibraryERP.Domain.Entities.Shop.Cart>();
    /// <summary>Collection navigation for FK_Orders_Customer.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Shop.Order> Orders { get; set; } = new List<global::LibraryERP.Domain.Entities.Shop.Order>();
    /// <summary>Collection navigation for FK_Invoices_Customer.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Finance.Invoice> Invoices { get; set; } = new List<global::LibraryERP.Domain.Entities.Finance.Invoice>();
    /// <summary>Collection navigation for FK_ResourceReservations_Customer.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Facilities.ResourceReservation> ResourceReservations { get; set; } = new List<global::LibraryERP.Domain.Entities.Facilities.ResourceReservation>();
    /// <summary>Collection navigation for FK_CustomerTagAssignments_CustomerTenant.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Crm.CustomerTagAssignment> CustomerTagAssignments { get; set; } = new List<global::LibraryERP.Domain.Entities.Crm.CustomerTagAssignment>();
}
