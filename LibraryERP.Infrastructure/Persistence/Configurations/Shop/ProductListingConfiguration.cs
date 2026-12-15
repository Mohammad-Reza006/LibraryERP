using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LibraryERP.Domain.Entities.Shop;

namespace LibraryERP.Infrastructure.Persistence.Configurations.Shop;

public sealed class ProductListingConfiguration : IEntityTypeConfiguration<ProductListing>
{
    public void Configure(EntityTypeBuilder<ProductListing> builder)
    {
        builder.ToTable("ProductListings", "shop", table =>
        {
            table.HasCheckConstraint("CK_ProductListings_Price", "Price >= 0");
        });

        builder.HasKey(e => e.ProductListingId)
            .HasName("PK_ProductListings");

        builder.HasAlternateKey(e => new { e.TenantId, e.ProductListingId })
            .HasName("UQ_ProductListings_Tenant_Id");

        builder.HasAlternateKey(e => new { e.TenantId, e.StorefrontId, e.ProductListingId, e.CurrencyCode })
            .HasName("UQ_ProductListings_Tenant_Storefront_Currency");

        builder.Property(e => e.ProductListingId)
            .HasColumnName("ProductListingId")
            .HasColumnType("bigint")
            .IsRequired()
            .UseIdentityColumn(1, 1);

        builder.Property(e => e.TenantId)
            .HasColumnName("TenantId")
            .HasColumnType("uniqueidentifier")
            .IsRequired();

        builder.Property(e => e.StorefrontId)
            .HasColumnName("StorefrontId")
            .HasColumnType("bigint")
            .IsRequired();

        builder.Property(e => e.ProductId)
            .HasColumnName("ProductId")
            .HasColumnType("bigint")
            .IsRequired(false);

        builder.Property(e => e.BookEditionId)
            .HasColumnName("BookEditionId")
            .HasColumnType("bigint")
            .IsRequired(false);

        builder.Property(e => e.DisplayName)
            .HasColumnName("DisplayName")
            .HasColumnType("nvarchar(250)")
            .IsRequired()
            .HasMaxLength(250)
            .IsUnicode(true);

        builder.Property(e => e.Description)
            .HasColumnName("Description")
            .HasColumnType("nvarchar(max)")
            .IsRequired(false)
            .IsUnicode(true);

        builder.Property(e => e.Price)
            .HasColumnName("Price")
            .HasColumnType("decimal(19,4)")
            .IsRequired()
            .HasPrecision(19, 4);

        builder.Property(e => e.CurrencyCode)
            .HasColumnName("CurrencyCode")
            .HasColumnType("char(3)")
            .IsRequired()
            .HasMaxLength(3)
            .IsUnicode(false)
            .IsFixedLength();

        builder.Property(e => e.IsPublished)
            .HasColumnName("IsPublished")
            .HasColumnType("bit")
            .IsRequired()
            .HasDefaultValueSql("0");


        builder.HasOne(e => e.Storefront)
            .WithMany(p => p.ProductListings)
            .HasForeignKey(e => new { e.TenantId, e.StorefrontId })
            .HasPrincipalKey(p => new { p.TenantId, p.StorefrontId })
            .HasConstraintName("FK_ProductListings_Storefront")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);

        builder.HasOne(e => e.Product)
            .WithMany(p => p.ProductListings)
            .HasForeignKey(e => new { e.TenantId, e.ProductId })
            .HasPrincipalKey(p => new { p.TenantId, p.ProductId })
            .HasConstraintName("FK_ProductListings_Product")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(false);
    }
}
