using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LibraryERP.Domain.Entities.Security;

namespace LibraryERP.Infrastructure.Persistence.Configurations.Security;

public sealed class UserTenantAccessConfiguration : IEntityTypeConfiguration<UserTenantAccess>
{
    public void Configure(EntityTypeBuilder<UserTenantAccess> builder)
    {
        builder.ToTable("UserTenantAccess", "security");

        builder.HasKey(e => e.UserTenantAccessId)
            .HasName("PK_UserTenantAccess");

        builder.HasAlternateKey(e => new { e.UserId, e.TenantId })
            .HasName("UQ_UserTenantAccess");

        builder.Property(e => e.UserTenantAccessId)
            .HasColumnName("UserTenantAccessId")
            .HasColumnType("bigint")
            .IsRequired()
            .UseIdentityColumn(1, 1);

        builder.Property(e => e.UserId)
            .HasColumnName("UserId")
            .HasColumnType("uniqueidentifier")
            .IsRequired();

        builder.Property(e => e.TenantId)
            .HasColumnName("TenantId")
            .HasColumnType("uniqueidentifier")
            .IsRequired();

        builder.Property(e => e.IsActive)
            .HasColumnName("IsActive")
            .HasColumnType("bit")
            .IsRequired()
            .HasDefaultValueSql("1");

        builder.Property(e => e.JoinedAtUtc)
            .HasColumnName("JoinedAtUtc")
            .HasColumnType("datetime2(3)")
            .IsRequired()
            .HasPrecision(3)
            .HasDefaultValueSql("SYSUTCDATETIME()");


        builder.HasOne(e => e.User)
            .WithMany(p => p.UserTenantAccess)
            .HasForeignKey(e => e.UserId)
            .HasPrincipalKey(p => p.UserId)
            .HasConstraintName("FK_UserTenantAccess_User")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);

        builder.HasOne(e => e.Tenant)
            .WithMany(p => p.UserTenantAccess)
            .HasForeignKey(e => e.TenantId)
            .HasPrincipalKey(p => p.TenantId)
            .HasConstraintName("FK_UserTenantAccess_Tenant")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);
    }
}
