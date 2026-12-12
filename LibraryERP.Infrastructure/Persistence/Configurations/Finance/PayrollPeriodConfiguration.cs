using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LibraryERP.Domain.Entities.Finance;

namespace LibraryERP.Infrastructure.Persistence.Configurations.Finance;

public sealed class PayrollPeriodConfiguration : IEntityTypeConfiguration<PayrollPeriod>
{
    public void Configure(EntityTypeBuilder<PayrollPeriod> builder)
    {
        builder.ToTable("PayrollPeriods", "finance", table =>
        {
            table.HasCheckConstraint("CK_PayrollPeriods_Dates", "PeriodEnd >= PeriodStart");
            table.HasCheckConstraint("CK_Code_PayrollPeriods_Status", "Status IN (1, 2, 3, 4, 5)");
        });

        builder.HasKey(e => e.PayrollPeriodId)
            .HasName("PK_PayrollPeriods");

        builder.HasAlternateKey(e => new { e.TenantId, e.PayrollPeriodId })
            .HasName("UQ_PayrollPeriods_Tenant_Id");

        builder.Property(e => e.PayrollPeriodId)
            .HasColumnName("PayrollPeriodId")
            .HasColumnType("bigint")
            .IsRequired()
            .UseIdentityColumn(1, 1);

        builder.Property(e => e.TenantId)
            .HasColumnName("TenantId")
            .HasColumnType("uniqueidentifier")
            .IsRequired();

        builder.Property(e => e.PeriodStart)
            .HasColumnName("PeriodStart")
            .HasColumnType("date")
            .IsRequired();

        builder.Property(e => e.PeriodEnd)
            .HasColumnName("PeriodEnd")
            .HasColumnType("date")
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


        builder.HasOne(e => e.Tenant)
            .WithMany(p => p.PayrollPeriods)
            .HasForeignKey(e => e.TenantId)
            .HasPrincipalKey(p => p.TenantId)
            .HasConstraintName("FK_PayrollPeriods_Tenant")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);

        builder.HasIndex(e => new { e.TenantId, e.PeriodStart, e.PeriodEnd })
            .IsUnique()
            .HasDatabaseName("UQ_PayrollPeriods");
    }
}
