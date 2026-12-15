using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LibraryERP.Domain.Entities.Facilities;

namespace LibraryERP.Infrastructure.Persistence.Configurations.Facilities;

public sealed class ResourceReservationConfiguration : IEntityTypeConfiguration<ResourceReservation>
{
    public void Configure(EntityTypeBuilder<ResourceReservation> builder)
    {
        builder.ToTable("ResourceReservations", "facilities", table =>
        {
            table.HasCheckConstraint("CK_ResourceReservations_Dates", "EndsAtUtc > StartsAtUtc");
            table.HasCheckConstraint("CK_Code_ResourceReservations_Status", "Status IN (1, 2, 3, 4, 5, 6)");
        });

        builder.HasKey(e => e.ResourceReservationId)
            .HasName("PK_ResourceReservations");

        builder.Property(e => e.ResourceReservationId)
            .HasColumnName("ResourceReservationId")
            .HasColumnType("bigint")
            .IsRequired()
            .UseIdentityColumn(1, 1);

        builder.Property(e => e.TenantId)
            .HasColumnName("TenantId")
            .HasColumnType("uniqueidentifier")
            .IsRequired();

        builder.Property(e => e.ResourceId)
            .HasColumnName("ResourceId")
            .HasColumnType("bigint")
            .IsRequired();

        builder.Property(e => e.CustomerProfileId)
            .HasColumnName("CustomerProfileId")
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


        builder.HasOne(e => e.Resource)
            .WithMany(p => p.ResourceReservations)
            .HasForeignKey(e => new { e.TenantId, e.ResourceId })
            .HasPrincipalKey(p => new { p.TenantId, p.ResourceId })
            .HasConstraintName("FK_ResourceReservations_Resource")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);

        builder.HasOne(e => e.CustomerProfile)
            .WithMany(p => p.ResourceReservations)
            .HasForeignKey(e => new { e.TenantId, e.CustomerProfileId })
            .HasPrincipalKey(p => new { p.TenantId, p.CustomerProfileId })
            .HasConstraintName("FK_ResourceReservations_Customer")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);

        var index_IX_ResourceReservations_Tenant_Resource_Starts = builder.HasIndex(e => new { e.TenantId, e.ResourceId, e.StartsAtUtc })
            .HasDatabaseName("IX_ResourceReservations_Tenant_Resource_Starts");
        index_IX_ResourceReservations_Tenant_Resource_Starts.IncludeProperties("EndsAtUtc", "Status", "CustomerProfileId");
    }
}
