using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LibraryERP.Domain.Entities.Security;

namespace LibraryERP.Infrastructure.Persistence.Configurations.Security;

public sealed class UserRoleAssignmentConfiguration : IEntityTypeConfiguration<UserRoleAssignment>
{
    public void Configure(EntityTypeBuilder<UserRoleAssignment> builder)
    {
        builder.ToTable("UserRoleAssignments", "security", table =>
        {
            table.HasCheckConstraint("CK_UserRoleAssignments_Expiry", "ExpiresAtUtc IS NULL OR ExpiresAtUtc > AssignedAtUtc");
        });

        builder.HasKey(e => e.UserRoleAssignmentId)
            .HasName("PK_UserRoleAssignments");

        builder.Property(e => e.UserRoleAssignmentId)
            .HasColumnName("UserRoleAssignmentId")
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

        builder.Property(e => e.BranchId)
            .HasColumnName("BranchId")
            .HasColumnType("uniqueidentifier")
            .IsRequired(false);

        builder.Property(e => e.RoleId)
            .HasColumnName("RoleId")
            .HasColumnType("bigint")
            .IsRequired();

        builder.Property(e => e.AssignedAtUtc)
            .HasColumnName("AssignedAtUtc")
            .HasColumnType("datetime2(3)")
            .IsRequired()
            .HasPrecision(3)
            .HasDefaultValueSql("SYSUTCDATETIME()");

        builder.Property(e => e.ExpiresAtUtc)
            .HasColumnName("ExpiresAtUtc")
            .HasColumnType("datetime2(3)")
            .IsRequired(false)
            .HasPrecision(3);


        builder.HasOne(e => e.Tenant)
            .WithMany(p => p.UserRoleAssignments)
            .HasForeignKey(e => e.TenantId)
            .HasPrincipalKey(p => p.TenantId)
            .HasConstraintName("FK_UserRoleAssignments_Tenant")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);

        builder.HasOne(e => e.Branch)
            .WithMany(p => p.UserRoleAssignments)
            .HasForeignKey(e => new { e.TenantId, e.BranchId })
            .HasPrincipalKey(p => new { p.TenantId, p.BranchId })
            .HasConstraintName("FK_UserRoleAssignments_Branch")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(false);

        builder.HasOne(e => e.Role)
            .WithMany(p => p.UserRoleAssignments)
            .HasForeignKey(e => e.RoleId)
            .HasPrincipalKey(p => p.RoleId)
            .HasConstraintName("FK_UserRoleAssignments_Role")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);

        builder.HasOne(e => e.UserTenantAccess)
            .WithMany(p => p.UserRoleAssignments)
            .HasForeignKey(e => new { e.UserId, e.TenantId })
            .HasPrincipalKey(p => new { p.UserId, p.TenantId })
            .HasConstraintName("FK_UserRoleAssignments_TenantAccess")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);
    }
}
