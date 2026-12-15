using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LibraryERP.Domain.Entities.Platform;

namespace LibraryERP.Infrastructure.Persistence.Configurations.Platform;

public sealed class TenantSubscriptionConfiguration : IEntityTypeConfiguration<TenantSubscription>
{
    public void Configure(EntityTypeBuilder<TenantSubscription> builder)
    {
        builder.ToTable("TenantSubscriptions", "platform", table =>
        {
            table.HasCheckConstraint("CK_TenantSubs_Dates", "EndsAtUtc IS NULL OR EndsAtUtc > StartsAtUtc");
            table.HasCheckConstraint("CK_Code_TenantSubscriptions_Status", "Status IN (1, 2, 3, 4, 5, 6, 7)");
        });

        builder.HasKey(e => e.TenantSubscriptionId)
            .HasName("PK_TenantSubscriptions");

        builder.Property(e => e.TenantSubscriptionId)
            .HasColumnName("TenantSubscriptionId")
            .HasColumnType("bigint")
            .IsRequired()
            .UseIdentityColumn(1, 1);

        builder.Property(e => e.TenantId)
            .HasColumnName("TenantId")
            .HasColumnType("uniqueidentifier")
            .IsRequired();

        builder.Property(e => e.PlatformPlanId)
            .HasColumnName("PlatformPlanId")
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
            .IsRequired(false)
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


        builder.HasOne(e => e.Tenant)
            .WithMany(p => p.TenantSubscriptions)
            .HasForeignKey(e => e.TenantId)
            .HasPrincipalKey(p => p.TenantId)
            .HasConstraintName("FK_TenantSubs_Tenant")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);

        builder.HasOne(e => e.PlatformPlan)
            .WithMany(p => p.TenantSubscriptions)
            .HasForeignKey(e => e.PlatformPlanId)
            .HasPrincipalKey(p => p.PlatformPlanId)
            .HasConstraintName("FK_TenantSubs_Plan")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);

        builder.HasIndex(e => new { e.TenantId, e.TenantSubscriptionId })
            .IsUnique()
            .HasDatabaseName("UQ_TenantSubs_TenantId");
    }
}
