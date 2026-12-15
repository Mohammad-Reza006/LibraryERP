using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LibraryERP.Domain.Entities.Crm;

namespace LibraryERP.Infrastructure.Persistence.Configurations.Crm;

public sealed class ServiceRequestConfiguration : IEntityTypeConfiguration<ServiceRequest>
{
    public void Configure(EntityTypeBuilder<ServiceRequest> builder)
    {
        builder.ToTable("ServiceRequests", "crm", table =>
        {
            table.HasCheckConstraint("CK_Code_ServiceRequests_Priority", "Priority IN (1, 2, 3, 4)");
            table.HasCheckConstraint("CK_Code_ServiceRequests_Status", "Status IN (1, 2, 3, 4, 5, 6)");
        });

        builder.HasKey(e => e.ServiceRequestId)
            .HasName("PK_ServiceRequests");

        builder.Property(e => e.ServiceRequestId)
            .HasColumnName("ServiceRequestId")
            .HasColumnType("bigint")
            .IsRequired()
            .UseIdentityColumn(1, 1);

        builder.Property(e => e.TenantId)
            .HasColumnName("TenantId")
            .HasColumnType("uniqueidentifier")
            .IsRequired();

        builder.Property(e => e.BranchId)
            .HasColumnName("BranchId")
            .HasColumnType("uniqueidentifier")
            .IsRequired(false);

        builder.Property(e => e.CustomerProfileId)
            .HasColumnName("CustomerProfileId")
            .HasColumnType("bigint")
            .IsRequired();

        builder.Property(e => e.AssignedEmployeeProfileId)
            .HasColumnName("AssignedEmployeeProfileId")
            .HasColumnType("bigint")
            .IsRequired(false);

        builder.Property(e => e.RequestNumber)
            .HasColumnName("RequestNumber")
            .HasColumnType("nvarchar(60)")
            .IsRequired()
            .HasMaxLength(60)
            .IsUnicode(true);

        builder.Property(e => e.Category)
            .HasColumnName("Category")
            .HasColumnType("nvarchar(80)")
            .IsRequired()
            .HasMaxLength(80)
            .IsUnicode(true);

        builder.Property(e => e.Subject)
            .HasColumnName("Subject")
            .HasColumnType("nvarchar(200)")
            .IsRequired()
            .HasMaxLength(200)
            .IsUnicode(true);

        builder.Property(e => e.Description)
            .HasColumnName("Description")
            .HasColumnType("nvarchar(max)")
            .IsRequired(false)
            .IsUnicode(true);

        builder.Property(e => e.Priority)
            .HasColumnName("Priority")
            .HasColumnType("tinyint")
            .IsRequired()
            .HasDefaultValueSql("2")
            .HasConversion<byte>();

        builder.Property(e => e.Status)
            .HasColumnName("Status")
            .HasColumnType("tinyint")
            .IsRequired()
            .HasDefaultValueSql("1")
            .HasConversion<byte>();

        builder.Property(e => e.CreatedAtUtc)
            .HasColumnName("CreatedAtUtc")
            .HasColumnType("datetime2(3)")
            .IsRequired()
            .HasPrecision(3)
            .HasDefaultValueSql("SYSUTCDATETIME()");

        builder.Property(e => e.ClosedAtUtc)
            .HasColumnName("ClosedAtUtc")
            .HasColumnType("datetime2(3)")
            .IsRequired(false)
            .HasPrecision(3);

        builder.Property(e => e.RowVersion)
            .HasColumnName("RowVersion")
            .HasColumnType("rowversion")
            .IsRequired()
            .IsRowVersion();


        builder.HasOne(e => e.CustomerProfile)
            .WithMany(p => p.ServiceRequests)
            .HasForeignKey(e => new { e.TenantId, e.CustomerProfileId })
            .HasPrincipalKey(p => new { p.TenantId, p.CustomerProfileId })
            .HasConstraintName("FK_ServiceRequests_Customer")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);

        builder.HasOne(e => e.Branch)
            .WithMany(p => p.ServiceRequests)
            .HasForeignKey(e => new { e.TenantId, e.BranchId })
            .HasPrincipalKey(p => new { p.TenantId, p.BranchId })
            .HasConstraintName("FK_ServiceRequests_Branch")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(false);

        builder.HasOne(e => e.AssignedEmployeeProfile)
            .WithMany(p => p.ServiceRequests)
            .HasForeignKey(e => new { e.TenantId, e.AssignedEmployeeProfileId })
            .HasPrincipalKey(p => new { p.TenantId, p.EmployeeProfileId })
            .HasConstraintName("FK_ServiceRequests_AssignedEmployee")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(false);

        builder.HasIndex(e => new { e.TenantId, e.RequestNumber })
            .IsUnique()
            .HasDatabaseName("UQ_ServiceRequests_Number");
    }
}
