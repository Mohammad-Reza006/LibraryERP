using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LibraryERP.Domain.Entities.Facilities;

namespace LibraryERP.Infrastructure.Persistence.Configurations.Facilities;

public sealed class ResourceConfiguration : IEntityTypeConfiguration<Resource>
{
    public void Configure(EntityTypeBuilder<Resource> builder)
    {
        builder.ToTable("Resources", "facilities", table =>
        {
            table.HasCheckConstraint("CK_Resources_Capacity", "Capacity IS NULL OR Capacity > 0");
            table.HasCheckConstraint("CK_Resources_RequiredText", "LEN(LTRIM(RTRIM(ResourceType))) > 0\n                AND LEN(LTRIM(RTRIM(ResourceCode))) > 0\n                AND LEN(LTRIM(RTRIM(Name))) > 0");
        });

        builder.HasKey(e => e.ResourceId)
            .HasName("PK_Resources");

        builder.HasAlternateKey(e => new { e.TenantId, e.ResourceId })
            .HasName("UQ_Resources_Tenant_Id");

        builder.Property(e => e.ResourceId)
            .HasColumnName("ResourceId")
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

        builder.Property(e => e.ResourceType)
            .HasColumnName("ResourceType")
            .HasColumnType("nvarchar(80)")
            .IsRequired()
            .HasMaxLength(80)
            .IsUnicode(true);

        builder.Property(e => e.ResourceCode)
            .HasColumnName("ResourceCode")
            .HasColumnType("nvarchar(80)")
            .IsRequired()
            .HasMaxLength(80)
            .IsUnicode(true);

        builder.Property(e => e.Name)
            .HasColumnName("Name")
            .HasColumnType("nvarchar(150)")
            .IsRequired()
            .HasMaxLength(150)
            .IsUnicode(true);

        builder.Property(e => e.Capacity)
            .HasColumnName("Capacity")
            .HasColumnType("int")
            .IsRequired(false);

        builder.Property(e => e.IsReservable)
            .HasColumnName("IsReservable")
            .HasColumnType("bit")
            .IsRequired()
            .HasDefaultValueSql("1");

        builder.Property(e => e.IsActive)
            .HasColumnName("IsActive")
            .HasColumnType("bit")
            .IsRequired()
            .HasDefaultValueSql("1");


        builder.HasOne(e => e.Branch)
            .WithMany(p => p.Resources)
            .HasForeignKey(e => new { e.TenantId, e.BranchId })
            .HasPrincipalKey(p => new { p.TenantId, p.BranchId })
            .HasConstraintName("FK_Resources_Branch")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);

        builder.HasIndex(e => new { e.TenantId, e.BranchId, e.ResourceCode })
            .IsUnique()
            .HasDatabaseName("UQ_Resources_Code");
    }
}
