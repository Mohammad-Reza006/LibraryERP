using LibraryERP.Domain.Common.Interfaces;

namespace LibraryERP.Domain.Entities.Devices;

/// <summary>Domain entity mapped to SQL Server table [devices].[Cameras].</summary>
public class Camera : ITenantOwned
{
    /// <summary>SQL primary key: CameraId.</summary>
    /// <summary>SQL: bigint NOT NULL; identity.</summary>
    public long CameraId { get; set; }
    /// <summary>SQL: uniqueidentifier NOT NULL.</summary>
    public Guid TenantId { get; set; }
    /// <summary>SQL: bigint NOT NULL.</summary>
    public long DeviceId { get; set; }
    /// <summary>SQL: nvarchar(1000) NULL.</summary>
    public string? StreamReference { get; set; }
    /// <summary>SQL: nvarchar(50) NULL.</summary>
    public string? Protocol { get; set; }
    /// <summary>SQL: bit NOT NULL.</summary>
    public bool IsRecordingEnabled { get; set; }
    /// <summary>SQL: uniqueidentifier NOT NULL.</summary>
    public Guid BranchId { get; set; }

    // Navigation properties are CLR-only; map every relationship explicitly in Infrastructure.
    /// <summary>Principal navigation for FK_Cameras_DeviceBranch.</summary>
    public global::LibraryERP.Domain.Entities.Devices.Device Device { get; set; } = null!;
    /// <summary>Collection navigation for FK_SecurityIncidents_CameraBranchTenant.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Devices.SecurityIncident> SecurityIncidents { get; set; } = new List<global::LibraryERP.Domain.Entities.Devices.SecurityIncident>();
}
