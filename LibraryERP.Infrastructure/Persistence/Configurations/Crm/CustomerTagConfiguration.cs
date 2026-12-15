using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LibraryERP.Domain.Entities.Crm;

namespace LibraryERP.Infrastructure.Persistence.Configurations.Crm;

public sealed class CustomerTagConfiguration : IEntityTypeConfiguration<CustomerTag>
{
    public void Configure(EntityTypeBuilder<CustomerTag> builder)
    {
        builder.ToTable("CustomerTags", "crm");

        builder.HasKey(e => e.CustomerTagId)
            .HasName("PK_CustomerTags");

        builder.HasAlternateKey(e => new { e.TenantId, e.CustomerTagId })
            .HasName("UQ_CustomerTags_Tenant_Id");

        builder.Property(e => e.CustomerTagId)
            .HasColumnName("CustomerTagId")
            .HasColumnType("bigint")
            .IsRequired()
            .UseIdentityColumn(1, 1);

        builder.Property(e => e.TenantId)
            .HasColumnName("TenantId")
            .HasColumnType("uniqueidentifier")
            .IsRequired();

        builder.Property(e => e.Name)
            .HasColumnName("Name")
            .HasColumnType("nvarchar(80)")
            .IsRequired()
            .HasMaxLength(80)
            .IsUnicode(true);

        builder.Property(e => e.ColorHex)
            .HasColumnName("ColorHex")
            .HasColumnType("char(7)")
            .IsRequired(false)
            .HasMaxLength(7)
            .IsUnicode(false)
            .IsFixedLength();


        builder.HasOne(e => e.Tenant)
            .WithMany(p => p.CustomerTags)
            .HasForeignKey(e => e.TenantId)
            .HasPrincipalKey(p => p.TenantId)
            .HasConstraintName("FK_CustomerTags_Tenant")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);

        builder.HasIndex(e => new { e.TenantId, e.Name })
            .IsUnique()
            .HasDatabaseName("UQ_CustomerTags");
    }
}
