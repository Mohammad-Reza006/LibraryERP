using LibraryERP.Domain.Entities.Inventory;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraryERP.Infrastructure.Persistence.Configurations;

public class InventoryConfigurations : IEntityTypeConfiguration<Supplier>,
    IEntityTypeConfiguration<Product>,
    IEntityTypeConfiguration<Warehouse>,
    IEntityTypeConfiguration<StockBalance>,
    IEntityTypeConfiguration<StockMovement>,
    IEntityTypeConfiguration<PurchaseOrder>,
    IEntityTypeConfiguration<PurchaseOrderLine>,
    IEntityTypeConfiguration<InventoryDocument>,
    IEntityTypeConfiguration<InventoryDocumentLine>
{
    public void Configure(EntityTypeBuilder<Supplier> b)
    {
        b.ToTable("Suppliers", "inventory");
        b.HasKey(x => x.Id);
        b.Property(x => x.Name).IsRequired().HasMaxLength(200);
        b.Property(x => x.ContactName).HasMaxLength(200);
        b.Property(x => x.Email).HasMaxLength(200);
        b.Property(x => x.Phone).HasMaxLength(50);
        b.Property(x => x.CreatedAtUtc).HasDefaultValueSql("SYSUTCDATETIME()");
        b.Property(x => x.RowVersion).IsRowVersion();
    }

    public void Configure(EntityTypeBuilder<Product> b)
    {
        b.ToTable("Products", "inventory");
        b.HasKey(x => x.Id);
        b.Property(x => x.Sku).IsRequired().HasMaxLength(50);
        b.Property(x => x.Name).IsRequired().HasMaxLength(200);
        b.Property(x => x.Description).HasMaxLength(1000);
        b.Property(x => x.UnitPrice).HasPrecision(18, 2);
        b.HasIndex(x => x.Sku).IsUnique();
        b.Property(x => x.CreatedAtUtc).HasDefaultValueSql("SYSUTCDATETIME()");
        b.Property(x => x.RowVersion).IsRowVersion();
    }

    public void Configure(EntityTypeBuilder<Warehouse> b)
    {
        b.ToTable("Warehouses", "inventory");
        b.HasKey(x => x.Id);
        b.Property(x => x.Name).IsRequired().HasMaxLength(200);
        b.Property(x => x.Location).HasMaxLength(200);
        b.Property(x => x.CreatedAtUtc).HasDefaultValueSql("SYSUTCDATETIME()");
        b.Property(x => x.RowVersion).IsRowVersion();
    }

    public void Configure(EntityTypeBuilder<StockBalance> b)
    {
        b.ToTable("StockBalances", "inventory");
        b.HasKey(x => x.Id);
        b.Property(x => x.UpdatedAtUtc).HasDefaultValueSql("SYSUTCDATETIME()");
        b.Property(x => x.RowVersion).IsRowVersion();
        b.HasOne(x => x.Product).WithMany(x => x.Balances).HasForeignKey(x => x.ProductId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Warehouse).WithMany(x => x.Balances).HasForeignKey(x => x.WarehouseId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => new { x.ProductId, x.WarehouseId }).IsUnique();
    }

    public void Configure(EntityTypeBuilder<StockMovement> b)
    {
        b.ToTable("StockMovements", "inventory");
        b.HasKey(x => x.Id);
        b.Property(x => x.UnitCost).HasPrecision(18, 2);
        b.Property(x => x.Reference).HasMaxLength(100);
        b.Property(x => x.OccurredAtUtc).HasDefaultValueSql("SYSUTCDATETIME()");
        b.HasOne(x => x.Product).WithMany(x => x.Movements).HasForeignKey(x => x.ProductId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Warehouse).WithMany(x => x.Movements).HasForeignKey(x => x.WarehouseId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => new { x.ProductId, x.WarehouseId, x.OccurredAtUtc });
    }

    public void Configure(EntityTypeBuilder<PurchaseOrder> b)
    {
        b.ToTable("PurchaseOrders", "inventory");
        b.HasKey(x => x.Id);
        b.Property(x => x.Status).HasMaxLength(50);
        b.Property(x => x.TotalAmount).HasPrecision(18, 2);
        b.Property(x => x.OrderedAtUtc).HasDefaultValueSql("SYSUTCDATETIME()");
        b.Property(x => x.RowVersion).IsRowVersion();
        b.HasOne(x => x.Supplier).WithMany(x => x.PurchaseOrders).HasForeignKey(x => x.SupplierId).OnDelete(DeleteBehavior.Restrict);
    }

    public void Configure(EntityTypeBuilder<PurchaseOrderLine> b)
    {
        b.ToTable("PurchaseOrderLines", "inventory");
        b.HasKey(x => x.Id);
        b.Property(x => x.UnitCost).HasPrecision(18, 2);
        b.HasOne(x => x.PurchaseOrder).WithMany(x => x.Lines).HasForeignKey(x => x.PurchaseOrderId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.Product).WithMany().HasForeignKey(x => x.ProductId).OnDelete(DeleteBehavior.Restrict);
    }

    public void Configure(EntityTypeBuilder<InventoryDocument> b)
    {
        b.ToTable("InventoryDocuments", "inventory");
        b.HasKey(x => x.Id);
        b.Property(x => x.Reference).HasMaxLength(100);
        b.Property(x => x.Notes).HasMaxLength(1000);
        b.Property(x => x.OccurredAtUtc).HasDefaultValueSql("SYSUTCDATETIME()");
        b.Property(x => x.RowVersion).IsRowVersion();
        b.HasOne(x => x.Warehouse).WithMany().HasForeignKey(x => x.WarehouseId).OnDelete(DeleteBehavior.Restrict);
    }

    public void Configure(EntityTypeBuilder<InventoryDocumentLine> b)
    {
        b.ToTable("InventoryDocumentLines", "inventory");
        b.HasKey(x => x.Id);
        b.Property(x => x.UnitCost).HasPrecision(18, 2);
        b.HasOne(x => x.InventoryDocument).WithMany(x => x.Lines).HasForeignKey(x => x.InventoryDocumentId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.Product).WithMany().HasForeignKey(x => x.ProductId).OnDelete(DeleteBehavior.Restrict);
    }
}