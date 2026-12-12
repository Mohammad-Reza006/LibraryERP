using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LibraryERP.Domain.Entities.Crm;

namespace LibraryERP.Infrastructure.Persistence.Configurations.Crm;

public sealed class CustomerInteractionConfiguration : IEntityTypeConfiguration<CustomerInteraction>
{
    public void Configure(EntityTypeBuilder<CustomerInteraction> builder)
    {
        builder.ToTable("CustomerInteractions", "crm", table =>
        {
            table.HasCheckConstraint("CK_Code_CustomerInteractions_InteractionType", "InteractionType IN (1, 2, 3, 4, 5)");
        });

        builder.HasKey(e => e.CustomerInteractionId)
            .HasName("PK_CustomerInteractions");

        builder.Property(e => e.CustomerInteractionId)
            .HasColumnName("CustomerInteractionId")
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

        builder.Property(e => e.BranchId)
            .HasColumnName("BranchId")
            .HasColumnType("uniqueidentifier")
            .IsRequired(false);

        builder.Property(e => e.EmployeeProfileId)
            .HasColumnName("EmployeeProfileId")
            .HasColumnType("bigint")
            .IsRequired(false);

        builder.Property(e => e.InteractionType)
            .HasColumnName("InteractionType")
            .HasColumnType("tinyint")
            .IsRequired()
            .HasConversion<byte>();

        builder.Property(e => e.Subject)
            .HasColumnName("Subject")
            .HasColumnType("nvarchar(200)")
            .IsRequired(false)
            .HasMaxLength(200)
            .IsUnicode(true);

        builder.Property(e => e.Notes)
            .HasColumnName("Notes")
            .HasColumnType("nvarchar(max)")
            .IsRequired(false)
            .IsUnicode(true);

        builder.Property(e => e.OccurredAtUtc)
            .HasColumnName("OccurredAtUtc")
            .HasColumnType("datetime2(3)")
            .IsRequired()
            .HasPrecision(3)
            .HasDefaultValueSql("SYSUTCDATETIME()");


        builder.HasOne(e => e.CustomerProfile)
            .WithMany(p => p.CustomerInteractions)
            .HasForeignKey(e => new { e.TenantId, e.CustomerProfileId })
            .HasPrincipalKey(p => new { p.TenantId, p.CustomerProfileId })
            .HasConstraintName("FK_CustomerInteractions_Customer")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);

        builder.HasOne(e => e.Branch)
            .WithMany(p => p.CustomerInteractions)
            .HasForeignKey(e => new { e.TenantId, e.BranchId })
            .HasPrincipalKey(p => new { p.TenantId, p.BranchId })
            .HasConstraintName("FK_CustomerInteractions_Branch")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(false);

        builder.HasOne(e => e.EmployeeProfile)
            .WithMany(p => p.CustomerInteractions)
            .HasForeignKey(e => new { e.TenantId, e.EmployeeProfileId })
            .HasPrincipalKey(p => new { p.TenantId, p.EmployeeProfileId })
            .HasConstraintName("FK_CustomerInteractions_Employee")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(false);
    }
}
