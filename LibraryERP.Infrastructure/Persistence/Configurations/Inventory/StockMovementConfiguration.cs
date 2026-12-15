using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LibraryERP.Domain.Entities.Inventory;

namespace LibraryERP.Infrastructure.Persistence.Configurations.Inventory;

public sealed class StockMovementConfiguration : IEntityTypeConfiguration<StockMovement>
{
    public void Configure(EntityTypeBuilder<StockMovement> builder)
    {
        builder.ToTable("StockMovements", "inventory", table =>
        {
            table.HasCheckConstraint("CK_StockMovements_Qty", "Quantity > 0");
            table.HasCheckConstraint("CK_StockMovements_ReferencePair", "(ReferenceType IS NULL AND ReferenceId IS NULL) OR (ReferenceType IS NOT NULL AND LEN(LTRIM(RTRIM(ReferenceType))) > 0 AND ReferenceId IS NOT NULL AND LEN(LTRIM(RTRIM(ReferenceId))) > 0)");
            table.HasCheckConstraint("CK_Code_StockMovements_MovementType", "MovementType IN (1, 2, 3, 4, 5, 6, 7, 8, 9, 10)");
        });

        builder.HasKey(e => e.StockMovementId)
            .HasName("PK_StockMovements");

        builder.Property(e => e.StockMovementId)
            .HasColumnName("StockMovementId")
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

        builder.Property(e => e.MovementType)
            .HasColumnName("MovementType")
            .HasColumnType("tinyint")
            .IsRequired()
            .HasConversion<byte>();

        builder.Property(e => e.Quantity)
            .HasColumnName("Quantity")
            .HasColumnType("decimal(19,4)")
            .IsRequired()
            .HasPrecision(19, 4);

        builder.Property(e => e.ReferenceType)
            .HasColumnName("ReferenceType")
            .HasColumnType("nvarchar(50)")
            .IsRequired(false)
            .HasMaxLength(50)
            .IsUnicode(true);

        builder.Property(e => e.ReferenceId)
            .HasColumnName("ReferenceId")
            .HasColumnType("nvarchar(100)")
            .IsRequired(false)
            .HasMaxLength(100)
            .IsUnicode(true);

        builder.Property(e => e.OccurredAtUtc)
            .HasColumnName("OccurredAtUtc")
            .HasColumnType("datetime2(3)")
            .IsRequired()
            .HasPrecision(3)
            .HasDefaultValueSql("SYSUTCDATETIME()");

        builder.Property(e => e.CreatedByUserId)
            .HasColumnName("CreatedByUserId")
            .HasColumnType("uniqueidentifier")
            .IsRequired(false);

        builder.Property(e => e.Notes)
            .HasColumnName("Notes")
            .HasColumnType("nvarchar(500)")
            .IsRequired(false)
            .HasMaxLength(500)
            .IsUnicode(true);


        builder.HasOne(e => e.Warehouse)
            .WithMany(p => p.StockMovements)
            .HasForeignKey(e => new { e.TenantId, e.WarehouseId })
            .HasPrincipalKey(p => new { p.TenantId, p.WarehouseId })
            .HasConstraintName("FK_StockMovements_Warehouse")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);

        builder.HasOne(e => e.Product)
            .WithMany(p => p.StockMovements)
            .HasForeignKey(e => new { e.TenantId, e.ProductId })
            .HasPrincipalKey(p => new { p.TenantId, p.ProductId })
            .HasConstraintName("FK_StockMovements_Product")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);

        builder.HasOne(e => e.CreatorTenantAccess)
            .WithMany(p => p.StockMovements)
            .HasForeignKey(e => new { e.CreatedByUserId, e.TenantId })
            .HasPrincipalKey(p => new { p.UserId, p.TenantId })
            .HasConstraintName("FK_StockMovements_TenantAccess")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(false);
    }
}
