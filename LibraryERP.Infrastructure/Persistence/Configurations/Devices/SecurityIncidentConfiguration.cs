using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LibraryERP.Domain.Entities.Devices;

namespace LibraryERP.Infrastructure.Persistence.Configurations.Devices;

public sealed class SecurityIncidentConfiguration : IEntityTypeConfiguration<SecurityIncident>
{
    public void Configure(EntityTypeBuilder<SecurityIncident> builder)
    {
        builder.ToTable("SecurityIncidents", "devices", table =>
        {
            table.HasCheckConstraint("CK_SecurityIncidents_Confidence", "Confidence IS NULL OR Confidence BETWEEN 0 AND 100");
            table.HasCheckConstraint("CK_SecurityIncidents_ReviewAfterDetected", "ReviewedAtUtc IS NULL OR ReviewedAtUtc >= DetectedAtUtc");
            table.HasCheckConstraint("CK_SecurityIncidents_ReviewPair", "(ReviewedByUserId IS NULL AND ReviewedAtUtc IS NULL)\n                OR (ReviewedByUserId IS NOT NULL AND ReviewedAtUtc IS NOT NULL)");
            table.HasCheckConstraint("CK_Code_SecurityIncidents_DetectionSource", "DetectionSource IN (1, 2)");
            table.HasCheckConstraint("CK_Code_SecurityIncidents_Status", "Status IN (1, 2, 3, 4, 5)");
        });

        builder.HasKey(e => e.SecurityIncidentId)
            .HasName("PK_SecurityIncidents");

        builder.HasAlternateKey(e => new { e.TenantId, e.SecurityIncidentId })
            .HasName("UQ_SecurityIncidents_Tenant_Id");

        builder.Property(e => e.SecurityIncidentId)
            .HasColumnName("SecurityIncidentId")
            .HasColumnType("bigint")
            .IsRequired()
            .UseIdentityColumn(1, 1);

        builder.Property(e => e.TenantId)
            .HasColumnName("TenantId")
            .HasColumnType("uniqueidentifier")
            .IsRequired();

        builder.Property(e => e.BranchId)
            .HasColumnName("BranchId")
            .HasColumnType("uniqueidentifier")
            .IsRequired();

        builder.Property(e => e.CameraId)
            .HasColumnName("CameraId")
            .HasColumnType("bigint")
            .IsRequired(false);

        builder.Property(e => e.IncidentType)
            .HasColumnName("IncidentType")
            .HasColumnType("nvarchar(100)")
            .IsRequired()
            .HasMaxLength(100)
            .IsUnicode(true);

        builder.Property(e => e.DetectionSource)
            .HasColumnName("DetectionSource")
            .HasColumnType("tinyint")
            .IsRequired()
            .HasConversion<byte>();

        builder.Property(e => e.DetectedAtUtc)
            .HasColumnName("DetectedAtUtc")
            .HasColumnType("datetime2(3)")
            .IsRequired()
            .HasPrecision(3);

        builder.Property(e => e.Confidence)
            .HasColumnName("Confidence")
            .HasColumnType("decimal(5,2)")
            .IsRequired(false)
            .HasPrecision(5, 2);

        builder.Property(e => e.Status)
            .HasColumnName("Status")
            .HasColumnType("tinyint")
            .IsRequired()
            .HasConversion<byte>();

        builder.Property(e => e.ReviewedByUserId)
            .HasColumnName("ReviewedByUserId")
            .HasColumnType("uniqueidentifier")
            .IsRequired(false);

        builder.Property(e => e.ReviewedAtUtc)
            .HasColumnName("ReviewedAtUtc")
            .HasColumnType("datetime2(3)")
            .IsRequired(false)
            .HasPrecision(3);

        builder.Property(e => e.Description)
            .HasColumnName("Description")
            .HasColumnType("nvarchar(1000)")
            .IsRequired(false)
            .HasMaxLength(1000)
            .IsUnicode(true);


        builder.HasOne(e => e.Branch)
            .WithMany(p => p.SecurityIncidents)
            .HasForeignKey(e => new { e.TenantId, e.BranchId })
            .HasPrincipalKey(p => new { p.TenantId, p.BranchId })
            .HasConstraintName("FK_SecurityIncidents_Branch")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);

        builder.HasOne(e => e.ReviewerTenantAccess)
            .WithMany(p => p.SecurityIncidents)
            .HasForeignKey(e => new { e.ReviewedByUserId, e.TenantId })
            .HasPrincipalKey(p => new { p.UserId, p.TenantId })
            .HasConstraintName("FK_SecurityIncidents_ReviewerTenantAccess")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(false);

        builder.HasOne(e => e.Camera)
            .WithMany(p => p.SecurityIncidents)
            .HasForeignKey(e => new { e.TenantId, e.BranchId, e.CameraId })
            .HasPrincipalKey(p => new { p.TenantId, p.BranchId, p.CameraId })
            .HasConstraintName("FK_SecurityIncidents_CameraBranchTenant")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(false);

        var index_IX_Incidents_Tenant_Detected = builder.HasIndex(e => new { e.TenantId, e.DetectedAtUtc })
            .HasDatabaseName("IX_Incidents_Tenant_Detected");
        index_IX_Incidents_Tenant_Detected.IsDescending(false, true);
    }
}
