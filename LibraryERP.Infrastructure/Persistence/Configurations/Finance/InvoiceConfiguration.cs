using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LibraryERP.Domain.Entities.Finance;

namespace LibraryERP.Infrastructure.Persistence.Configurations.Finance;

public sealed class InvoiceConfiguration : IEntityTypeConfiguration<Invoice>
{
    public void Configure(EntityTypeBuilder<Invoice> builder)
    {
        builder.ToTable("Invoices", "finance", table =>
        {
            table.HasCheckConstraint("CK_Invoices_Amounts", "Subtotal >= 0 AND TaxTotal >= 0 AND TotalAmount >= 0");
            table.HasCheckConstraint("CK_Invoices_DueAfterIssue", "DueAtUtc IS NULL OR DueAtUtc >= IssuedAtUtc");
            table.HasCheckConstraint("CK_Invoices_SourcePair", "(SourceModule IS NULL AND SourceReference IS NULL)\n            OR (SourceModule IS NOT NULL AND SourceReference IS NOT NULL)");
            table.HasCheckConstraint("CK_Invoices_Total_Reconciles", "TotalAmount = Subtotal + TaxTotal");
            table.HasCheckConstraint("CK_Code_Invoices_InvoiceType", "InvoiceType IN (1, 2, 3, 4)");
            table.HasCheckConstraint("CK_Code_Invoices_Status", "Status IN (1, 2, 3, 4, 6)");
        });

        builder.HasKey(e => e.InvoiceId)
            .HasName("PK_Invoices");

        builder.HasAlternateKey(e => new { e.TenantId, e.InvoiceId, e.CurrencyCode })
            .HasName("UQ_Invoices_Tenant_Id_Currency");

        builder.Property(e => e.InvoiceId)
            .HasColumnName("InvoiceId")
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
            .IsRequired(false);

        builder.Property(e => e.InvoiceNumber)
            .HasColumnName("InvoiceNumber")
            .HasColumnType("nvarchar(60)")
            .IsRequired()
            .HasMaxLength(60)
            .IsUnicode(true);

        builder.Property(e => e.InvoiceType)
            .HasColumnName("InvoiceType")
            .HasColumnType("tinyint")
            .IsRequired()
            .HasConversion<byte>();

        builder.Property(e => e.Status)
            .HasColumnName("Status")
            .HasColumnType("tinyint")
            .IsRequired()
            .HasConversion<byte>();

        builder.Property(e => e.IssuedAtUtc)
            .HasColumnName("IssuedAtUtc")
            .HasColumnType("datetime2(3)")
            .IsRequired()
            .HasPrecision(3);

        builder.Property(e => e.DueAtUtc)
            .HasColumnName("DueAtUtc")
            .HasColumnType("datetime2(3)")
            .IsRequired(false)
            .HasPrecision(3);

        builder.Property(e => e.Subtotal)
            .HasColumnName("Subtotal")
            .HasColumnType("decimal(19,4)")
            .IsRequired()
            .HasPrecision(19, 4);

        builder.Property(e => e.TaxTotal)
            .HasColumnName("TaxTotal")
            .HasColumnType("decimal(19,4)")
            .IsRequired()
            .HasPrecision(19, 4)
            .HasDefaultValueSql("0");

        builder.Property(e => e.TotalAmount)
            .HasColumnName("TotalAmount")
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

        builder.Property(e => e.SourceModule)
            .HasColumnName("SourceModule")
            .HasColumnType("nvarchar(50)")
            .IsRequired(false)
            .HasMaxLength(50)
            .IsUnicode(true);

        builder.Property(e => e.SourceReference)
            .HasColumnName("SourceReference")
            .HasColumnType("nvarchar(100)")
            .IsRequired(false)
            .HasMaxLength(100)
            .IsUnicode(true);


        builder.HasOne(e => e.Tenant)
            .WithMany(p => p.Invoices)
            .HasForeignKey(e => e.TenantId)
            .HasPrincipalKey(p => p.TenantId)
            .HasConstraintName("FK_Invoices_Tenant")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);

        builder.HasOne(e => e.CustomerProfile)
            .WithMany(p => p.Invoices)
            .HasForeignKey(e => new { e.TenantId, e.CustomerProfileId })
            .HasPrincipalKey(p => new { p.TenantId, p.CustomerProfileId })
            .HasConstraintName("FK_Invoices_Customer")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(false);

        builder.HasIndex(e => new { e.TenantId, e.InvoiceId })
            .IsUnique()
            .HasDatabaseName("UQ_Invoices_Tenant_Id");

        builder.HasIndex(e => new { e.TenantId, e.InvoiceNumber })
            .IsUnique()
            .HasDatabaseName("UQ_Invoices_Number");
    }
}
