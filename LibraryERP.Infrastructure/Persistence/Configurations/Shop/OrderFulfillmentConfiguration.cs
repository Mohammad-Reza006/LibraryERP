using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LibraryERP.Domain.Entities.Shop;

namespace LibraryERP.Infrastructure.Persistence.Configurations.Shop;

public sealed class OrderFulfillmentConfiguration : IEntityTypeConfiguration<OrderFulfillment>
{
    public void Configure(EntityTypeBuilder<OrderFulfillment> builder)
    {
        builder.ToTable("OrderFulfillments", "shop", table =>
        {
            table.HasCheckConstraint("CK_OrderFulfillments_CompletedAfterDispatch", "CompletedAtUtc IS NULL OR DispatchedAtUtc IS NULL OR CompletedAtUtc >= DispatchedAtUtc");
            table.HasCheckConstraint("CK_Code_OrderFulfillments_FulfillmentType", "FulfillmentType IN (1, 2)");
            table.HasCheckConstraint("CK_Code_OrderFulfillments_Status", "Status IN (1, 2, 3, 4, 5, 6, 7)");
            table.HasCheckConstraint("CK_OrderFulfillments_Status_CompatibleWithType", "(FulfillmentType = 1 AND Status IN (1, 2, 3, 5, 6, 7)) OR (FulfillmentType = 2 AND Status IN (1, 2, 4, 5, 6, 7))");
        });

        builder.HasKey(e => e.OrderFulfillmentId)
            .HasName("PK_OrderFulfillments");

        builder.Property(e => e.OrderFulfillmentId)
            .HasColumnName("OrderFulfillmentId")
            .HasColumnType("bigint")
            .IsRequired()
            .UseIdentityColumn(1, 1);

        builder.Property(e => e.OrderId)
            .HasColumnName("OrderId")
            .HasColumnType("bigint")
            .IsRequired();

        builder.Property(e => e.FulfillmentType)
            .HasColumnName("FulfillmentType")
            .HasColumnType("tinyint")
            .IsRequired()
            .HasConversion<byte>();

        builder.Property(e => e.BranchId)
            .HasColumnName("BranchId")
            .HasColumnType("uniqueidentifier")
            .IsRequired(false);

        builder.Property(e => e.RecipientName)
            .HasColumnName("RecipientName")
            .HasColumnType("nvarchar(200)")
            .IsRequired(false)
            .HasMaxLength(200)
            .IsUnicode(true);

        builder.Property(e => e.DeliveryAddress)
            .HasColumnName("DeliveryAddress")
            .HasColumnType("nvarchar(1000)")
            .IsRequired(false)
            .HasMaxLength(1000)
            .IsUnicode(true);

        builder.Property(e => e.TrackingNumber)
            .HasColumnName("TrackingNumber")
            .HasColumnType("nvarchar(100)")
            .IsRequired(false)
            .HasMaxLength(100)
            .IsUnicode(true);

        builder.Property(e => e.Status)
            .HasColumnName("Status")
            .HasColumnType("tinyint")
            .IsRequired()
            .HasConversion<byte>();

        builder.Property(e => e.DispatchedAtUtc)
            .HasColumnName("DispatchedAtUtc")
            .HasColumnType("datetime2(3)")
            .IsRequired(false)
            .HasPrecision(3);

        builder.Property(e => e.CompletedAtUtc)
            .HasColumnName("CompletedAtUtc")
            .HasColumnType("datetime2(3)")
            .IsRequired(false)
            .HasPrecision(3);

        builder.Property(e => e.TenantId)
            .HasColumnName("TenantId")
            .HasColumnType("uniqueidentifier")
            .IsRequired();


        builder.HasOne(e => e.Order)
            .WithMany(p => p.OrderFulfillmentsAsOrder)
            .HasForeignKey(e => new { e.TenantId, e.OrderId })
            .HasPrincipalKey(p => new { p.TenantId, p.OrderId })
            .HasConstraintName("FK_OrderFulfillments_OrderTenant")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);

        builder.HasOne(e => e.Branch)
            .WithMany(p => p.OrderFulfillments)
            .HasForeignKey(e => new { e.TenantId, e.BranchId })
            .HasPrincipalKey(p => new { p.TenantId, p.BranchId })
            .HasConstraintName("FK_OrderFulfillments_BranchTenant")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(false);

        builder.HasOne(e => e.OrderByFulfillmentMethod)
            .WithMany(p => p.OrderFulfillmentsAsOrderByFulfillmentMethod)
            .HasForeignKey(e => new { e.TenantId, e.OrderId, e.FulfillmentType })
            .HasPrincipalKey(p => new { p.TenantId, p.OrderId, p.FulfillmentMethod })
            .HasConstraintName("FK_OrderFulfillments_Order_FulfillmentMethod")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);
    }
}
