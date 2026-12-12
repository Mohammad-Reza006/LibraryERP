using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LibraryERP.Domain.Entities.Audit;

namespace LibraryERP.Infrastructure.Persistence.Configurations.Audit;

public sealed class ActivityEventConfiguration : IEntityTypeConfiguration<ActivityEvent>
{
    public void Configure(EntityTypeBuilder<ActivityEvent> builder)
    {
        builder.ToTable("ActivityEvents", "audit", table =>
        {
            table.HasCheckConstraint("CK_ActivityEvents_Json", "DetailsJson IS NULL OR ISJSON(DetailsJson)=1");
            table.HasCheckConstraint("CK_ActivityEvents_EventType_NotBlank", "LEN(LTRIM(RTRIM(REPLACE(REPLACE(REPLACE(EventType, CHAR(9), N'' ''), CHAR(10), N'' ''), CHAR(13), N'' '')))) > 0");
            table.HasCheckConstraint("CK_ActivityEvents_EntityLocator_Consistent", "(EntitySchema IS NULL AND EntityName IS NULL AND EntityKey IS NULL)\n            OR\n            (\n                EntitySchema IS NOT NULL\n                AND LEN(LTRIM(RTRIM(REPLACE(REPLACE(REPLACE(EntitySchema, CHAR(9), N'' ''), CHAR(10), N'' ''), CHAR(13), N'' '')))) > 0\n                AND EntityName IS NOT NULL\n                AND LEN(LTRIM(RTRIM(REPLACE(REPLACE(REPLACE(EntityName, CHAR(9), N'' ''), CHAR(10), N'' ''), CHAR(13), N'' '')))) > 0\n                AND (EntityKey IS NULL OR LEN(LTRIM(RTRIM(REPLACE(REPLACE(REPLACE(EntityKey, CHAR(9), N'' ''), CHAR(10), N'' ''), CHAR(13), N'' '')))) > 0)\n            )");
        });

        builder.HasKey(e => e.ActivityEventId)
            .HasName("PK_ActivityEvents");

        builder.Property(e => e.ActivityEventId)
            .HasColumnName("ActivityEventId")
            .HasColumnType("bigint")
            .IsRequired()
            .UseIdentityColumn(1, 1);

        builder.Property(e => e.TenantId)
            .HasColumnName("TenantId")
            .HasColumnType("uniqueidentifier")
            .IsRequired(false);

        builder.Property(e => e.UserId)
            .HasColumnName("UserId")
            .HasColumnType("uniqueidentifier")
            .IsRequired(false);

        builder.Property(e => e.EventType)
            .HasColumnName("EventType")
            .HasColumnType("nvarchar(100)")
            .IsRequired()
            .HasMaxLength(100)
            .IsUnicode(true);

        builder.Property(e => e.EntitySchema)
            .HasColumnName("EntitySchema")
            .HasColumnType("nvarchar(128)")
            .IsRequired(false)
            .HasMaxLength(128)
            .IsUnicode(true);

        builder.Property(e => e.EntityName)
            .HasColumnName("EntityName")
            .HasColumnType("nvarchar(128)")
            .IsRequired(false)
            .HasMaxLength(128)
            .IsUnicode(true);

        builder.Property(e => e.EntityKey)
            .HasColumnName("EntityKey")
            .HasColumnType("nvarchar(200)")
            .IsRequired(false)
            .HasMaxLength(200)
            .IsUnicode(true);

        builder.Property(e => e.OccurredAtUtc)
            .HasColumnName("OccurredAtUtc")
            .HasColumnType("datetime2(3)")
            .IsRequired()
            .HasPrecision(3)
            .HasDefaultValueSql("SYSUTCDATETIME()");

        builder.Property(e => e.IpAddress)
            .HasColumnName("IpAddress")
            .HasColumnType("nvarchar(64)")
            .IsRequired(false)
            .HasMaxLength(64)
            .IsUnicode(true);

        builder.Property(e => e.CorrelationId)
            .HasColumnName("CorrelationId")
            .HasColumnType("uniqueidentifier")
            .IsRequired(false);

        builder.Property(e => e.DetailsJson)
            .HasColumnName("DetailsJson")
            .HasColumnType("nvarchar(max)")
            .IsRequired(false)
            .IsUnicode(true);


        builder.HasOne(e => e.Tenant)
            .WithMany(p => p.ActivityEvents)
            .HasForeignKey(e => e.TenantId)
            .HasPrincipalKey(p => p.TenantId)
            .HasConstraintName("FK_ActivityEvents_Tenant")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(false);

        builder.HasOne(e => e.User)
            .WithMany(p => p.ActivityEvents)
            .HasForeignKey(e => e.UserId)
            .HasPrincipalKey(p => p.UserId)
            .HasConstraintName("FK_ActivityEvents_User")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(false);

        builder.HasOne(e => e.UserTenantAccess)
            .WithMany(p => p.ActivityEvents)
            .HasForeignKey(e => new { e.UserId, e.TenantId })
            .HasPrincipalKey(p => new { p.UserId, p.TenantId })
            .HasConstraintName("FK_ActivityEvents_UserTenantAccess")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(false);

        var index_IX_Audit_Tenant_Occurred = builder.HasIndex(e => new { e.TenantId, e.OccurredAtUtc })
            .HasDatabaseName("IX_Audit_Tenant_Occurred");
        index_IX_Audit_Tenant_Occurred.IsDescending(false, true);
    }
}
