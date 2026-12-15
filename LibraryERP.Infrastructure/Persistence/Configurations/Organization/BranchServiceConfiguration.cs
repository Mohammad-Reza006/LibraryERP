using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LibraryERP.Domain.Entities.Organization;

namespace LibraryERP.Infrastructure.Persistence.Configurations.Organization;

public sealed class BranchServiceConfiguration : IEntityTypeConfiguration<BranchService>
{
    public void Configure(EntityTypeBuilder<BranchService> builder)
    {
        builder.ToTable("BranchServices", "organization", table =>
        {
            table.HasCheckConstraint("CK_BranchServices_Json", "ConfigurationJson IS NULL OR ISJSON(ConfigurationJson)=1");
        });

        builder.HasKey(e => e.BranchServiceId)
            .HasName("PK_BranchServices");

        builder.Property(e => e.BranchServiceId)
            .HasColumnName("BranchServiceId")
            .HasColumnType("bigint")
            .IsRequired()
            .UseIdentityColumn(1, 1);

        builder.Property(e => e.TenantId)
            .HasColumnName("TenantId")
            .HasColumnType("uniqueidentifier")
            .IsRequired();

        builder.Property(e => e.BranchId)
            .HasColumnName("BranchId")
            .HasColumnType("uniqueidentifier")
            .IsRequired();

        builder.Property(e => e.ServiceCode)
            .HasColumnName("ServiceCode")
            .HasColumnType("nvarchar(60)")
            .IsRequired()
            .HasMaxLength(60)
            .IsUnicode(true);

        builder.Property(e => e.IsEnabled)
            .HasColumnName("IsEnabled")
            .HasColumnType("bit")
            .IsRequired()
            .HasDefaultValueSql("1");

        builder.Property(e => e.ConfigurationJson)
            .HasColumnName("ConfigurationJson")
            .HasColumnType("nvarchar(max)")
            .IsRequired(false)
            .IsUnicode(true);


        builder.HasOne(e => e.Branch)
            .WithMany(p => p.BranchServices)
            .HasForeignKey(e => new { e.TenantId, e.BranchId })
            .HasPrincipalKey(p => new { p.TenantId, p.BranchId })
            .HasConstraintName("FK_BranchServices_Branch")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);

        builder.HasIndex(e => new { e.TenantId, e.BranchId, e.ServiceCode })
            .IsUnique()
            .HasDatabaseName("UQ_BranchServices");
    }
}
