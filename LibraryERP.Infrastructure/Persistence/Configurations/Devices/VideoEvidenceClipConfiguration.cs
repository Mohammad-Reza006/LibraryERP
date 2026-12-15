using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LibraryERP.Domain.Entities.Devices;

namespace LibraryERP.Infrastructure.Persistence.Configurations.Devices;

public sealed class VideoEvidenceClipConfiguration : IEntityTypeConfiguration<VideoEvidenceClip>
{
    public void Configure(EntityTypeBuilder<VideoEvidenceClip> builder)
    {
        builder.ToTable("VideoEvidenceClips", "devices", table =>
        {
            table.HasCheckConstraint("CK_VideoEvidence_Duration", "ClipEndUtc > ClipStartUtc");
            table.HasCheckConstraint("CK_VideoEvidence_RetainAfterClip", "RetainUntilUtc IS NULL OR RetainUntilUtc >= ClipEndUtc");
        });

        builder.HasKey(e => e.VideoEvidenceClipId)
            .HasName("PK_VideoEvidenceClips");

        builder.Property(e => e.VideoEvidenceClipId)
            .HasColumnName("VideoEvidenceClipId")
            .HasColumnType("bigint")
            .IsRequired()
            .UseIdentityColumn(1, 1);

        builder.Property(e => e.SecurityIncidentId)
            .HasColumnName("SecurityIncidentId")
            .HasColumnType("bigint")
            .IsRequired();

        builder.Property(e => e.FileAssetId)
            .HasColumnName("FileAssetId")
            .HasColumnType("bigint")
            .IsRequired();

        builder.Property(e => e.ClipStartUtc)
            .HasColumnName("ClipStartUtc")
            .HasColumnType("datetime2(3)")
            .IsRequired()
            .HasPrecision(3);

        builder.Property(e => e.ClipEndUtc)
            .HasColumnName("ClipEndUtc")
            .HasColumnType("datetime2(3)")
            .IsRequired()
            .HasPrecision(3);

        builder.Property(e => e.RetainUntilUtc)
            .HasColumnName("RetainUntilUtc")
            .HasColumnType("datetime2(3)")
            .IsRequired(false)
            .HasPrecision(3);

        builder.Property(e => e.LegalHold)
            .HasColumnName("LegalHold")
            .HasColumnType("bit")
            .IsRequired()
            .HasDefaultValueSql("0");

        builder.Property(e => e.CreatedAtUtc)
            .HasColumnName("CreatedAtUtc")
            .HasColumnType("datetime2(3)")
            .IsRequired()
            .HasPrecision(3)
            .HasDefaultValueSql("SYSUTCDATETIME()");

        builder.Property(e => e.TenantId)
            .HasColumnName("TenantId")
            .HasColumnType("uniqueidentifier")
            .IsRequired();


        builder.HasOne(e => e.SecurityIncident)
            .WithMany(p => p.VideoEvidenceClips)
            .HasForeignKey(e => new { e.TenantId, e.SecurityIncidentId })
            .HasPrincipalKey(p => new { p.TenantId, p.SecurityIncidentId })
            .HasConstraintName("FK_VideoEvidence_IncidentTenant")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);

        // The SQL FK remains composite in the database. EF uses the globally unique FileAssetId PK
        // because files.FileAssets.TenantId is nullable and cannot be part of an EF alternate key.
        builder.HasOne(e => e.FileAsset)
            .WithMany(p => p.VideoEvidenceClips)
            .HasForeignKey(e => e.FileAssetId)
            .HasPrincipalKey(p => p.FileAssetId)
            .HasConstraintName("FK_VideoEvidence_FileTenant")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);

        var index_IX_VideoEvidence_Tenant_Incident_ClipStart = builder.HasIndex(e => new { e.TenantId, e.SecurityIncidentId, e.ClipStartUtc })
            .HasDatabaseName("IX_VideoEvidence_Tenant_Incident_ClipStart");
        index_IX_VideoEvidence_Tenant_Incident_ClipStart.IncludeProperties("FileAssetId", "ClipEndUtc", "RetainUntilUtc", "LegalHold");
    }
}
