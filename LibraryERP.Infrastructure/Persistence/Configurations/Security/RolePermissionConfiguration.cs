using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LibraryERP.Domain.Entities.Security;

namespace LibraryERP.Infrastructure.Persistence.Configurations.Security;

public sealed class RolePermissionConfiguration : IEntityTypeConfiguration<RolePermission>
{
    public void Configure(EntityTypeBuilder<RolePermission> builder)
    {
        builder.ToTable("RolePermissions", "security");

        builder.HasKey(e => new { e.RoleId, e.PermissionId })
            .HasName("PK_RolePermissions");

        builder.Property(e => e.RoleId)
            .HasColumnName("RoleId")
            .HasColumnType("bigint")
            .IsRequired()
            .ValueGeneratedNever();

        builder.Property(e => e.PermissionId)
            .HasColumnName("PermissionId")
            .HasColumnType("bigint")
            .IsRequired()
            .ValueGeneratedNever();


        builder.HasOne(e => e.Role)
            .WithMany(p => p.RolePermissions)
            .HasForeignKey(e => e.RoleId)
            .HasPrincipalKey(p => p.RoleId)
            .HasConstraintName("FK_RolePermissions_Role")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);

        builder.HasOne(e => e.Permission)
            .WithMany(p => p.RolePermissions)
            .HasForeignKey(e => e.PermissionId)
            .HasPrincipalKey(p => p.PermissionId)
            .HasConstraintName("FK_RolePermissions_Permission")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);
    }
}
