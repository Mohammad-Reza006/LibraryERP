using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LibraryERP.Domain.Entities.Shop;

namespace LibraryERP.Infrastructure.Persistence.Configurations.Shop;

public sealed class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("Orders", "shop", table =>
        {
            table.HasCheckConstraint("CK_Orders_Totals", "Subtotal >= 0 AND DiscountTotal >= 0 AND ShippingTotal >= 0 AND GrandTotal >= 0");
            table.HasCheckConstraint("CK_Code_Orders_FulfillmentMethod", "FulfillmentMethod IN (1, 2)");
            table.HasCheckConstraint("CK_Code_Orders_OrderStatus", "OrderStatus IN (1, 2, 3, 4, 5, 6, 7)");
        });

        builder.HasKey(e => e.OrderId)
            .HasName("PK_Orders");

        builder.HasAlternateKey(e => new { e.TenantId, e.OrderId })
            .HasName("UQ_Orders_Tenant_Id");

        builder.HasAlternateKey(e => new { e.TenantId, e.StorefrontId, e.OrderId, e.CurrencyCode })
            .HasName("UQ_Orders_Tenant_Storefront_Currency");

        builder.HasAlternateKey(e => new { e.TenantId, e.OrderId, e.FulfillmentMethod })
            .HasName("UQ_Orders_Tenant_Order_FulfillmentMethod");

        builder.Property(e => e.OrderId)
            .HasColumnName("OrderId")
            .HasColumnType("bigint")
            .IsRequired()
            .UseIdentityColumn(1, 1);

        builder.Property(e => e.TenantId)
            .HasColumnName("TenantId")
            .HasColumnType("uniqueidentifier")
            .IsRequired();

        builder.Property(e => e.BranchId)
            .HasColumnName("BranchId")
            .HasColumnType("uniqueidentifier")
            .IsRequired(false);

        builder.Property(e => e.CustomerProfileId)
            .HasColumnName("CustomerProfileId")
            .HasColumnType("bigint")
            .IsRequired();

        builder.Property(e => e.OrderNumber)
            .HasColumnName("OrderNumber")
            .HasColumnType("nvarchar(60)")
            .IsRequired()
            .HasMaxLength(60)
            .IsUnicode(true);

        builder.Property(e => e.FulfillmentMethod)
            .HasColumnName("FulfillmentMethod")
            .HasColumnType("tinyint")
            .IsRequired()
            .HasConversion<byte>();

        builder.Property(e => e.OrderStatus)
            .HasColumnName("OrderStatus")
            .HasColumnType("tinyint")
            .IsRequired()
            .HasConversion<byte>();

        builder.Property(e => e.Subtotal)
            .HasColumnName("Subtotal")
            .HasColumnType("decimal(19,4)")
            .IsRequired()
            .HasPrecision(19, 4);

        builder.Property(e => e.DiscountTotal)
            .HasColumnName("DiscountTotal")
            .HasColumnType("decimal(19,4)")
            .IsRequired()
            .HasPrecision(19, 4)
            .HasDefaultValueSql("0");

        builder.Property(e => e.ShippingTotal)
            .HasColumnName("ShippingTotal")
            .HasColumnType("decimal(19,4)")
            .IsRequired()
            .HasPrecision(19, 4)
            .HasDefaultValueSql("0");

        builder.Property(e => e.GrandTotal)
            .HasColumnName("GrandTotal")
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

        builder.Property(e => e.CreatedAtUtc)
            .HasColumnName("CreatedAtUtc")
            .HasColumnType("datetime2(3)")
            .IsRequired()
            .HasPrecision(3)
            .HasDefaultValueSql("SYSUTCDATETIME()");

        builder.Property(e => e.RowVersion)
            .HasColumnName("RowVersion")
            .HasColumnType("rowversion")
            .IsRequired()
            .IsRowVersion();

        builder.Property(e => e.StorefrontId)
            .HasColumnName("StorefrontId")
            .HasColumnType("bigint")
            .IsRequired();


        builder.HasOne(e => e.CustomerProfile)
            .WithMany(p => p.Orders)
            .HasForeignKey(e => new { e.TenantId, e.CustomerProfileId })
            .HasPrincipalKey(p => new { p.TenantId, p.CustomerProfileId })
            .HasConstraintName("FK_Orders_Customer")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);

        builder.HasOne(e => e.Branch)
            .WithMany(p => p.Orders)
            .HasForeignKey(e => new { e.TenantId, e.BranchId })
            .HasPrincipalKey(p => new { p.TenantId, p.BranchId })
            .HasConstraintName("FK_Orders_Branch")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(false);

        builder.HasOne(e => e.Storefront)
            .WithMany(p => p.Orders)
            .HasForeignKey(e => new { e.TenantId, e.StorefrontId })
            .HasPrincipalKey(p => new { p.TenantId, p.StorefrontId })
            .HasConstraintName("FK_Orders_StorefrontTenant")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);

        builder.HasIndex(e => new { e.TenantId, e.OrderNumber })
            .IsUnique()
            .HasDatabaseName("UQ_Orders_Number");

        var index_IX_Orders_Tenant_Created = builder.HasIndex(e => new { e.TenantId, e.CreatedAtUtc })
            .HasDatabaseName("IX_Orders_Tenant_Created");
        index_IX_Orders_Tenant_Created.IsDescending(false, true);
    }
}
