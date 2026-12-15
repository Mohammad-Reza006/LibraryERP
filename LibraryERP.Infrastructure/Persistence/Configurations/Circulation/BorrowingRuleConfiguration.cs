using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LibraryERP.Domain.Entities.Circulation;

namespace LibraryERP.Infrastructure.Persistence.Configurations.Circulation;

public sealed class BorrowingRuleConfiguration : IEntityTypeConfiguration<BorrowingRule>
{
    public void Configure(EntityTypeBuilder<BorrowingRule> builder)
    {
        builder.ToTable("BorrowingRules", "circulation", table =>
        {
            table.HasCheckConstraint("CK_BorrowingRules_Values", "MaxActiveLoans >= 0 AND LoanDurationDays > 0 AND MaxRenewals >= 0 AND FinePerDay >= 0");
        });

        builder.HasKey(e => e.BorrowingRuleId)
            .HasName("PK_BorrowingRules");

        builder.Property(e => e.BorrowingRuleId)
            .HasColumnName("BorrowingRuleId")
            .HasColumnType("bigint")
            .IsRequired()
            .UseIdentityColumn(1, 1);

        builder.Property(e => e.TenantId)
            .HasColumnName("TenantId")
            .HasColumnType("uniqueidentifier")
            .IsRequired();

        builder.Property(e => e.MembershipPlanId)
            .HasColumnName("MembershipPlanId")
            .HasColumnType("bigint")
            .IsRequired(false);

        builder.Property(e => e.MaxActiveLoans)
            .HasColumnName("MaxActiveLoans")
            .HasColumnType("int")
            .IsRequired();

        builder.Property(e => e.LoanDurationDays)
            .HasColumnName("LoanDurationDays")
            .HasColumnType("int")
            .IsRequired();

        builder.Property(e => e.MaxRenewals)
            .HasColumnName("MaxRenewals")
            .HasColumnType("int")
            .IsRequired()
            .HasDefaultValueSql("0");

        builder.Property(e => e.FinePerDay)
            .HasColumnName("FinePerDay")
            .HasColumnType("decimal(19,4)")
            .IsRequired()
            .HasPrecision(19, 4)
            .HasDefaultValueSql("0");

        builder.Property(e => e.CurrencyCode)
            .HasColumnName("CurrencyCode")
            .HasColumnType("char(3)")
            .IsRequired()
            .HasMaxLength(3)
            .IsUnicode(false)
            .IsFixedLength();

        builder.Property(e => e.IsActive)
            .HasColumnName("IsActive")
            .HasColumnType("bit")
            .IsRequired()
            .HasDefaultValueSql("1");


        builder.HasOne(e => e.Tenant)
            .WithMany(p => p.BorrowingRules)
            .HasForeignKey(e => e.TenantId)
            .HasPrincipalKey(p => p.TenantId)
            .HasConstraintName("FK_BorrowingRules_Tenant")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);

        builder.HasOne(e => e.MembershipPlan)
            .WithMany(p => p.BorrowingRules)
            .HasForeignKey(e => new { e.TenantId, e.MembershipPlanId })
            .HasPrincipalKey(p => new { p.TenantId, p.MembershipPlanId })
            .HasConstraintName("FK_BorrowingRules_Plan")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(false);

        builder.HasIndex(e => new { e.TenantId, e.MembershipPlanId })
            .IsUnique()
            .HasFilter("IsActive = 1 AND MembershipPlanId IS NOT NULL")
            .HasDatabaseName("UX_BorrowingRules_OneActiveRulePerPlan");

        builder.HasIndex(e => e.TenantId)
            .IsUnique()
            .HasFilter("IsActive = 1 AND MembershipPlanId IS NULL")
            .HasDatabaseName("UX_BorrowingRules_OneActiveDefaultRulePerTenant");
    }
}
