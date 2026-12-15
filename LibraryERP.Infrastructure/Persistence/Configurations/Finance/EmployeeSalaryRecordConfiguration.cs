using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LibraryERP.Domain.Entities.Finance;

namespace LibraryERP.Infrastructure.Persistence.Configurations.Finance;

public sealed class EmployeeSalaryRecordConfiguration : IEntityTypeConfiguration<EmployeeSalaryRecord>
{
    public void Configure(EntityTypeBuilder<EmployeeSalaryRecord> builder)
    {
        builder.ToTable("EmployeeSalaryRecords", "finance", table =>
        {
            table.HasCheckConstraint("CK_EmployeeSalary_Values", "BaseSalary >= 0 AND (EffectiveTo IS NULL OR EffectiveTo >= EffectiveFrom)");
        });

        builder.HasKey(e => e.EmployeeSalaryRecordId)
            .HasName("PK_EmployeeSalaryRecords");

        builder.Property(e => e.EmployeeSalaryRecordId)
            .HasColumnName("EmployeeSalaryRecordId")
            .HasColumnType("bigint")
            .IsRequired()
            .UseIdentityColumn(1, 1);

        builder.Property(e => e.TenantId)
            .HasColumnName("TenantId")
            .HasColumnType("uniqueidentifier")
            .IsRequired();

        builder.Property(e => e.EmployeeProfileId)
            .HasColumnName("EmployeeProfileId")
            .HasColumnType("bigint")
            .IsRequired();

        builder.Property(e => e.EffectiveFrom)
            .HasColumnName("EffectiveFrom")
            .HasColumnType("date")
            .IsRequired();

        builder.Property(e => e.EffectiveTo)
            .HasColumnName("EffectiveTo")
            .HasColumnType("date")
            .IsRequired(false);

        builder.Property(e => e.BaseSalary)
            .HasColumnName("BaseSalary")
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

        builder.Property(e => e.CreatedAtUtc)
            .HasColumnName("CreatedAtUtc")
            .HasColumnType("datetime2(3)")
            .IsRequired()
            .HasPrecision(3)
            .HasDefaultValueSql("SYSUTCDATETIME()");


        builder.HasOne(e => e.EmployeeProfile)
            .WithMany(p => p.EmployeeSalaryRecords)
            .HasForeignKey(e => new { e.TenantId, e.EmployeeProfileId })
            .HasPrincipalKey(p => new { p.TenantId, p.EmployeeProfileId })
            .HasConstraintName("FK_EmployeeSalary_Employee")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);
    }
}
