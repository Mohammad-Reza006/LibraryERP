using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LibraryERP.Domain.Entities.Organization;

namespace LibraryERP.Infrastructure.Persistence.Configurations.Organization;

public sealed class TenantSettingConfiguration : IEntityTypeConfiguration<TenantSetting>
{
    public void Configure(EntityTypeBuilder<TenantSetting> builder)
    {
        builder.ToTable("TenantSettings", "organization");

        builder.HasKey(e => e.TenantSettingId)
            .HasName("PK_TenantSettings");

        builder.Property(e => e.TenantSettingId)
            .HasColumnName("TenantSettingId")
            .HasColumnType("bigint")
            .IsRequired()
            .UseIdentityColumn(1, 1);

        builder.Property(e => e.TenantId)
            .HasColumnName("TenantId")
            .HasColumnType("uniqueidentifier")
            .IsRequired();

        builder.Property(e => e.SettingKey)
            .HasColumnName("SettingKey")
            .HasColumnType("nvarchar(150)")
            .IsRequired()
            .HasMaxLength(150)
            .IsUnicode(true);

        builder.Property(e => e.SettingValue)
            .HasColumnName("SettingValue")
            .HasColumnType("nvarchar(max)")
            .IsRequired(false)
            .IsUnicode(true);

        builder.Property(e => e.UpdatedAtUtc)
            .HasColumnName("UpdatedAtUtc")
            .HasColumnType("datetime2(3)")
            .IsRequired()
            .HasPrecision(3)
            .HasDefaultValueSql("SYSUTCDATETIME()");


        builder.HasOne(e => e.Tenant)
            .WithMany(p => p.TenantSettings)
            .HasForeignKey(e => e.TenantId)
            .HasPrincipalKey(p => p.TenantId)
            .HasConstraintName("FK_TenantSettings_Tenant")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);

        builder.HasIndex(e => new { e.TenantId, e.SettingKey })
            .IsUnique()
            .HasDatabaseName("UQ_TenantSettings_Key");
    }
}
