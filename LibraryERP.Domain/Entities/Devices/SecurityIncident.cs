using LibraryERP.Domain.Common.Interfaces;
using LibraryERP.Domain.Enums.Devices;

namespace LibraryERP.Domain.Entities.Devices;

/// <summary>Domain entity mapped to SQL Server table [devices].[SecurityIncidents].</summary>
public class SecurityIncident : ITenantOwned
{
    /// <summary>SQL primary key: SecurityIncidentId.</summary>
    /// <summary>SQL: bigint NOT NULL; identity.</summary>
    public long SecurityIncidentId { get; set; }
    /// <summary>SQL: uniqueidentifier NOT NULL.</summary>
    public Guid TenantId { get; set; }
    /// <summary>SQL: uniqueidentifier NOT NULL.</summary>
    public Guid BranchId { get; set; }
    /// <summary>SQL: bigint NULL.</summary>
    public long? CameraId { get; set; }
    /// <summary>SQL: nvarchar(100) NOT NULL.</summary>
    public string IncidentType { get; set; } = null!;
    /// <summary>SQL: tinyint NOT NULL.</summary>
    public IncidentDetectionSource DetectionSource { get; set; }
    /// <summary>SQL: datetime2(3) NOT NULL.</summary>
    public DateTime DetectedAtUtc { get; set; }
    /// <summary>SQL: decimal(5,2) NULL.</summary>
    public decimal? Confidence { get; set; }
    /// <summary>SQL: tinyint NOT NULL.</summary>
    public SecurityIncidentStatus Status { get; set; }
    /// <summary>SQL: uniqueidentifier NULL.</summary>
    public Guid? ReviewedByUserId { get; set; }
    /// <summary>SQL: datetime2(3) NULL.</summary>
    public DateTime? ReviewedAtUtc { get; set; }
    /// <summary>SQL: nvarchar(1000) NULL.</summary>
    public string? Description { get; set; }

    // Navigation properties are CLR-only; map every relationship explicitly in Infrastructure.
    /// <summary>Principal navigation for FK_SecurityIncidents_Branch.</summary>
    public global::LibraryERP.Domain.Entities.Organization.Branch Branch { get; set; } = null!;
    /// <summary>Principal navigation for FK_SecurityIncidents_ReviewerTenantAccess.</summary>
    public global::LibraryERP.Domain.Entities.Security.UserTenantAccess? ReviewerTenantAccess { get; set; }
    /// <summary>Principal navigation for FK_SecurityIncidents_CameraBranchTenant.</summary>
    public global::LibraryERP.Domain.Entities.Devices.Camera? Camera { get; set; }
    /// <summary>Collection navigation for FK_VideoEvidence_IncidentTenant.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Devices.VideoEvidenceClip> VideoEvidenceClips { get; set; } = new List<global::LibraryERP.Domain.Entities.Devices.VideoEvidenceClip>();
}
