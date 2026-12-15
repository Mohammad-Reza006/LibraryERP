using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LibraryERP.Domain.Entities.Crm;

namespace LibraryERP.Infrastructure.Persistence.Configurations.Crm;

public sealed class CustomerContactConfiguration : IEntityTypeConfiguration<CustomerContact>
{
    public void Configure(EntityTypeBuilder<CustomerContact> builder)
    {
        builder.ToTable("CustomerContacts", "crm", table =>
        {
            table.HasCheckConstraint("CK_Code_CustomerContacts_ContactType", "ContactType IN (1, 2, 3, 4)");
        });

        builder.HasKey(e => e.CustomerContactId)
            .HasName("PK_CustomerContacts");

        builder.Property(e => e.CustomerContactId)
            .HasColumnName("CustomerContactId")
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

        builder.Property(e => e.ContactType)
            .HasColumnName("ContactType")
            .HasColumnType("tinyint")
            .IsRequired()
            .HasConversion<byte>();

        builder.Property(e => e.ContactValue)
            .HasColumnName("ContactValue")
            .HasColumnType("nvarchar(300)")
            .IsRequired()
            .HasMaxLength(300)
            .IsUnicode(true);

        builder.Property(e => e.IsPrimary)
            .HasColumnName("IsPrimary")
            .HasColumnType("bit")
            .IsRequired()
            .HasDefaultValueSql("0");

        builder.Property(e => e.IsVerified)
            .HasColumnName("IsVerified")
            .HasColumnType("bit")
            .IsRequired()
            .HasDefaultValueSql("0");


        builder.HasOne(e => e.CustomerProfile)
            .WithMany(p => p.CustomerContacts)
            .HasForeignKey(e => new { e.TenantId, e.CustomerProfileId })
            .HasPrincipalKey(p => new { p.TenantId, p.CustomerProfileId })
            .HasConstraintName("FK_CustomerContacts_Customer")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);

        builder.HasIndex(e => new { e.TenantId, e.CustomerProfileId, e.ContactType })
            .IsUnique()
            .HasFilter("IsPrimary = 1")
            .HasDatabaseName("UX_CustomerContacts_OnePrimaryPerType");
    }
}
