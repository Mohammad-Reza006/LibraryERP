using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LibraryERP.Domain.Entities.Shop;

namespace LibraryERP.Infrastructure.Persistence.Configurations.Shop;

public sealed class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        builder.ToTable("OrderItems", "shop", table =>
        {
            table.HasCheckConstraint("CK_OrderItems_Values", "Quantity > 0 AND UnitPrice >= 0 AND LineTotal >= 0");
            table.HasCheckConstraint("CK_OrderItems_LineTotal", "LineTotal = CONVERT(decimal(19,4), Quantity * UnitPrice)");
        });

        builder.HasKey(e => e.OrderItemId)
            .HasName("PK_OrderItems");

        builder.Property(e => e.OrderItemId)
            .HasColumnName("OrderItemId")
            .HasColumnType("bigint")
            .IsRequired()
            .UseIdentityColumn(1, 1);

        builder.Property(e => e.OrderId)
            .HasColumnName("OrderId")
            .HasColumnType("bigint")
            .IsRequired();

        builder.Property(e => e.ProductListingId)
            .HasColumnName("ProductListingId")
            .HasColumnType("bigint")
            .IsRequired();

        builder.Property(e => e.ItemNameSnapshot)
            .HasColumnName("ItemNameSnapshot")
            .HasColumnType("nvarchar(250)")
            .IsRequired()
            .HasMaxLength(250)
            .IsUnicode(true);

        builder.Property(e => e.SKUOrISBN)
            .HasColumnName("SKUOrISBN")
            .HasColumnType("nvarchar(80)")
            .IsRequired(false)
            .HasMaxLength(80)
            .IsUnicode(true);

        builder.Property(e => e.Quantity)
            .HasColumnName("Quantity")
            .HasColumnType("int")
            .IsRequired();

        builder.Property(e => e.UnitPrice)
            .HasColumnName("UnitPrice")
            .HasColumnType("decimal(19,4)")
            .IsRequired()
            .HasPrecision(19, 4);

        builder.Property(e => e.LineTotal)
            .HasColumnName("LineTotal")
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


        builder.HasOne(e => e.ProductListing)
            .WithMany(p => p.OrderItems)
            .HasForeignKey(e => new { e.TenantId, e.ProductListingId })
            .HasPrincipalKey(p => new { p.TenantId, p.ProductListingId })
            .HasConstraintName("FK_OrderItems_ListingTenant")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);

        builder.HasOne(e => e.Order)
            .WithMany(p => p.OrderItems)
            .HasForeignKey(e => new { e.TenantId, e.StorefrontId, e.OrderId, e.CurrencyCode })
            .HasPrincipalKey(p => new { p.TenantId, p.StorefrontId, p.OrderId, p.CurrencyCode })
            .HasConstraintName("FK_OrderItems_OrderStorefrontCurrency")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);
    }
}
