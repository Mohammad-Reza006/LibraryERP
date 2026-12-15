using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LibraryERP.Domain.Entities.Staff;

namespace LibraryERP.Infrastructure.Persistence.Configurations.Staff;

public sealed class EmployeeProfileConfiguration : IEntityTypeConfiguration<EmployeeProfile>
{
    public void Configure(EntityTypeBuilder<EmployeeProfile> builder)
    {
        builder.ToTable("EmployeeProfiles", "staff", table =>
        {
            table.HasCheckConstraint("CK_Code_EmployeeProfiles_EmploymentStatus", "EmploymentStatus IN (1, 2, 3, 4)");
        });

        builder.HasKey(e => e.EmployeeProfileId)
            .HasName("PK_EmployeeProfiles");

        builder.HasAlternateKey(e => new { e.TenantId, e.EmployeeProfileId })
            .HasName("UQ_EmployeeProfiles_Tenant_Id");

        builder.Property(e => e.EmployeeProfileId)
            .HasColumnName("EmployeeProfileId")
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

        builder.Property(e => e.EmployeeNumber)
            .HasColumnName("EmployeeNumber")
            .HasColumnType("nvarchar(60)")
            .IsRequired()
            .HasMaxLength(60)
            .IsUnicode(true);

        builder.Property(e => e.FirstName)
            .HasColumnName("FirstName")
            .HasColumnType("nvarchar(100)")
            .IsRequired()
            .HasMaxLength(100)
            .IsUnicode(true);

        builder.Property(e => e.LastName)
            .HasColumnName("LastName")
            .HasColumnType("nvarchar(100)")
            .IsRequired()
            .HasMaxLength(100)
            .IsUnicode(true);

        builder.Property(e => e.EmploymentStatus)
            .HasColumnName("EmploymentStatus")
            .HasColumnType("tinyint")
            .IsRequired()
            .HasDefaultValueSql("1")
            .HasConversion<byte>();

        builder.Property(e => e.HireDate)
            .HasColumnName("HireDate")
            .HasColumnType("date")
            .IsRequired(false);

        builder.Property(e => e.CreatedAtUtc)
            .HasColumnName("CreatedAtUtc")
            .HasColumnType("datetime2(3)")
            .IsRequired()
            .HasPrecision(3)
            .HasDefaultValueSql("SYSUTCDATETIME()");


        builder.HasOne(e => e.Tenant)
            .WithMany(p => p.EmployeeProfiles)
            .HasForeignKey(e => e.TenantId)
            .HasPrincipalKey(p => p.TenantId)
            .HasConstraintName("FK_EmployeeProfiles_Tenant")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);

        builder.HasOne(e => e.UserTenantAccess)
            .WithMany(p => p.EmployeeProfiles)
            .HasForeignKey(e => new { e.UserId, e.TenantId })
            .HasPrincipalKey(p => new { p.UserId, p.TenantId })
            .HasConstraintName("FK_EmployeeProfiles_TenantAccess")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);

        builder.HasIndex(e => new { e.TenantId, e.EmployeeNumber })
            .IsUnique()
            .HasDatabaseName("UQ_EmployeeProfiles_Number");

        builder.HasIndex(e => new { e.TenantId, e.UserId })
            .IsUnique()
            .HasDatabaseName("UQ_EmployeeProfiles_User");
    }
}
