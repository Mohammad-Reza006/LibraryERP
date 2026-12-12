using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LibraryERP.Domain.Entities.Inventory;

namespace LibraryERP.Infrastructure.Persistence.Configurations.Inventory;

public sealed class WarehouseConfiguration : IEntityTypeConfiguration<Warehouse>
{
    public void Configure(EntityTypeBuilder<Warehouse> builder)
    {
        builder.ToTable("Warehouses", "inventory");

        builder.HasKey(e => e.WarehouseId)
            .HasName("PK_Warehouses");

        builder.HasAlternateKey(e => new { e.TenantId, e.WarehouseId })
            .HasName("UQ_Warehouses_Tenant_Id");

        builder.Property(e => e.WarehouseId)
            .HasColumnName("WarehouseId")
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
            .IsRequired();

        builder.Property(e => e.Code)
            .HasColumnName("Code")
            .HasColumnType("nvarchar(50)")
            .IsRequired()
            .HasMaxLength(50)
            .IsUnicode(true);

        builder.Property(e => e.Name)
            .HasColumnName("Name")
            .HasColumnType("nvarchar(150)")
            .IsRequired()
            .HasMaxLength(150)
            .IsUnicode(true);

        builder.Property(e => e.IsActive)
            .HasColumnName("IsActive")
            .HasColumnType("bit")
            .IsRequired()
            .HasDefaultValueSql("1");


        builder.HasOne(e => e.Branch)
            .WithMany(p => p.Warehouses)
            .HasForeignKey(e => new { e.TenantId, e.BranchId })
            .HasPrincipalKey(p => new { p.TenantId, p.BranchId })
            .HasConstraintName("FK_Warehouses_Branch")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);

        builder.HasIndex(e => new { e.TenantId, e.Code })
            .IsUnique()
            .HasDatabaseName("UQ_Warehouses_Code");
    }
}
