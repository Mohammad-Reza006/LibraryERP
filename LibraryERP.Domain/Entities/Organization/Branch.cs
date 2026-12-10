using LibraryERP.Domain.Common.Interfaces;

namespace LibraryERP.Domain.Entities.Organization;

/// <summary>Domain entity mapped to SQL Server table [organization].[Branches].</summary>
public class Branch : ITenantOwned
{
    /// <summary>SQL primary key: BranchId.</summary>
    /// <summary>SQL: uniqueidentifier NOT NULL.</summary>
    public Guid BranchId { get; set; }
    /// <summary>SQL: uniqueidentifier NOT NULL.</summary>
    public Guid TenantId { get; set; }
    /// <summary>SQL: nvarchar(50) NOT NULL.</summary>
    public string BranchCode { get; set; } = null!;
    /// <summary>SQL: nvarchar(200) NOT NULL.</summary>
    public string Name { get; set; } = null!;
    /// <summary>SQL: nvarchar(500) NULL.</summary>
    public string? AddressLine { get; set; }
    /// <summary>SQL: nvarchar(100) NULL.</summary>
    public string? City { get; set; }
    /// <summary>SQL: nvarchar(100) NULL.</summary>
    public string? Region { get; set; }
    /// <summary>SQL: nvarchar(30) NULL.</summary>
    public string? PostalCode { get; set; }
    /// <summary>SQL: char(2) NOT NULL.</summary>
    public string CountryCode { get; set; } = null!;
    /// <summary>SQL: decimal(9,6) NULL.</summary>
    public decimal? Latitude { get; set; }
    /// <summary>SQL: decimal(9,6) NULL.</summary>
    public decimal? Longitude { get; set; }
    /// <summary>SQL: nvarchar(100) NULL.</summary>
    public string? TimeZoneId { get; set; }
    /// <summary>SQL: nvarchar(40) NULL.</summary>
    public string? Phone { get; set; }
    /// <summary>SQL: nvarchar(254) NULL.</summary>
    public string? Email { get; set; }
    /// <summary>SQL: bit NOT NULL.</summary>
    public bool IsPublic { get; set; }
    /// <summary>SQL: bit NOT NULL.</summary>
    public bool IsActive { get; set; }
    /// <summary>SQL: datetime2(3) NOT NULL.</summary>
    public DateTime CreatedAtUtc { get; set; }

    // Navigation properties are CLR-only; map every relationship explicitly in Infrastructure.
    /// <summary>Principal navigation for FK_Branches_Tenant.</summary>
    public global::LibraryERP.Domain.Entities.Platform.Tenant Tenant { get; set; } = null!;
    /// <summary>Collection navigation for FK_BranchServices_Branch.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Organization.BranchService> BranchServices { get; set; } = new List<global::LibraryERP.Domain.Entities.Organization.BranchService>();
    /// <summary>Collection navigation for FK_UserRoleAssignments_Branch.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Security.UserRoleAssignment> UserRoleAssignments { get; set; } = new List<global::LibraryERP.Domain.Entities.Security.UserRoleAssignment>();
    /// <summary>Collection navigation for FK_EmployeeBranch_Branch.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Staff.EmployeeBranchAssignment> EmployeeBranchAssignments { get; set; } = new List<global::LibraryERP.Domain.Entities.Staff.EmployeeBranchAssignment>();
    /// <summary>Collection navigation for FK_CustomerInteractions_Branch.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Crm.CustomerInteraction> CustomerInteractions { get; set; } = new List<global::LibraryERP.Domain.Entities.Crm.CustomerInteraction>();
    /// <summary>Collection navigation for FK_ServiceRequests_Branch.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Crm.ServiceRequest> ServiceRequests { get; set; } = new List<global::LibraryERP.Domain.Entities.Crm.ServiceRequest>();
    /// <summary>Collection navigation for FK_BookCopies_Branch.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Circulation.BookCopy> BookCopies { get; set; } = new List<global::LibraryERP.Domain.Entities.Circulation.BookCopy>();
    /// <summary>Collection navigation for FK_Loans_Branch.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Circulation.Loan> LoansAsBranch { get; set; } = new List<global::LibraryERP.Domain.Entities.Circulation.Loan>();
    /// <summary>Collection navigation for FK_Loans_ReturnBranch.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Circulation.Loan> LoansAsReturnedToBranch { get; set; } = new List<global::LibraryERP.Domain.Entities.Circulation.Loan>();
    /// <summary>Collection navigation for FK_BookReservations_Branch.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Circulation.BookReservation> BookReservations { get; set; } = new List<global::LibraryERP.Domain.Entities.Circulation.BookReservation>();
    /// <summary>Collection navigation for FK_Warehouses_Branch.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Inventory.Warehouse> Warehouses { get; set; } = new List<global::LibraryERP.Domain.Entities.Inventory.Warehouse>();
    /// <summary>Collection navigation for FK_Orders_Branch.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Shop.Order> Orders { get; set; } = new List<global::LibraryERP.Domain.Entities.Shop.Order>();
    /// <summary>Collection navigation for FK_Expenses_Branch.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Finance.Expense> Expenses { get; set; } = new List<global::LibraryERP.Domain.Entities.Finance.Expense>();
    /// <summary>Collection navigation for FK_Conversations_Branch.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Messaging.Conversation> Conversations { get; set; } = new List<global::LibraryERP.Domain.Entities.Messaging.Conversation>();
    /// <summary>Collection navigation for FK_Devices_Branch.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Devices.Device> Devices { get; set; } = new List<global::LibraryERP.Domain.Entities.Devices.Device>();
    /// <summary>Collection navigation for FK_SecurityIncidents_Branch.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Devices.SecurityIncident> SecurityIncidents { get; set; } = new List<global::LibraryERP.Domain.Entities.Devices.SecurityIncident>();
    /// <summary>Collection navigation for FK_Resources_Branch.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Facilities.Resource> Resources { get; set; } = new List<global::LibraryERP.Domain.Entities.Facilities.Resource>();
    /// <summary>Collection navigation for FK_OrderFulfillments_BranchTenant.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Shop.OrderFulfillment> OrderFulfillments { get; set; } = new List<global::LibraryERP.Domain.Entities.Shop.OrderFulfillment>();
}
