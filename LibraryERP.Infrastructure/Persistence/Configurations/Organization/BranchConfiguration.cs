using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LibraryERP.Domain.Entities.Organization;

namespace LibraryERP.Infrastructure.Persistence.Configurations.Organization;

public sealed class BranchConfiguration : IEntityTypeConfiguration<Branch>
{
    public void Configure(EntityTypeBuilder<Branch> builder)
    {
        builder.ToTable("Branches", "organization", table =>
        {
            table.HasCheckConstraint("CK_Branches_Lat", "Latitude IS NULL OR Latitude BETWEEN -90 AND 90");
            table.HasCheckConstraint("CK_Branches_Lon", "Longitude IS NULL OR Longitude BETWEEN -180 AND 180");
            table.HasCheckConstraint("CK_Branches_Location_Pair", "(Latitude IS NULL AND Longitude IS NULL)\n            OR\n            (Latitude IS NOT NULL AND Longitude IS NOT NULL)");
        });

        builder.HasKey(e => e.BranchId)
            .HasName("PK_Branches");

        builder.HasAlternateKey(e => new { e.TenantId, e.BranchId })
            .HasName("UQ_Branches_Tenant_Branch");

        builder.Property(e => e.BranchId)
            .HasColumnName("BranchId")
            .HasColumnType("uniqueidentifier")
            .IsRequired()
            .HasDefaultValueSql("NEWSEQUENTIALID()");

        builder.Property(e => e.TenantId)
            .HasColumnName("TenantId")
            .HasColumnType("uniqueidentifier")
            .IsRequired();

        builder.Property(e => e.BranchCode)
            .HasColumnName("BranchCode")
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

        builder.Property(e => e.AddressLine)
            .HasColumnName("AddressLine")
            .HasColumnType("nvarchar(500)")
            .IsRequired(false)
            .HasMaxLength(500)
            .IsUnicode(true);

        builder.Property(e => e.City)
            .HasColumnName("City")
            .HasColumnType("nvarchar(100)")
            .IsRequired(false)
            .HasMaxLength(100)
            .IsUnicode(true);

        builder.Property(e => e.Region)
            .HasColumnName("Region")
            .HasColumnType("nvarchar(100)")
            .IsRequired(false)
            .HasMaxLength(100)
            .IsUnicode(true);

        builder.Property(e => e.PostalCode)
            .HasColumnName("PostalCode")
            .HasColumnType("nvarchar(30)")
            .IsRequired(false)
            .HasMaxLength(30)
            .IsUnicode(true);

        builder.Property(e => e.CountryCode)
            .HasColumnName("CountryCode")
            .HasColumnType("char(2)")
            .IsRequired()
            .HasMaxLength(2)
            .IsUnicode(false)
            .IsFixedLength();

        builder.Property(e => e.Latitude)
            .HasColumnName("Latitude")
            .HasColumnType("decimal(9,6)")
            .IsRequired(false)
            .HasPrecision(9, 6);

        builder.Property(e => e.Longitude)
            .HasColumnName("Longitude")
            .HasColumnType("decimal(9,6)")
            .IsRequired(false)
            .HasPrecision(9, 6);

        builder.Property(e => e.TimeZoneId)
            .HasColumnName("TimeZoneId")
            .HasColumnType("nvarchar(100)")
            .IsRequired(false)
            .HasMaxLength(100)
            .IsUnicode(true);

        builder.Property(e => e.Phone)
            .HasColumnName("Phone")
            .HasColumnType("nvarchar(40)")
            .IsRequired(false)
            .HasMaxLength(40)
            .IsUnicode(true);

        builder.Property(e => e.Email)
            .HasColumnName("Email")
            .HasColumnType("nvarchar(254)")
            .IsRequired(false)
            .HasMaxLength(254)
            .IsUnicode(true);

        builder.Property(e => e.IsPublic)
            .HasColumnName("IsPublic")
            .HasColumnType("bit")
            .IsRequired()
            .HasDefaultValueSql("0");

        builder.Property(e => e.IsActive)
            .HasColumnName("IsActive")
            .HasColumnType("bit")
            .IsRequired()
            .HasDefaultValueSql("1");

        builder.Property(e => e.CreatedAtUtc)
            .HasColumnName("CreatedAtUtc")
            .HasColumnType("datetime2(3)")
            .IsRequired()
            .HasPrecision(3)
            .HasDefaultValueSql("SYSUTCDATETIME()");


        builder.HasOne(e => e.Tenant)
            .WithMany(p => p.Branches)
            .HasForeignKey(e => e.TenantId)
            .HasPrincipalKey(p => p.TenantId)
            .HasConstraintName("FK_Branches_Tenant")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);

        builder.HasIndex(e => new { e.TenantId, e.BranchCode })
            .IsUnique()
            .HasDatabaseName("UQ_Branches_Code");

        builder.HasIndex(e => new { e.TenantId, e.IsActive })
            .HasDatabaseName("IX_Branches_Tenant_Active");
    }
}
