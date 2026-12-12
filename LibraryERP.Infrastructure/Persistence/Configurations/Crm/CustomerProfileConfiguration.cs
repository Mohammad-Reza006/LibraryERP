using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LibraryERP.Domain.Entities.Crm;

namespace LibraryERP.Infrastructure.Persistence.Configurations.Crm;

public sealed class CustomerProfileConfiguration : IEntityTypeConfiguration<CustomerProfile>
{
    public void Configure(EntityTypeBuilder<CustomerProfile> builder)
    {
        builder.ToTable("CustomerProfiles", "crm", table =>
        {
            table.HasCheckConstraint("CK_CustomerProfiles_Gender", "Gender IN (0, 1, 2, 3)");
            table.HasCheckConstraint("CK_Code_CustomerProfiles_Status", "Status IN (1, 2, 3, 4)");
        });

        builder.HasKey(e => e.CustomerProfileId)
            .HasName("PK_CustomerProfiles");

        builder.HasAlternateKey(e => new { e.TenantId, e.CustomerProfileId })
            .HasName("UQ_CustomerProfiles_Tenant_Id");

        builder.Property(e => e.CustomerProfileId)
            .HasColumnName("CustomerProfileId")
            .HasColumnType("bigint")
            .IsRequired()
            .UseIdentityColumn(1, 1);

        builder.Property(e => e.TenantId)
            .HasColumnName("TenantId")
            .HasColumnType("uniqueidentifier")
            .IsRequired();

        builder.Property(e => e.UserId)
            .HasColumnName("UserId")
            .HasColumnType("uniqueidentifier")
            .IsRequired(false);

        builder.Property(e => e.CustomerNumber)
            .HasColumnName("CustomerNumber")
            .HasColumnType("nvarchar(60)")
            .IsRequired()
            .HasMaxLength(60)
            .IsUnicode(true);

        builder.Property(e => e.FirstName)
            .HasColumnName("FirstName")
            .HasColumnType("nvarchar(100)")
            .IsRequired()
            .HasMaxLength(100)
            .IsUnicode(true);

        builder.Property(e => e.LastName)
            .HasColumnName("LastName")
            .HasColumnType("nvarchar(100)")
            .IsRequired()
            .HasMaxLength(100)
            .IsUnicode(true);

        builder.Property(e => e.DateOfBirth)
            .HasColumnName("DateOfBirth")
            .HasColumnType("date")
            .IsRequired(false);

        builder.Property(e => e.PreferredLanguageCode)
            .HasColumnName("PreferredLanguageCode")
            .HasColumnType("nvarchar(10)")
            .IsRequired(false)
            .HasMaxLength(10)
            .IsUnicode(true);

        builder.Property(e => e.Status)
            .HasColumnName("Status")
            .HasColumnType("tinyint")
            .IsRequired()
            .HasDefaultValueSql("1")
            .HasConversion<byte>();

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

        builder.Property(e => e.RowVersion)
            .HasColumnName("RowVersion")
            .HasColumnType("rowversion")
            .IsRequired()
            .IsRowVersion();

        builder.Property(e => e.NationalIN)
            .HasColumnName("NationalIN")
            .HasColumnType("nvarchar(100)")
            .IsRequired(false)
            .HasMaxLength(100)
            .IsUnicode(true);

        builder.Property(e => e.Gender)
            .HasColumnName("Gender")
            .HasColumnType("tinyint")
            .IsRequired()
            .HasDefaultValueSql("(0)")
            .HasConversion<byte>();

        builder.Property(e => e.Notes)
            .HasColumnName("Notes")
            .HasColumnType("nvarchar(max)")
            .IsRequired(false)
            .IsUnicode(true);


        builder.HasOne(e => e.Tenant)
            .WithMany(p => p.CustomerProfiles)
            .HasForeignKey(e => e.TenantId)
            .HasPrincipalKey(p => p.TenantId)
            .HasConstraintName("FK_CustomerProfiles_Tenant")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);

        builder.HasOne(e => e.UserTenantAccess)
            .WithMany(p => p.CustomerProfiles)
            .HasForeignKey(e => new { e.UserId, e.TenantId })
            .HasPrincipalKey(p => new { p.UserId, p.TenantId })
            .HasConstraintName("FK_CustomerProfiles_TenantAccess")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(false);

        builder.HasIndex(e => new { e.TenantId, e.CustomerNumber })
            .IsUnique()
            .HasDatabaseName("UQ_CustomerProfiles_Number");

        builder.HasIndex(e => new { e.TenantId, e.LastName, e.FirstName })
            .HasFilter("IsDeleted = 0")
            .HasDatabaseName("IX_Customers_Tenant_Name");

        builder.HasIndex(e => new { e.TenantId, e.NationalIN })
            .IsUnique()
            .HasFilter("NationalIN IS NOT NULL")
            .HasDatabaseName("UX_CustomerProfiles_Tenant_NationalIN");
    }
}
