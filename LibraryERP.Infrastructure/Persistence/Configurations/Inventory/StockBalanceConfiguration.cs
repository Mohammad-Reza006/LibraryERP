using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LibraryERP.Domain.Entities.Inventory;

namespace LibraryERP.Infrastructure.Persistence.Configurations.Inventory;

public sealed class StockBalanceConfiguration : IEntityTypeConfiguration<StockBalance>
{
    public void Configure(EntityTypeBuilder<StockBalance> builder)
    {
        builder.ToTable("StockBalances", "inventory", table =>
        {
            table.HasCheckConstraint("CK_StockBalances_Qty", "QuantityOnHand >= 0 AND QuantityReserved >= 0 AND QuantityReserved <= QuantityOnHand");
        });

        builder.HasKey(e => e.StockBalanceId)
            .HasName("PK_StockBalances");

        builder.Property(e => e.StockBalanceId)
            .HasColumnName("StockBalanceId")
            .HasColumnType("bigint")
            .IsRequired()
            .UseIdentityColumn(1, 1);

        builder.Property(e => e.TenantId)
            .HasColumnName("TenantId")
            .HasColumnType("uniqueidentifier")
            .IsRequired();

        builder.Property(e => e.WarehouseId)
            .HasColumnName("WarehouseId")
            .HasColumnType("bigint")
            .IsRequired();

        builder.Property(e => e.ProductId)
            .HasColumnName("ProductId")
            .HasColumnType("bigint")
            .IsRequired();

        builder.Property(e => e.QuantityOnHand)
            .HasColumnName("QuantityOnHand")
            .HasColumnType("decimal(19,4)")
            .IsRequired()
            .HasPrecision(19, 4)
            .HasDefaultValueSql("0");

        builder.Property(e => e.QuantityReserved)
            .HasColumnName("QuantityReserved")
            .HasColumnType("decimal(19,4)")
            .IsRequired()
            .HasPrecision(19, 4)
            .HasDefaultValueSql("0");

        builder.Property(e => e.RowVersion)
            .HasColumnName("RowVersion")
            .HasColumnType("rowversion")
            .IsRequired()
            .IsRowVersion();


        builder.HasOne(e => e.Warehouse)
            .WithMany(p => p.StockBalances)
            .HasForeignKey(e => new { e.TenantId, e.WarehouseId })
            .HasPrincipalKey(p => new { p.TenantId, p.WarehouseId })
            .HasConstraintName("FK_StockBalances_Warehouse")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);

        builder.HasOne(e => e.Product)
            .WithMany(p => p.StockBalances)
            .HasForeignKey(e => new { e.TenantId, e.ProductId })
            .HasPrincipalKey(p => new { p.TenantId, p.ProductId })
            .HasConstraintName("FK_StockBalances_Product")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);

        builder.HasIndex(e => new { e.TenantId, e.WarehouseId, e.ProductId })
            .IsUnique()
            .HasDatabaseName("UQ_StockBalances");
    }
}
