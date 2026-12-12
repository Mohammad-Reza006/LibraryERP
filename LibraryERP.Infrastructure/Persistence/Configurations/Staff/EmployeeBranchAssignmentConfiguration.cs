using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LibraryERP.Domain.Entities.Staff;

namespace LibraryERP.Infrastructure.Persistence.Configurations.Staff;

public sealed class EmployeeBranchAssignmentConfiguration : IEntityTypeConfiguration<EmployeeBranchAssignment>
{
    public void Configure(EntityTypeBuilder<EmployeeBranchAssignment> builder)
    {
        builder.ToTable("EmployeeBranchAssignments", "staff", table =>
        {
            table.HasCheckConstraint("CK_EmployeeBranch_Dates", "EndsOn IS NULL OR EndsOn >= StartsOn");
        });

        builder.HasKey(e => e.EmployeeBranchAssignmentId)
            .HasName("PK_EmployeeBranchAssignments");

        builder.Property(e => e.EmployeeBranchAssignmentId)
            .HasColumnName("EmployeeBranchAssignmentId")
            .HasColumnType("bigint")
            .IsRequired()
            .UseIdentityColumn(1, 1);

        builder.Property(e => e.TenantId)
            .HasColumnName("TenantId")
            .HasColumnType("uniqueidentifier")
            .IsRequired();

        builder.Property(e => e.EmployeeProfileId)
            .HasColumnName("EmployeeProfileId")
            .HasColumnType("bigint")
            .IsRequired();

        builder.Property(e => e.BranchId)
            .HasColumnName("BranchId")
            .HasColumnType("uniqueidentifier")
            .IsRequired();

        builder.Property(e => e.StartsOn)
            .HasColumnName("StartsOn")
            .HasColumnType("date")
            .IsRequired();

        builder.Property(e => e.EndsOn)
            .HasColumnName("EndsOn")
            .HasColumnType("date")
            .IsRequired(false);

        builder.Property(e => e.IsPrimary)
            .HasColumnName("IsPrimary")
            .HasColumnType("bit")
            .IsRequired()
            .HasDefaultValueSql("0");


        builder.HasOne(e => e.EmployeeProfile)
            .WithMany(p => p.EmployeeBranchAssignments)
            .HasForeignKey(e => new { e.TenantId, e.EmployeeProfileId })
            .HasPrincipalKey(p => new { p.TenantId, p.EmployeeProfileId })
            .HasConstraintName("FK_EmployeeBranch_Employee")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);

        builder.HasOne(e => e.Branch)
            .WithMany(p => p.EmployeeBranchAssignments)
            .HasForeignKey(e => new { e.TenantId, e.BranchId })
            .HasPrincipalKey(p => new { p.TenantId, p.BranchId })
            .HasConstraintName("FK_EmployeeBranch_Branch")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);
    }
}
