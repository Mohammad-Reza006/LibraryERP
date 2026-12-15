using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LibraryERP.Domain.Entities.Security;

namespace LibraryERP.Infrastructure.Persistence.Configurations.Security;

public sealed class PermissionConfiguration : IEntityTypeConfiguration<Permission>
{
    public void Configure(EntityTypeBuilder<Permission> builder)
    {
        builder.ToTable("Permissions", "security");

        builder.HasKey(e => e.PermissionId)
            .HasName("PK_Permissions");

        builder.Property(e => e.PermissionId)
            .HasColumnName("PermissionId")
            .HasColumnType("bigint")
            .IsRequired()
            .UseIdentityColumn(1, 1);

        builder.Property(e => e.Code)
            .HasColumnName("Code")
            .HasColumnType("nvarchar(150)")
            .IsRequired()
            .HasMaxLength(150)
            .IsUnicode(true);

        builder.Property(e => e.Description)
            .HasColumnName("Description")
            .HasColumnType("nvarchar(500)")
            .IsRequired(false)
            .HasMaxLength(500)
            .IsUnicode(true);


        builder.HasIndex(e => e.Code)
            .IsUnique()
            .HasDatabaseName("UQ_Permissions_Code");
    }
}
