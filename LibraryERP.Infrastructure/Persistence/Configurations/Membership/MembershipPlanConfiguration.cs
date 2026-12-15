using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LibraryERP.Domain.Entities.Membership;

namespace LibraryERP.Infrastructure.Persistence.Configurations.Membership;

public sealed class MembershipPlanConfiguration : IEntityTypeConfiguration<MembershipPlan>
{
    public void Configure(EntityTypeBuilder<MembershipPlan> builder)
    {
        builder.ToTable("MembershipPlans", "membership", table =>
        {
            table.HasCheckConstraint("CK_MembershipPlans_Duration", "DurationDays > 0");
            table.HasCheckConstraint("CK_MembershipPlans_Price", "Price >= 0");
        });

        builder.HasKey(e => e.MembershipPlanId)
            .HasName("PK_MembershipPlans");

        builder.HasAlternateKey(e => new { e.TenantId, e.MembershipPlanId })
            .HasName("UQ_MembershipPlans_Tenant_Id");

        builder.Property(e => e.MembershipPlanId)
            .HasColumnName("MembershipPlanId")
            .HasColumnType("bigint")
            .IsRequired()
            .UseIdentityColumn(1, 1);

        builder.Property(e => e.TenantId)
            .HasColumnName("TenantId")
            .HasColumnType("uniqueidentifier")
            .IsRequired();

        builder.Property(e => e.Name)
            .HasColumnName("Name")
            .HasColumnType("nvarchar(150)")
            .IsRequired()
            .HasMaxLength(150)
            .IsUnicode(true);

        builder.Property(e => e.Description)
            .HasColumnName("Description")
            .HasColumnType("nvarchar(1000)")
            .IsRequired(false)
            .HasMaxLength(1000)
            .IsUnicode(true);

        builder.Property(e => e.DurationDays)
            .HasColumnName("DurationDays")
            .HasColumnType("int")
            .IsRequired();

        builder.Property(e => e.Price)
            .HasColumnName("Price")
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

        builder.Property(e => e.IsActive)
            .HasColumnName("IsActive")
            .HasColumnType("bit")
            .IsRequired()
            .HasDefaultValueSql("1");


        builder.HasOne(e => e.Tenant)
            .WithMany(p => p.MembershipPlans)
            .HasForeignKey(e => e.TenantId)
            .HasPrincipalKey(p => p.TenantId)
            .HasConstraintName("FK_MembershipPlans_Tenant")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);
    }
}
