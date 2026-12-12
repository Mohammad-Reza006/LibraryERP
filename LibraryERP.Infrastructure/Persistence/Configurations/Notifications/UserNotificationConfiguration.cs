using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LibraryERP.Domain.Entities.Notifications;

namespace LibraryERP.Infrastructure.Persistence.Configurations.Notifications;

public sealed class UserNotificationConfiguration : IEntityTypeConfiguration<UserNotification>
{
    public void Configure(EntityTypeBuilder<UserNotification> builder)
    {
        builder.ToTable("UserNotifications", "notifications", table =>
        {
            table.HasCheckConstraint("CK_UserNotifications_Json", "PayloadJson IS NULL OR ISJSON(PayloadJson)=1");
            table.HasCheckConstraint("CK_UserNotifications_ReadAfterCreated", "ReadAtUtc IS NULL OR ReadAtUtc >= CreatedAtUtc");
            table.HasCheckConstraint("CK_UserNotifications_RequiredText", "LEN(LTRIM(RTRIM(NotificationType))) > 0 AND LEN(LTRIM(RTRIM(Title))) > 0");
        });

        builder.HasKey(e => e.UserNotificationId)
            .HasName("PK_UserNotifications");

        builder.Property(e => e.UserNotificationId)
            .HasColumnName("UserNotificationId")
            .HasColumnType("bigint")
            .IsRequired()
            .UseIdentityColumn(1, 1);

        builder.Property(e => e.TenantId)
            .HasColumnName("TenantId")
            .HasColumnType("uniqueidentifier")
            .IsRequired();

        builder.Property(e => e.UserId)
            .HasColumnName("UserId")
            .HasColumnType("uniqueidentifier")
            .IsRequired();

        builder.Property(e => e.NotificationType)
            .HasColumnName("NotificationType")
            .HasColumnType("nvarchar(80)")
            .IsRequired()
            .HasMaxLength(80)
            .IsUnicode(true);

        builder.Property(e => e.Title)
            .HasColumnName("Title")
            .HasColumnType("nvarchar(200)")
            .IsRequired()
            .HasMaxLength(200)
            .IsUnicode(true);

        builder.Property(e => e.Body)
            .HasColumnName("Body")
            .HasColumnType("nvarchar(1000)")
            .IsRequired(false)
            .HasMaxLength(1000)
            .IsUnicode(true);

        builder.Property(e => e.PayloadJson)
            .HasColumnName("PayloadJson")
            .HasColumnType("nvarchar(max)")
            .IsRequired(false)
            .IsUnicode(true);

        builder.Property(e => e.CreatedAtUtc)
            .HasColumnName("CreatedAtUtc")
            .HasColumnType("datetime2(3)")
            .IsRequired()
            .HasPrecision(3)
            .HasDefaultValueSql("SYSUTCDATETIME()");

        builder.Property(e => e.ReadAtUtc)
            .HasColumnName("ReadAtUtc")
            .HasColumnType("datetime2(3)")
            .IsRequired(false)
            .HasPrecision(3);


        builder.HasOne(e => e.Tenant)
            .WithMany(p => p.UserNotifications)
            .HasForeignKey(e => e.TenantId)
            .HasPrincipalKey(p => p.TenantId)
            .HasConstraintName("FK_UserNotifications_Tenant")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);

        builder.HasOne(e => e.RecipientTenantAccess)
            .WithMany(p => p.UserNotifications)
            .HasForeignKey(e => new { e.UserId, e.TenantId })
            .HasPrincipalKey(p => new { p.UserId, p.TenantId })
            .HasConstraintName("FK_UserNotifications_TenantAccess")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);

        var index_IX_Notifications_Tenant_User_Created = builder.HasIndex(e => new { e.TenantId, e.UserId, e.CreatedAtUtc })
            .HasDatabaseName("IX_Notifications_Tenant_User_Created");
        index_IX_Notifications_Tenant_User_Created.IsDescending(false, false, true);
        index_IX_Notifications_Tenant_User_Created.IncludeProperties("ReadAtUtc");
    }
}
