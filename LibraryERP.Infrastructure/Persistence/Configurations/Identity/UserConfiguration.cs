using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LibraryERP.Domain.Entities.Identity;

namespace LibraryERP.Infrastructure.Persistence.Configurations.Identity;

public sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users", "identity");

        builder.HasKey(e => e.UserId)
            .HasName("PK_Users");

        builder.Property(e => e.UserId)
            .HasColumnName("UserId")
            .HasColumnType("uniqueidentifier")
            .IsRequired()
            .HasDefaultValueSql("NEWSEQUENTIALID()");

        builder.Property(e => e.Email)
            .HasColumnName("Email")
            .HasColumnType("nvarchar(254)")
            .IsRequired(false)
            .HasMaxLength(254)
            .IsUnicode(true);

        builder.Property(e => e.PhoneNumber)
            .HasColumnName("PhoneNumber")
            .HasColumnType("nvarchar(40)")
            .IsRequired(false)
            .HasMaxLength(40)
            .IsUnicode(true);

        builder.Property(e => e.UserName)
            .HasColumnName("UserName")
            .HasColumnType("nvarchar(100)")
            .IsRequired()
            .HasMaxLength(100)
            .IsUnicode(true);

        builder.Property(e => e.PasswordHash)
            .HasColumnName("PasswordHash")
            .HasColumnType("nvarchar(500)")
            .IsRequired(false)
            .HasMaxLength(500)
            .IsUnicode(true);

        builder.Property(e => e.EmailConfirmed)
            .HasColumnName("EmailConfirmed")
            .HasColumnType("bit")
            .IsRequired()
            .HasDefaultValueSql("0");

        builder.Property(e => e.PhoneConfirmed)
            .HasColumnName("PhoneConfirmed")
            .HasColumnType("bit")
            .IsRequired()
            .HasDefaultValueSql("0");

        builder.Property(e => e.IsActive)
            .HasColumnName("IsActive")
            .HasColumnType("bit")
            .IsRequired()
            .HasDefaultValueSql("1");

        builder.Property(e => e.CreatedAtUtc)
            .HasColumnName("CreatedAtUtc")
            .HasColumnType("datetime2(3)")
            .IsRequired()
            .HasPrecision(3)
            .HasDefaultValueSql("SYSUTCDATETIME()");

        builder.Property(e => e.LastLoginAtUtc)
            .HasColumnName("LastLoginAtUtc")
            .HasColumnType("datetime2(3)")
            .IsRequired(false)
            .HasPrecision(3);

        builder.Property(e => e.RowVersion)
            .HasColumnName("RowVersion")
            .HasColumnType("rowversion")
            .IsRequired()
            .IsRowVersion();


        builder.HasIndex(e => e.UserName)
            .IsUnique()
            .HasDatabaseName("UQ_Users_UserName");

        builder.HasIndex(e => e.Email)
            .IsUnique()
            .HasFilter("Email IS NOT NULL")
            .HasDatabaseName("UX_Users_Email_NotNull");

        builder.HasIndex(e => e.PhoneNumber)
            .IsUnique()
            .HasFilter("PhoneNumber IS NOT NULL")
            .HasDatabaseName("UX_Users_Phone_NotNull");
    }
}
