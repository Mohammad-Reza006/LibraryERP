using LibraryERP.Domain.Common.Interfaces;
using LibraryERP.Domain.Enums.Crm;

namespace LibraryERP.Domain.Entities.Crm;

/// <summary>Domain entity mapped to SQL Server table [crm].[ServiceRequests].</summary>
public class ServiceRequest : ITenantOwned, IConcurrencyTracked
{
    /// <summary>SQL primary key: ServiceRequestId.</summary>
    /// <summary>SQL: bigint NOT NULL; identity.</summary>
    public long ServiceRequestId { get; set; }
    /// <summary>SQL: uniqueidentifier NOT NULL.</summary>
    public Guid TenantId { get; set; }
    /// <summary>SQL: uniqueidentifier NULL.</summary>
    public Guid? BranchId { get; set; }
    /// <summary>SQL: bigint NOT NULL.</summary>
    public long CustomerProfileId { get; set; }
    /// <summary>SQL: bigint NULL.</summary>
    public long? AssignedEmployeeProfileId { get; set; }
    /// <summary>SQL: nvarchar(60) NOT NULL.</summary>
    public string RequestNumber { get; set; } = null!;
    /// <summary>SQL: nvarchar(80) NOT NULL.</summary>
    public string Category { get; set; } = null!;
    /// <summary>SQL: nvarchar(200) NOT NULL.</summary>
    public string Subject { get; set; } = null!;
    /// <summary>SQL: nvarchar(max) NULL.</summary>
    public string? Description { get; set; }
    /// <summary>SQL: tinyint NOT NULL.</summary>
    public ServiceRequestPriority Priority { get; set; }
    /// <summary>SQL: tinyint NOT NULL.</summary>
    public ServiceRequestStatus Status { get; set; }
    /// <summary>SQL: datetime2(3) NOT NULL.</summary>
    public DateTime CreatedAtUtc { get; set; }
    /// <summary>SQL: datetime2(3) NULL.</summary>
    public DateTime? ClosedAtUtc { get; set; }
    /// <summary>SQL: rowversion NOT NULL; rowversion.</summary>
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();

    // Navigation properties are CLR-only; map every relationship explicitly in Infrastructure.
    /// <summary>Principal navigation for FK_ServiceRequests_Customer.</summary>
    public global::LibraryERP.Domain.Entities.Crm.CustomerProfile CustomerProfile { get; set; } = null!;
    /// <summary>Principal navigation for FK_ServiceRequests_Branch.</summary>
    public global::LibraryERP.Domain.Entities.Organization.Branch? Branch { get; set; }
    /// <summary>Principal navigation for FK_ServiceRequests_AssignedEmployee.</summary>
    public global::LibraryERP.Domain.Entities.Staff.EmployeeProfile? AssignedEmployeeProfile { get; set; }
}
