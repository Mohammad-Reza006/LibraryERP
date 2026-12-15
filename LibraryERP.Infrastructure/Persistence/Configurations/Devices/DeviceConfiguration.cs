using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LibraryERP.Domain.Entities.Devices;

namespace LibraryERP.Infrastructure.Persistence.Configurations.Devices;

public sealed class DeviceConfiguration : IEntityTypeConfiguration<Device>
{
    public void Configure(EntityTypeBuilder<Device> builder)
    {
        builder.ToTable("Devices", "devices", table =>
        {
            table.HasCheckConstraint("CK_Devices_RequiredText", "LEN(LTRIM(RTRIM(DeviceCode))) > 0\n                AND LEN(LTRIM(RTRIM(Name))) > 0\n                AND LEN(LTRIM(RTRIM(DeviceType))) > 0");
            table.HasCheckConstraint("CK_Devices_LastSeenAfterInstalled", "InstalledAtUtc IS NULL OR LastSeenAtUtc IS NULL OR LastSeenAtUtc >= InstalledAtUtc");
            table.HasCheckConstraint("CK_Code_Devices_Status", "Status IN (1, 2, 3, 4, 5)");
        });

        builder.HasKey(e => e.DeviceId)
            .HasName("PK_Devices");

        builder.HasAlternateKey(e => new { e.TenantId, e.DeviceId })
            .HasName("UQ_Devices_Tenant_Id");

        builder.HasAlternateKey(e => new { e.TenantId, e.DeviceId, e.BranchId })
            .HasName("UQ_Devices_Tenant_Device_Branch");

        builder.Property(e => e.DeviceId)
            .HasColumnName("DeviceId")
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

        builder.Property(e => e.DeviceCode)
            .HasColumnName("DeviceCode")
            .HasColumnType("nvarchar(80)")
            .IsRequired()
            .HasMaxLength(80)
            .IsUnicode(true);

        builder.Property(e => e.Name)
            .HasColumnName("Name")
            .HasColumnType("nvarchar(200)")
            .IsRequired()
            .HasMaxLength(200)
            .IsUnicode(true);

        builder.Property(e => e.DeviceType)
            .HasColumnName("DeviceType")
            .HasColumnType("nvarchar(80)")
            .IsRequired()
            .HasMaxLength(80)
            .IsUnicode(true);

        builder.Property(e => e.Manufacturer)
            .HasColumnName("Manufacturer")
            .HasColumnType("nvarchar(100)")
            .IsRequired(false)
            .HasMaxLength(100)
            .IsUnicode(true);

        builder.Property(e => e.Model)
            .HasColumnName("Model")
            .HasColumnType("nvarchar(100)")
            .IsRequired(false)
            .HasMaxLength(100)
            .IsUnicode(true);

        builder.Property(e => e.SerialNumber)
            .HasColumnName("SerialNumber")
            .HasColumnType("nvarchar(150)")
            .IsRequired(false)
            .HasMaxLength(150)
            .IsUnicode(true);

        builder.Property(e => e.Status)
            .HasColumnName("Status")
            .HasColumnType("tinyint")
            .IsRequired()
            .HasConversion<byte>();

        builder.Property(e => e.InstalledAtUtc)
            .HasColumnName("InstalledAtUtc")
            .HasColumnType("datetime2(3)")
            .IsRequired(false)
            .HasPrecision(3);

        builder.Property(e => e.LastSeenAtUtc)
            .HasColumnName("LastSeenAtUtc")
            .HasColumnType("datetime2(3)")
            .IsRequired(false)
            .HasPrecision(3);


        builder.HasOne(e => e.Branch)
            .WithMany(p => p.Devices)
            .HasForeignKey(e => new { e.TenantId, e.BranchId })
            .HasPrincipalKey(p => new { p.TenantId, p.BranchId })
            .HasConstraintName("FK_Devices_Branch")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);

        builder.HasIndex(e => new { e.TenantId, e.DeviceCode })
            .IsUnique()
            .HasDatabaseName("UQ_Devices_Code");
    }
}
