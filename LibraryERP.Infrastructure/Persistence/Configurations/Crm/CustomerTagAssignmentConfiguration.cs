using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LibraryERP.Domain.Entities.Crm;

namespace LibraryERP.Infrastructure.Persistence.Configurations.Crm;

public sealed class CustomerTagAssignmentConfiguration : IEntityTypeConfiguration<CustomerTagAssignment>
{
    public void Configure(EntityTypeBuilder<CustomerTagAssignment> builder)
    {
        builder.ToTable("CustomerTagAssignments", "crm");

        builder.HasKey(e => new { e.CustomerProfileId, e.CustomerTagId })
            .HasName("PK_CustomerTagAssignments");

        builder.Property(e => e.CustomerProfileId)
            .HasColumnName("CustomerProfileId")
            .HasColumnType("bigint")
            .IsRequired()
            .ValueGeneratedNever();

        builder.Property(e => e.CustomerTagId)
            .HasColumnName("CustomerTagId")
            .HasColumnType("bigint")
            .IsRequired()
            .ValueGeneratedNever();

        builder.Property(e => e.TenantId)
            .HasColumnName("TenantId")
            .HasColumnType("uniqueidentifier")
            .IsRequired();


        builder.HasOne(e => e.CustomerProfile)
            .WithMany(p => p.CustomerTagAssignments)
            .HasForeignKey(e => new { e.TenantId, e.CustomerProfileId })
            .HasPrincipalKey(p => new { p.TenantId, p.CustomerProfileId })
            .HasConstraintName("FK_CustomerTagAssignments_CustomerTenant")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);

        builder.HasOne(e => e.CustomerTag)
            .WithMany(p => p.CustomerTagAssignments)
            .HasForeignKey(e => new { e.TenantId, e.CustomerTagId })
            .HasPrincipalKey(p => new { p.TenantId, p.CustomerTagId })
            .HasConstraintName("FK_CustomerTagAssignments_TagTenant")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);
    }
}
