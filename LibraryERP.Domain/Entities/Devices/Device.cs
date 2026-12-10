using LibraryERP.Domain.Common.Interfaces;
using LibraryERP.Domain.Enums.Devices;

namespace LibraryERP.Domain.Entities.Devices;

/// <summary>Domain entity mapped to SQL Server table [devices].[Devices].</summary>
public class Device : ITenantOwned
{
    /// <summary>SQL primary key: DeviceId.</summary>
    /// <summary>SQL: bigint NOT NULL; identity.</summary>
    public long DeviceId { get; set; }
    /// <summary>SQL: uniqueidentifier NOT NULL.</summary>
    public Guid TenantId { get; set; }
    /// <summary>SQL: uniqueidentifier NOT NULL.</summary>
    public Guid BranchId { get; set; }
    /// <summary>SQL: nvarchar(80) NOT NULL.</summary>
    public string DeviceCode { get; set; } = null!;
    /// <summary>SQL: nvarchar(200) NOT NULL.</summary>
    public string Name { get; set; } = null!;
    /// <summary>SQL: nvarchar(80) NOT NULL.</summary>
    public string DeviceType { get; set; } = null!;
    /// <summary>SQL: nvarchar(100) NULL.</summary>
    public string? Manufacturer { get; set; }
    /// <summary>SQL: nvarchar(100) NULL.</summary>
    public string? Model { get; set; }
    /// <summary>SQL: nvarchar(150) NULL.</summary>
    public string? SerialNumber { get; set; }
    /// <summary>SQL: tinyint NOT NULL.</summary>
    public DeviceStatus Status { get; set; }
    /// <summary>SQL: datetime2(3) NULL.</summary>
    public DateTime? InstalledAtUtc { get; set; }
    /// <summary>SQL: datetime2(3) NULL.</summary>
    public DateTime? LastSeenAtUtc { get; set; }

    // Navigation properties are CLR-only; map every relationship explicitly in Infrastructure.
    /// <summary>Principal navigation for FK_Devices_Branch.</summary>
    public global::LibraryERP.Domain.Entities.Organization.Branch Branch { get; set; } = null!;
    /// <summary>Collection navigation for FK_DeviceCommands_Device.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Devices.DeviceCommand> DeviceCommands { get; set; } = new List<global::LibraryERP.Domain.Entities.Devices.DeviceCommand>();
    /// <summary>Collection navigation for FK_Cameras_DeviceBranch.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Devices.Camera> Cameras { get; set; } = new List<global::LibraryERP.Domain.Entities.Devices.Camera>();
}
