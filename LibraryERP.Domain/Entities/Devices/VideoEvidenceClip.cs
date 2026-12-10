using LibraryERP.Domain.Common.Interfaces;

namespace LibraryERP.Domain.Entities.Devices;

/// <summary>Domain entity mapped to SQL Server table [devices].[VideoEvidenceClips].</summary>
public class VideoEvidenceClip : ITenantOwned
{
    /// <summary>SQL primary key: VideoEvidenceClipId.</summary>
    /// <summary>SQL: bigint NOT NULL; identity.</summary>
    public long VideoEvidenceClipId { get; set; }
    /// <summary>SQL: bigint NOT NULL.</summary>
    public long SecurityIncidentId { get; set; }
    /// <summary>SQL: bigint NOT NULL.</summary>
    public long FileAssetId { get; set; }
    /// <summary>SQL: datetime2(3) NOT NULL.</summary>
    public DateTime ClipStartUtc { get; set; }
    /// <summary>SQL: datetime2(3) NOT NULL.</summary>
    public DateTime ClipEndUtc { get; set; }
    /// <summary>SQL: datetime2(3) NULL.</summary>
    public DateTime? RetainUntilUtc { get; set; }
    /// <summary>SQL: bit NOT NULL.</summary>
    public bool LegalHold { get; set; }
    /// <summary>SQL: datetime2(3) NOT NULL.</summary>
    public DateTime CreatedAtUtc { get; set; }
    /// <summary>SQL: uniqueidentifier NOT NULL.</summary>
    public Guid TenantId { get; set; }

    // Navigation properties are CLR-only; map every relationship explicitly in Infrastructure.
    /// <summary>Principal navigation for FK_VideoEvidence_IncidentTenant.</summary>
    public global::LibraryERP.Domain.Entities.Devices.SecurityIncident SecurityIncident { get; set; } = null!;
    /// <summary>Principal navigation for FK_VideoEvidence_FileTenant.</summary>
    public global::LibraryERP.Domain.Entities.Files.FileAsset FileAsset { get; set; } = null!;
}
