using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LibraryERP.Domain.Entities.Platform;

namespace LibraryERP.Infrastructure.Persistence.Configurations.Platform;

public sealed class PlatformPlanConfiguration : IEntityTypeConfiguration<PlatformPlan>
{
    public void Configure(EntityTypeBuilder<PlatformPlan> builder)
    {
        builder.ToTable("PlatformPlans", "platform");

        builder.HasKey(e => e.PlatformPlanId)
            .HasName("PK_PlatformPlans");

        builder.Property(e => e.PlatformPlanId)
            .HasColumnName("PlatformPlanId")
            .HasColumnType("bigint")
            .IsRequired()
            .UseIdentityColumn(1, 1);

        builder.Property(e => e.Code)
            .HasColumnName("Code")
            .HasColumnType("nvarchar(50)")
            .IsRequired()
            .HasMaxLength(50)
            .IsUnicode(true);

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

        builder.Property(e => e.IsActive)
            .HasColumnName("IsActive")
            .HasColumnType("bit")
            .IsRequired()
            .HasDefaultValueSql("1");


        builder.HasIndex(e => e.Code)
            .IsUnique()
            .HasDatabaseName("UQ_PlatformPlans_Code");
    }
}
