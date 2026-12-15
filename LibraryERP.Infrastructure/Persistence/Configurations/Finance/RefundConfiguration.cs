using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LibraryERP.Domain.Entities.Finance;

namespace LibraryERP.Infrastructure.Persistence.Configurations.Finance;

public sealed class RefundConfiguration : IEntityTypeConfiguration<Refund>
{
    public void Configure(EntityTypeBuilder<Refund> builder)
    {
        builder.ToTable("Refunds", "finance", table =>
        {
            table.HasCheckConstraint("CK_Refunds_Amount", "Amount > 0");
            table.HasCheckConstraint("CK_Refunds_ProcessedAfterRequest", "ProcessedAtUtc IS NULL OR ProcessedAtUtc >= RequestedAtUtc");
            table.HasCheckConstraint("CK_Code_Refunds_Status", "Status IN (1, 2, 3, 4, 5)");
        });

        builder.HasKey(e => e.RefundId)
            .HasName("PK_Refunds");

        builder.Property(e => e.RefundId)
            .HasColumnName("RefundId")
            .HasColumnType("bigint")
            .IsRequired()
            .UseIdentityColumn(1, 1);

        builder.Property(e => e.TenantId)
            .HasColumnName("TenantId")
            .HasColumnType("uniqueidentifier")
            .IsRequired();

        builder.Property(e => e.PaymentId)
            .HasColumnName("PaymentId")
            .HasColumnType("bigint")
            .IsRequired();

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

        builder.Property(e => e.Reason)
            .HasColumnName("Reason")
            .HasColumnType("nvarchar(500)")
            .IsRequired(false)
            .HasMaxLength(500)
            .IsUnicode(true);

        builder.Property(e => e.Status)
            .HasColumnName("Status")
            .HasColumnType("tinyint")
            .IsRequired()
            .HasConversion<byte>();

        builder.Property(e => e.RequestedAtUtc)
            .HasColumnName("RequestedAtUtc")
            .HasColumnType("datetime2(3)")
            .IsRequired()
            .HasPrecision(3)
            .HasDefaultValueSql("SYSUTCDATETIME()");

        builder.Property(e => e.ProcessedAtUtc)
            .HasColumnName("ProcessedAtUtc")
            .HasColumnType("datetime2(3)")
            .IsRequired(false)
            .HasPrecision(3);


        builder.HasOne(e => e.Tenant)
            .WithMany(p => p.Refunds)
            .HasForeignKey(e => e.TenantId)
            .HasPrincipalKey(p => p.TenantId)
            .HasConstraintName("FK_Refunds_Tenant")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);

        builder.HasOne(e => e.Payment)
            .WithMany(p => p.Refunds)
            .HasForeignKey(e => new { e.TenantId, e.PaymentId, e.CurrencyCode })
            .HasPrincipalKey(p => new { p.TenantId, p.PaymentId, p.CurrencyCode })
            .HasConstraintName("FK_Refunds_PaymentCurrency")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);
    }
}
