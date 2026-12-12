using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LibraryERP.Domain.Entities.Platform;

namespace LibraryERP.Infrastructure.Persistence.Configurations.Platform;

public sealed class TenantConfiguration : IEntityTypeConfiguration<Tenant>
{
    public void Configure(EntityTypeBuilder<Tenant> builder)
    {
        builder.ToTable("Tenants", "platform", table =>
        {
            table.HasCheckConstraint("CK_Tenants_Status", "Status IN (1,2,3,4)");
        });

        builder.HasKey(e => e.TenantId)
            .HasName("PK_Tenants");

        builder.Property(e => e.TenantId)
            .HasColumnName("TenantId")
            .HasColumnType("uniqueidentifier")
            .IsRequired()
            .HasDefaultValueSql("NEWSEQUENTIALID()");

        builder.Property(e => e.TenantCode)
            .HasColumnName("TenantCode")
            .HasColumnType("nvarchar(50)")
            .IsRequired()
            .HasMaxLength(50)
            .IsUnicode(true);

        builder.Property(e => e.Name)
            .HasColumnName("Name")
            .HasColumnType("nvarchar(200)")
            .IsRequired()
            .HasMaxLength(200)
            .IsUnicode(true);

        builder.Property(e => e.LegalName)
            .HasColumnName("LegalName")
            .HasColumnType("nvarchar(250)")
            .IsRequired(false)
            .HasMaxLength(250)
            .IsUnicode(true);

        builder.Property(e => e.CountryCode)
            .HasColumnName("CountryCode")
            .HasColumnType("char(2)")
            .IsRequired()
            .HasMaxLength(2)
            .IsUnicode(false)
            .IsFixedLength();

        builder.Property(e => e.DefaultCurrency)
            .HasColumnName("DefaultCurrency")
            .HasColumnType("char(3)")
            .IsRequired()
            .HasMaxLength(3)
            .IsUnicode(false)
            .IsFixedLength()
            .HasDefaultValueSql("'IRR'");

        builder.Property(e => e.DefaultTimeZoneId)
            .HasColumnName("DefaultTimeZoneId")
            .HasColumnType("nvarchar(100)")
            .IsRequired()
            .HasMaxLength(100)
            .IsUnicode(true)
            .HasDefaultValueSql("'Asia/Tehran'");

        builder.Property(e => e.Status)
            .HasColumnName("Status")
            .HasColumnType("tinyint")
            .IsRequired()
            .HasDefaultValueSql("1");

        builder.Property(e => e.CreatedAtUtc)
            .HasColumnName("CreatedAtUtc")
            .HasColumnType("datetime2(3)")
            .IsRequired()
            .HasPrecision(3)
            .HasDefaultValueSql("SYSUTCDATETIME()");

        builder.Property(e => e.UpdatedAtUtc)
            .HasColumnName("UpdatedAtUtc")
            .HasColumnType("datetime2(3)")
            .IsRequired(false)
            .HasPrecision(3);

        builder.Property(e => e.IsDeleted)
            .HasColumnName("IsDeleted")
            .HasColumnType("bit")
            .IsRequired()
            .HasDefaultValueSql("0");


        builder.HasIndex(e => e.TenantCode)
            .IsUnique()
            .HasDatabaseName("UQ_Tenants_Code");
    }
}
