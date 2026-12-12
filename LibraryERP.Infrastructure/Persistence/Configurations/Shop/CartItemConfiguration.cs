using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LibraryERP.Domain.Entities.Shop;

namespace LibraryERP.Infrastructure.Persistence.Configurations.Shop;

public sealed class CartItemConfiguration : IEntityTypeConfiguration<CartItem>
{
    public void Configure(EntityTypeBuilder<CartItem> builder)
    {
        builder.ToTable("CartItems", "shop", table =>
        {
            table.HasCheckConstraint("CK_CartItems_Values", "Quantity > 0 AND UnitPrice >= 0");
        });

        builder.HasKey(e => e.CartItemId)
            .HasName("PK_CartItems");

        builder.Property(e => e.CartItemId)
            .HasColumnName("CartItemId")
            .HasColumnType("bigint")
            .IsRequired()
            .UseIdentityColumn(1, 1);

        builder.Property(e => e.CartId)
            .HasColumnName("CartId")
            .HasColumnType("bigint")
            .IsRequired();

        builder.Property(e => e.ProductListingId)
            .HasColumnName("ProductListingId")
            .HasColumnType("bigint")
            .IsRequired();

        builder.Property(e => e.Quantity)
            .HasColumnName("Quantity")
            .HasColumnType("int")
            .IsRequired();

        builder.Property(e => e.UnitPrice)
            .HasColumnName("UnitPrice")
            .HasColumnType("decimal(19,4)")
            .IsRequired()
            .HasPrecision(19, 4);

        builder.Property(e => e.TenantId)
            .HasColumnName("TenantId")
            .HasColumnType("uniqueidentifier")
            .IsRequired();

        builder.Property(e => e.StorefrontId)
            .HasColumnName("StorefrontId")
            .HasColumnType("bigint")
            .IsRequired();

        builder.Property(e => e.CurrencyCode)
            .HasColumnName("CurrencyCode")
            .HasColumnType("char(3)")
            .IsRequired()
            .HasMaxLength(3)
            .IsUnicode(false)
            .IsFixedLength();


        builder.HasOne(e => e.Cart)
            .WithMany(p => p.CartItems)
            .HasForeignKey(e => new { e.TenantId, e.StorefrontId, e.CartId, e.CurrencyCode })
            .HasPrincipalKey(p => new { p.TenantId, p.StorefrontId, p.CartId, p.CurrencyCode })
            .HasConstraintName("FK_CartItems_CartStorefrontCurrency")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);

        builder.HasOne(e => e.ProductListing)
            .WithMany(p => p.CartItems)
            .HasForeignKey(e => new { e.TenantId, e.StorefrontId, e.ProductListingId, e.CurrencyCode })
            .HasPrincipalKey(p => new { p.TenantId, p.StorefrontId, p.ProductListingId, p.CurrencyCode })
            .HasConstraintName("FK_CartItems_ListingStorefrontCurrency")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);

        builder.HasIndex(e => new { e.TenantId, e.CartId, e.ProductListingId })
            .IsUnique()
            .HasDatabaseName("UQ_CartItems_OneListingPerCart");
    }
}
