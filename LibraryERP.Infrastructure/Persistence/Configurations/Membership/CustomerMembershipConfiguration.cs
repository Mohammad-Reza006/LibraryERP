using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LibraryERP.Domain.Entities.Membership;

namespace LibraryERP.Infrastructure.Persistence.Configurations.Membership;

public sealed class CustomerMembershipConfiguration : IEntityTypeConfiguration<CustomerMembership>
{
    public void Configure(EntityTypeBuilder<CustomerMembership> builder)
    {
        builder.ToTable("CustomerMemberships", "membership", table =>
        {
            table.HasCheckConstraint("CK_CustomerMemberships_Dates", "EndsAtUtc > StartsAtUtc");
            table.HasCheckConstraint("CK_Code_CustomerMemberships_Status", "Status IN (1, 2, 4, 5)");
        });

        builder.HasKey(e => e.CustomerMembershipId)
            .HasName("PK_CustomerMemberships");

        builder.Property(e => e.CustomerMembershipId)
            .HasColumnName("CustomerMembershipId")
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

        builder.Property(e => e.MembershipPlanId)
            .HasColumnName("MembershipPlanId")
            .HasColumnType("bigint")
            .IsRequired();

        builder.Property(e => e.StartsAtUtc)
            .HasColumnName("StartsAtUtc")
            .HasColumnType("datetime2(3)")
            .IsRequired()
            .HasPrecision(3);

        builder.Property(e => e.EndsAtUtc)
            .HasColumnName("EndsAtUtc")
            .HasColumnType("datetime2(3)")
            .IsRequired()
            .HasPrecision(3);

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


        builder.HasOne(e => e.CustomerProfile)
            .WithMany(p => p.CustomerMemberships)
            .HasForeignKey(e => new { e.TenantId, e.CustomerProfileId })
            .HasPrincipalKey(p => new { p.TenantId, p.CustomerProfileId })
            .HasConstraintName("FK_CustomerMemberships_Customer")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);

        builder.HasOne(e => e.MembershipPlan)
            .WithMany(p => p.CustomerMemberships)
            .HasForeignKey(e => new { e.TenantId, e.MembershipPlanId })
            .HasPrincipalKey(p => new { p.TenantId, p.MembershipPlanId })
            .HasConstraintName("FK_CustomerMemberships_Plan")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);
    }
}
