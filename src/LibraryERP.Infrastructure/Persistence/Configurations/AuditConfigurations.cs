using LibraryERP.Domain.Entities.Audit;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraryERP.Infrastructure.Persistence.Configurations;

public class AuditConfigurations : IEntityTypeConfiguration<AuditEntry>
{
    public void Configure(EntityTypeBuilder<AuditEntry> b)
    {
        b.ToTable("AuditEntries", "audit");
        b.HasKey(x => x.Id);
        b.Property(x => x.EntityType).IsRequired().HasMaxLength(100);
        b.Property(x => x.EntityKey).IsRequired().HasMaxLength(100);
        b.Property(x => x.Action).IsRequired().HasMaxLength(100);
        b.Property(x => x.Details).HasMaxLength(2000);
        b.Property(x => x.PerformedBy).HasMaxLength(200);
        b.Property(x => x.ChangedAtUtc).HasDefaultValueSql("SYSUTCDATETIME()");
        b.HasIndex(x => new { x.EntityType, x.EntityKey, x.ChangedAtUtc });
    }
}