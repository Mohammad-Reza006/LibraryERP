using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LibraryERP.Domain.Entities.Shop;

namespace LibraryERP.Infrastructure.Persistence.Configurations.Shop;

public sealed class CartConfiguration : IEntityTypeConfiguration<Cart>
{
    public void Configure(EntityTypeBuilder<Cart> builder)
    {
        builder.ToTable("Carts", "shop", table =>
        {
            table.HasCheckConstraint("CK_Carts_ExpiryAfterCreation", "ExpiresAtUtc IS NULL OR ExpiresAtUtc > CreatedAtUtc");
            table.HasCheckConstraint("CK_Code_Carts_Status", "Status IN (1, 2, 3, 4)");
        });

        builder.HasKey(e => e.CartId)
            .HasName("PK_Carts");

        builder.HasAlternateKey(e => new { e.TenantId, e.StorefrontId, e.CartId, e.CurrencyCode })
            .HasName("UQ_Carts_Tenant_Storefront_Currency");

        builder.Property(e => e.CartId)
            .HasColumnName("CartId")
            .HasColumnType("bigint")
            .IsRequired()
            .UseIdentityColumn(1, 1);

        builder.Property(e => e.TenantId)
            .HasColumnName("TenantId")
            .HasColumnType("uniqueidentifier")
            .IsRequired();

        builder.Property(e => e.CustomerProfileId)
            .HasColumnName("CustomerProfileId")
            .HasColumnType("bigint")
            .IsRequired();

        builder.Property(e => e.Status)
            .HasColumnName("Status")
            .HasColumnType("tinyint")
            .IsRequired()
            .HasConversion<byte>();

        builder.Property(e => e.CreatedAtUtc)
            .HasColumnName("CreatedAtUtc")
            .HasColumnType("datetime2(3)")
            .IsRequired()
            .HasPrecision(3)
            .HasDefaultValueSql("SYSUTCDATETIME()");

        builder.Property(e => e.ExpiresAtUtc)
            .HasColumnName("ExpiresAtUtc")
            .HasColumnType("datetime2(3)")
            .IsRequired(false)
            .HasPrecision(3);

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


        builder.HasOne(e => e.CustomerProfile)
            .WithMany(p => p.Carts)
            .HasForeignKey(e => new { e.TenantId, e.CustomerProfileId })
            .HasPrincipalKey(p => new { p.TenantId, p.CustomerProfileId })
            .HasConstraintName("FK_Carts_Customer")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);

        builder.HasOne(e => e.Storefront)
            .WithMany(p => p.Carts)
            .HasForeignKey(e => new { e.TenantId, e.StorefrontId })
            .HasPrincipalKey(p => new { p.TenantId, p.StorefrontId })
            .HasConstraintName("FK_Carts_StorefrontTenant")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);

        builder.HasIndex(e => new { e.TenantId, e.CartId })
            .IsUnique()
            .HasDatabaseName("UQ_Carts_Tenant_Id");
    }
}
