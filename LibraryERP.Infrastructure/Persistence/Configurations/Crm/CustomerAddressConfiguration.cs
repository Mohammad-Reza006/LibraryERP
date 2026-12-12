using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LibraryERP.Domain.Entities.Crm;

namespace LibraryERP.Infrastructure.Persistence.Configurations.Crm;

public sealed class CustomerAddressConfiguration : IEntityTypeConfiguration<CustomerAddress>
{
    public void Configure(EntityTypeBuilder<CustomerAddress> builder)
    {
        builder.ToTable("CustomerAddresses", "crm");

        builder.HasKey(e => e.CustomerAddressId)
            .HasName("PK_CustomerAddresses");

        builder.Property(e => e.CustomerAddressId)
            .HasColumnName("CustomerAddressId")
            .HasColumnType("bigint")
            .IsRequired()
            .UseIdentityColumn(1, 1);

        builder.Property(e => e.TenantId)
            .HasColumnName("TenantId")
            .HasColumnType("uniqueidentifier")
            .IsRequired();

        builder.Property(e => e.CustomerProfileId)
            .HasColumnName("CustomerProfileId")
            .HasColumnType("bigint")
            .IsRequired();

        builder.Property(e => e.AddressLabel)
            .HasColumnName("AddressLabel")
            .HasColumnType("nvarchar(80)")
            .IsRequired(false)
            .HasMaxLength(80)
            .IsUnicode(true);

        builder.Property(e => e.AddressLine)
            .HasColumnName("AddressLine")
            .HasColumnType("nvarchar(500)")
            .IsRequired()
            .HasMaxLength(500)
            .IsUnicode(true);

        builder.Property(e => e.City)
            .HasColumnName("City")
            .HasColumnType("nvarchar(100)")
            .IsRequired()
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

        builder.Property(e => e.IsDefault)
            .HasColumnName("IsDefault")
            .HasColumnType("bit")
            .IsRequired()
            .HasDefaultValueSql("0");


        builder.HasOne(e => e.CustomerProfile)
            .WithMany(p => p.CustomerAddresses)
            .HasForeignKey(e => new { e.TenantId, e.CustomerProfileId })
            .HasPrincipalKey(p => new { p.TenantId, p.CustomerProfileId })
            .HasConstraintName("FK_CustomerAddresses_Customer")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);

        builder.HasIndex(e => new { e.TenantId, e.CustomerProfileId })
            .IsUnique()
            .HasFilter("IsDefault = 1")
            .HasDatabaseName("UX_CustomerAddresses_OneDefaultPerCustomer");
    }
}
