using LibraryERP.Domain.Common.Interfaces;
using LibraryERP.Domain.Enums.Devices;

namespace LibraryERP.Domain.Entities.Devices;

/// <summary>Domain entity mapped to SQL Server table [devices].[DeviceCommands].</summary>
public class DeviceCommand : ITenantOwned
{
    /// <summary>SQL primary key: DeviceCommandId.</summary>
    /// <summary>SQL: bigint NOT NULL; identity.</summary>
    public long DeviceCommandId { get; set; }
    /// <summary>SQL: uniqueidentifier NOT NULL.</summary>
    public Guid TenantId { get; set; }
    /// <summary>SQL: bigint NOT NULL.</summary>
    public long DeviceId { get; set; }
    /// <summary>SQL: uniqueidentifier NOT NULL.</summary>
    public Guid RequestedByUserId { get; set; }
    /// <summary>SQL: nvarchar(100) NOT NULL.</summary>
    public string CommandCode { get; set; } = null!;
    /// <summary>SQL: nvarchar(max) NULL.</summary>
    public string? ParametersJson { get; set; }
    /// <summary>SQL: tinyint NOT NULL.</summary>
    public DeviceCommandStatus Status { get; set; }
    /// <summary>SQL: datetime2(3) NOT NULL.</summary>
    public DateTime RequestedAtUtc { get; set; }
    /// <summary>SQL: datetime2(3) NULL.</summary>
    public DateTime? CompletedAtUtc { get; set; }
    /// <summary>SQL: nvarchar(max) NULL.</summary>
    public string? ResultJson { get; set; }

    // Navigation properties are CLR-only; map every relationship explicitly in Infrastructure.
    /// <summary>Principal navigation for FK_DeviceCommands_Device.</summary>
    public global::LibraryERP.Domain.Entities.Devices.Device Device { get; set; } = null!;
    /// <summary>Principal navigation for FK_DeviceCommands_TenantAccess.</summary>
    public global::LibraryERP.Domain.Entities.Security.UserTenantAccess RequesterTenantAccess { get; set; } = null!;
}
