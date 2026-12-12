using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LibraryERP.Domain.Entities.Finance;

namespace LibraryERP.Infrastructure.Persistence.Configurations.Finance;

public sealed class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.ToTable("Payments", "finance", table =>
        {
            table.HasCheckConstraint("CK_Payments_Amount", "Amount > 0");
            table.HasCheckConstraint("CK_Code_Payments_PaymentMethod", "PaymentMethod IN (1, 2, 3, 4, 5)");
            table.HasCheckConstraint("CK_Code_Payments_PaymentStatus", "PaymentStatus IN (1, 2, 3, 4, 5)");
        });

        builder.HasKey(e => e.PaymentId)
            .HasName("PK_Payments");

        builder.HasAlternateKey(e => new { e.TenantId, e.PaymentId, e.CurrencyCode })
            .HasName("UQ_Payments_Tenant_Id_Currency");

        builder.Property(e => e.PaymentId)
            .HasColumnName("PaymentId")
            .HasColumnType("bigint")
            .IsRequired()
            .UseIdentityColumn(1, 1);

        builder.Property(e => e.TenantId)
            .HasColumnName("TenantId")
            .HasColumnType("uniqueidentifier")
            .IsRequired();

        builder.Property(e => e.InvoiceId)
            .HasColumnName("InvoiceId")
            .HasColumnType("bigint")
            .IsRequired(false);

        builder.Property(e => e.PaymentMethod)
            .HasColumnName("PaymentMethod")
            .HasColumnType("tinyint")
            .IsRequired()
            .HasConversion<byte>();

        builder.Property(e => e.PaymentStatus)
            .HasColumnName("PaymentStatus")
            .HasColumnType("tinyint")
            .IsRequired()
            .HasConversion<byte>();

        builder.Property(e => e.Amount)
            .HasColumnName("Amount")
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

        builder.Property(e => e.ProviderCode)
            .HasColumnName("ProviderCode")
            .HasColumnType("nvarchar(80)")
            .IsRequired(false)
            .HasMaxLength(80)
            .IsUnicode(true);

        builder.Property(e => e.ProviderTransactionId)
            .HasColumnName("ProviderTransactionId")
            .HasColumnType("nvarchar(200)")
            .IsRequired(false)
            .HasMaxLength(200)
            .IsUnicode(true);

        builder.Property(e => e.PaidAtUtc)
            .HasColumnName("PaidAtUtc")
            .HasColumnType("datetime2(3)")
            .IsRequired(false)
            .HasPrecision(3);

        builder.Property(e => e.CreatedAtUtc)
            .HasColumnName("CreatedAtUtc")
            .HasColumnType("datetime2(3)")
            .IsRequired()
            .HasPrecision(3)
            .HasDefaultValueSql("SYSUTCDATETIME()");


        builder.HasOne(e => e.Tenant)
            .WithMany(p => p.Payments)
            .HasForeignKey(e => e.TenantId)
            .HasPrincipalKey(p => p.TenantId)
            .HasConstraintName("FK_Payments_Tenant")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);

        builder.HasOne(e => e.Invoice)
            .WithMany(p => p.Payments)
            .HasForeignKey(e => new { e.TenantId, e.InvoiceId, e.CurrencyCode })
            .HasPrincipalKey(p => new { p.TenantId, p.InvoiceId, p.CurrencyCode })
            .HasConstraintName("FK_Payments_InvoiceCurrency")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(false);

        builder.HasIndex(e => new { e.TenantId, e.PaymentId })
            .IsUnique()
            .HasDatabaseName("UQ_Payments_Tenant_Id");

        var index_IX_Payments_Tenant_Created = builder.HasIndex(e => new { e.TenantId, e.CreatedAtUtc })
            .HasDatabaseName("IX_Payments_Tenant_Created");
        index_IX_Payments_Tenant_Created.IsDescending(false, true);

        builder.HasIndex(e => new { e.TenantId, e.ProviderCode, e.ProviderTransactionId })
            .IsUnique()
            .HasFilter("ProviderCode IS NOT NULL AND ProviderTransactionId IS NOT NULL")
            .HasDatabaseName("UX_Payments_ProviderTransaction");
    }
}
