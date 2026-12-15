using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LibraryERP.Domain.Entities.Inventory;

namespace LibraryERP.Infrastructure.Persistence.Configurations.Inventory;

public sealed class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products", "inventory", table =>
        {
            table.HasCheckConstraint("CK_Products_UnitOfMeasure_NotBlank", "LEN(LTRIM(RTRIM(UnitOfMeasure))) > 0");
            table.HasCheckConstraint("CK_Code_Products_ProductType", "ProductType IN (1, 2)");
            table.HasCheckConstraint("CK_Products_ProductType_BookEdition", "(ProductType = 1 AND BookEditionId IS NULL) OR (ProductType = 2 AND BookEditionId IS NOT NULL)");
        });

        builder.HasKey(e => e.ProductId)
            .HasName("PK_Products");

        builder.HasAlternateKey(e => new { e.TenantId, e.ProductId })
            .HasName("UQ_Products_Tenant_Id");

        builder.Property(e => e.ProductId)
            .HasColumnName("ProductId")
            .HasColumnType("bigint")
            .IsRequired()
            .UseIdentityColumn(1, 1);

        builder.Property(e => e.TenantId)
            .HasColumnName("TenantId")
            .HasColumnType("uniqueidentifier")
            .IsRequired();

        builder.Property(e => e.SKU)
            .HasColumnName("SKU")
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

        builder.Property(e => e.ProductType)
            .HasColumnName("ProductType")
            .HasColumnType("tinyint")
            .IsRequired()
            .HasConversion<byte>();

        builder.Property(e => e.UnitOfMeasure)
            .HasColumnName("UnitOfMeasure")
            .HasColumnType("nvarchar(30)")
            .IsRequired()
            .HasMaxLength(30)
            .IsUnicode(true);

        builder.Property(e => e.IsActive)
            .HasColumnName("IsActive")
            .HasColumnType("bit")
            .IsRequired()
            .HasDefaultValueSql("1");

        builder.Property(e => e.BookEditionId)
            .HasColumnName("BookEditionId")
            .HasColumnType("bigint")
            .IsRequired(false);


        builder.HasOne(e => e.Tenant)
            .WithMany(p => p.Products)
            .HasForeignKey(e => e.TenantId)
            .HasPrincipalKey(p => p.TenantId)
            .HasConstraintName("FK_Products_Tenant")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);

        builder.HasOne(e => e.BookEdition)
            .WithMany(p => p.Products)
            .HasForeignKey(e => e.BookEditionId)
            .HasPrincipalKey(p => p.BookEditionId)
            .HasConstraintName("FK_Products_BookEdition")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(false);

        builder.HasIndex(e => new { e.TenantId, e.SKU })
            .IsUnique()
            .HasDatabaseName("UQ_Products_SKU");

        builder.HasIndex(e => new { e.TenantId, e.BookEditionId })
            .IsUnique()
            .HasFilter("BookEditionId IS NOT NULL")
            .HasDatabaseName("UX_Products_Tenant_BookEdition");
    }
}
