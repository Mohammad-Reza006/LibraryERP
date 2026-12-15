using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LibraryERP.Domain.Entities.Inventory;

namespace LibraryERP.Infrastructure.Persistence.Configurations.Inventory;

public sealed class SupplierConfiguration : IEntityTypeConfiguration<Supplier>
{
    public void Configure(EntityTypeBuilder<Supplier> builder)
    {
        builder.ToTable("Suppliers", "inventory");

        builder.HasKey(e => e.SupplierId)
            .HasName("PK_Suppliers");

        builder.Property(e => e.SupplierId)
            .HasColumnName("SupplierId")
            .HasColumnType("bigint")
            .IsRequired()
            .UseIdentityColumn(1, 1);

        builder.Property(e => e.TenantId)
            .HasColumnName("TenantId")
            .HasColumnType("uniqueidentifier")
            .IsRequired();

        builder.Property(e => e.Name)
            .HasColumnName("Name")
            .HasColumnType("nvarchar(200)")
            .IsRequired()
            .HasMaxLength(200)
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

        builder.Property(e => e.IsActive)
            .HasColumnName("IsActive")
            .HasColumnType("bit")
            .IsRequired()
            .HasDefaultValueSql("1");


        builder.HasOne(e => e.Tenant)
            .WithMany(p => p.Suppliers)
            .HasForeignKey(e => e.TenantId)
            .HasPrincipalKey(p => p.TenantId)
            .HasConstraintName("FK_Suppliers_Tenant")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);

        builder.HasIndex(e => new { e.TenantId, e.SupplierId })
            .IsUnique()
            .HasDatabaseName("UQ_Suppliers_Tenant_Id");
    }
}
