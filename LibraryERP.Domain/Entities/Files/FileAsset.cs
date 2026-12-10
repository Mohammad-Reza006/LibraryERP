using LibraryERP.Domain.Common.Interfaces;
using LibraryERP.Domain.Enums.Files;

namespace LibraryERP.Domain.Entities.Files;

/// <summary>Domain entity mapped to SQL Server table [files].[FileAssets].</summary>
public class FileAsset : IGlobalOrTenantScoped, ISoftDeletable
{
    /// <summary>SQL primary key: FileAssetId.</summary>
    /// <summary>SQL: bigint NOT NULL; identity.</summary>
    public long FileAssetId { get; set; }
    /// <summary>SQL: uniqueidentifier NULL.</summary>
    public Guid? TenantId { get; set; }
    /// <summary>SQL: nvarchar(50) NOT NULL.</summary>
    public string StorageProvider { get; set; } = null!;
    /// <summary>SQL: nvarchar(1000) NOT NULL.</summary>
    public string StorageKey { get; set; } = null!;
    /// <summary>SQL: nvarchar(255) NOT NULL.</summary>
    public string OriginalFileName { get; set; } = null!;
    /// <summary>SQL: nvarchar(150) NOT NULL.</summary>
    public string ContentType { get; set; } = null!;
    /// <summary>SQL: bigint NOT NULL.</summary>
    public long SizeBytes { get; set; }
    /// <summary>SQL: char(64) NULL.</summary>
    public string? Sha256Hash { get; set; }
    /// <summary>SQL: tinyint NOT NULL.</summary>
    public FileClassification Classification { get; set; }
    /// <summary>SQL: uniqueidentifier NULL.</summary>
    public Guid? UploadedByUserId { get; set; }
    /// <summary>SQL: datetime2(3) NOT NULL.</summary>
    public DateTime CreatedAtUtc { get; set; }
    /// <summary>SQL: bit NOT NULL.</summary>
    public bool IsDeleted { get; set; }

    // Navigation properties are CLR-only; map every relationship explicitly in Infrastructure.
    /// <summary>Principal navigation for FK_FileAssets_Tenant.</summary>
    public global::LibraryERP.Domain.Entities.Platform.Tenant? Tenant { get; set; }
    /// <summary>Principal navigation for FK_FileAssets_Uploader.</summary>
    public global::LibraryERP.Domain.Entities.Identity.User? UploadedByUser { get; set; }
    /// <summary>Principal navigation for FK_FileAssets_UploaderTenantAccess.</summary>
    public global::LibraryERP.Domain.Entities.Security.UserTenantAccess? UploaderTenantAccess { get; set; }
    /// <summary>Collection navigation for FK_BookEditions_CoverFile.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Catalog.BookEdition> BookEditions { get; set; } = new List<global::LibraryERP.Domain.Entities.Catalog.BookEdition>();
    /// <summary>Collection navigation for FK_VideoEvidence_FileTenant.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Devices.VideoEvidenceClip> VideoEvidenceClips { get; set; } = new List<global::LibraryERP.Domain.Entities.Devices.VideoEvidenceClip>();
}
