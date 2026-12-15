using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LibraryERP.Domain.Entities.Devices;

namespace LibraryERP.Infrastructure.Persistence.Configurations.Devices;

public sealed class DeviceCommandConfiguration : IEntityTypeConfiguration<DeviceCommand>
{
    public void Configure(EntityTypeBuilder<DeviceCommand> builder)
    {
        builder.ToTable("DeviceCommands", "devices", table =>
        {
            table.HasCheckConstraint("CK_DeviceCommands_Params", "ParametersJson IS NULL OR ISJSON(ParametersJson)=1");
            table.HasCheckConstraint("CK_DeviceCommands_Result", "ResultJson IS NULL OR ISJSON(ResultJson)=1");
            table.HasCheckConstraint("CK_DeviceCommands_CompletedAfterRequested", "CompletedAtUtc IS NULL OR CompletedAtUtc >= RequestedAtUtc");
            table.HasCheckConstraint("CK_Code_DeviceCommands_Status", "Status IN (1, 2, 3, 4, 5, 6)");
        });

        builder.HasKey(e => e.DeviceCommandId)
            .HasName("PK_DeviceCommands");

        builder.Property(e => e.DeviceCommandId)
            .HasColumnName("DeviceCommandId")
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

        builder.Property(e => e.RequestedByUserId)
            .HasColumnName("RequestedByUserId")
            .HasColumnType("uniqueidentifier")
            .IsRequired();

        builder.Property(e => e.CommandCode)
            .HasColumnName("CommandCode")
            .HasColumnType("nvarchar(100)")
            .IsRequired()
            .HasMaxLength(100)
            .IsUnicode(true);

        builder.Property(e => e.ParametersJson)
            .HasColumnName("ParametersJson")
            .HasColumnType("nvarchar(max)")
            .IsRequired(false)
            .IsUnicode(true);

        builder.Property(e => e.Status)
            .HasColumnName("Status")
            .HasColumnType("tinyint")
            .IsRequired()
            .HasConversion<byte>();

        builder.Property(e => e.RequestedAtUtc)
            .HasColumnName("RequestedAtUtc")
            .HasColumnType("datetime2(3)")
            .IsRequired()
            .HasPrecision(3)
            .HasDefaultValueSql("SYSUTCDATETIME()");

        builder.Property(e => e.CompletedAtUtc)
            .HasColumnName("CompletedAtUtc")
            .HasColumnType("datetime2(3)")
            .IsRequired(false)
            .HasPrecision(3);

        builder.Property(e => e.ResultJson)
            .HasColumnName("ResultJson")
            .HasColumnType("nvarchar(max)")
            .IsRequired(false)
            .IsUnicode(true);


        builder.HasOne(e => e.Device)
            .WithMany(p => p.DeviceCommands)
            .HasForeignKey(e => new { e.TenantId, e.DeviceId })
            .HasPrincipalKey(p => new { p.TenantId, p.DeviceId })
            .HasConstraintName("FK_DeviceCommands_Device")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);

        builder.HasOne(e => e.RequesterTenantAccess)
            .WithMany(p => p.DeviceCommands)
            .HasForeignKey(e => new { e.RequestedByUserId, e.TenantId })
            .HasPrincipalKey(p => new { p.UserId, p.TenantId })
            .HasConstraintName("FK_DeviceCommands_TenantAccess")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);

        var index_IX_DeviceCommands_Tenant_Device_Requested = builder.HasIndex(e => new { e.TenantId, e.DeviceId, e.RequestedAtUtc })
            .HasDatabaseName("IX_DeviceCommands_Tenant_Device_Requested");
        index_IX_DeviceCommands_Tenant_Device_Requested.IsDescending(false, false, true);
        index_IX_DeviceCommands_Tenant_Device_Requested.IncludeProperties("CommandCode", "Status", "CompletedAtUtc");
    }
}
