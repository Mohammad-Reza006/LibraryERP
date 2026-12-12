using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LibraryERP.Domain.Entities.Devices;

namespace LibraryERP.Infrastructure.Persistence.Configurations.Devices;

public sealed class CameraConfiguration : IEntityTypeConfiguration<Camera>
{
    public void Configure(EntityTypeBuilder<Camera> builder)
    {
        builder.ToTable("Cameras", "devices");

        builder.HasKey(e => e.CameraId)
            .HasName("PK_Cameras");

        builder.HasAlternateKey(e => new { e.TenantId, e.BranchId, e.CameraId })
            .HasName("UQ_Cameras_Tenant_Branch_Id");

        builder.Property(e => e.CameraId)
            .HasColumnName("CameraId")
            .HasColumnType("bigint")
            .IsRequired()
            .UseIdentityColumn(1, 1);

        builder.Property(e => e.TenantId)
            .HasColumnName("TenantId")
            .HasColumnType("uniqueidentifier")
            .IsRequired();

        builder.Property(e => e.DeviceId)
            .HasColumnName("DeviceId")
            .HasColumnType("bigint")
            .IsRequired();

        builder.Property(e => e.StreamReference)
            .HasColumnName("StreamReference")
            .HasColumnType("nvarchar(1000)")
            .IsRequired(false)
            .HasMaxLength(1000)
            .IsUnicode(true);

        builder.Property(e => e.Protocol)
            .HasColumnName("Protocol")
            .HasColumnType("nvarchar(50)")
            .IsRequired(false)
            .HasMaxLength(50)
            .IsUnicode(true);

        builder.Property(e => e.IsRecordingEnabled)
            .HasColumnName("IsRecordingEnabled")
            .HasColumnType("bit")
            .IsRequired()
            .HasDefaultValueSql("0");

        builder.Property(e => e.BranchId)
            .HasColumnName("BranchId")
            .HasColumnType("uniqueidentifier")
            .IsRequired();


        builder.HasOne(e => e.Device)
            .WithMany(p => p.Cameras)
            .HasForeignKey(e => new { e.TenantId, e.DeviceId, e.BranchId })
            .HasPrincipalKey(p => new { p.TenantId, p.DeviceId, p.BranchId })
            .HasConstraintName("FK_Cameras_DeviceBranch")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);

        builder.HasIndex(e => e.DeviceId)
            .IsUnique()
            .HasDatabaseName("UQ_Cameras_Device");
    }
}
