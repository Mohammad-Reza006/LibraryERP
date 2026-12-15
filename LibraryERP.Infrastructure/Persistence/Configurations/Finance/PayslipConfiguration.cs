using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LibraryERP.Domain.Entities.Finance;

namespace LibraryERP.Infrastructure.Persistence.Configurations.Finance;

public sealed class PayslipConfiguration : IEntityTypeConfiguration<Payslip>
{
    public void Configure(EntityTypeBuilder<Payslip> builder)
    {
        builder.ToTable("Payslips", "finance", table =>
        {
            table.HasCheckConstraint("CK_Payslips_Amounts", "GrossPay >= 0 AND Deductions >= 0 AND NetPay >= 0");
            table.HasCheckConstraint("CK_Payslips_NetPay_Reconciles", "Deductions <= GrossPay AND NetPay = GrossPay - Deductions");
            table.HasCheckConstraint("CK_Code_Payslips_Status", "Status IN (1, 2, 3, 4)");
            table.HasCheckConstraint("CK_Payslips_PaidAt_RequiredForPaid", "Status <> 3 OR PaidAtUtc IS NOT NULL");
        });

        builder.HasKey(e => e.PayslipId)
            .HasName("PK_Payslips");

        builder.Property(e => e.PayslipId)
            .HasColumnName("PayslipId")
            .HasColumnType("bigint")
            .IsRequired()
            .UseIdentityColumn(1, 1);

        builder.Property(e => e.TenantId)
            .HasColumnName("TenantId")
            .HasColumnType("uniqueidentifier")
            .IsRequired();

        builder.Property(e => e.PayrollPeriodId)
            .HasColumnName("PayrollPeriodId")
            .HasColumnType("bigint")
            .IsRequired();

        builder.Property(e => e.EmployeeProfileId)
            .HasColumnName("EmployeeProfileId")
            .HasColumnType("bigint")
            .IsRequired();

        builder.Property(e => e.GrossPay)
            .HasColumnName("GrossPay")
            .HasColumnType("decimal(19,4)")
            .IsRequired()
            .HasPrecision(19, 4);

        builder.Property(e => e.Deductions)
            .HasColumnName("Deductions")
            .HasColumnType("decimal(19,4)")
            .IsRequired()
            .HasPrecision(19, 4);

        builder.Property(e => e.NetPay)
            .HasColumnName("NetPay")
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

        builder.Property(e => e.Status)
            .HasColumnName("Status")
            .HasColumnType("tinyint")
            .IsRequired()
            .HasConversion<byte>();

        builder.Property(e => e.PaidAtUtc)
            .HasColumnName("PaidAtUtc")
            .HasColumnType("datetime2(3)")
            .IsRequired(false)
            .HasPrecision(3);


        builder.HasOne(e => e.EmployeeProfile)
            .WithMany(p => p.Payslips)
            .HasForeignKey(e => new { e.TenantId, e.EmployeeProfileId })
            .HasPrincipalKey(p => new { p.TenantId, p.EmployeeProfileId })
            .HasConstraintName("FK_Payslips_Employee")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);

        builder.HasOne(e => e.PayrollPeriod)
            .WithMany(p => p.Payslips)
            .HasForeignKey(e => new { e.TenantId, e.PayrollPeriodId })
            .HasPrincipalKey(p => new { p.TenantId, p.PayrollPeriodId })
            .HasConstraintName("FK_Payslips_PeriodTenant")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);

        builder.HasIndex(e => new { e.PayrollPeriodId, e.EmployeeProfileId })
            .IsUnique()
            .HasDatabaseName("UQ_Payslips");
    }
}
