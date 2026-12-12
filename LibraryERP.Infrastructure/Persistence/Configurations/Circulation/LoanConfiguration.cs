using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LibraryERP.Domain.Entities.Circulation;

namespace LibraryERP.Infrastructure.Persistence.Configurations.Circulation;

public sealed class LoanConfiguration : IEntityTypeConfiguration<Loan>
{
    public void Configure(EntityTypeBuilder<Loan> builder)
    {
        builder.ToTable("Loans", "circulation", table =>
        {
            table.HasCheckConstraint("CK_Loans_Dates", "DueAtUtc > CheckedOutAtUtc AND (ReturnedAtUtc IS NULL OR ReturnedAtUtc >= CheckedOutAtUtc)");
            table.HasCheckConstraint("CK_Code_Loans_LoanStatus", "LoanStatus IN (1, 2, 3, 4)");
        });

        builder.HasKey(e => e.LoanId)
            .HasName("PK_Loans");

        builder.Property(e => e.LoanId)
            .HasColumnName("LoanId")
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
            .IsRequired();

        builder.Property(e => e.BookCopyId)
            .HasColumnName("BookCopyId")
            .HasColumnType("bigint")
            .IsRequired();

        builder.Property(e => e.CustomerProfileId)
            .HasColumnName("CustomerProfileId")
            .HasColumnType("bigint")
            .IsRequired();

        builder.Property(e => e.CheckedOutByEmployeeId)
            .HasColumnName("CheckedOutByEmployeeId")
            .HasColumnType("bigint")
            .IsRequired(false);

        builder.Property(e => e.CheckedOutAtUtc)
            .HasColumnName("CheckedOutAtUtc")
            .HasColumnType("datetime2(3)")
            .IsRequired()
            .HasPrecision(3);

        builder.Property(e => e.DueAtUtc)
            .HasColumnName("DueAtUtc")
            .HasColumnType("datetime2(3)")
            .IsRequired()
            .HasPrecision(3);

        builder.Property(e => e.ReturnedAtUtc)
            .HasColumnName("ReturnedAtUtc")
            .HasColumnType("datetime2(3)")
            .IsRequired(false)
            .HasPrecision(3);

        builder.Property(e => e.ReturnedToBranchId)
            .HasColumnName("ReturnedToBranchId")
            .HasColumnType("uniqueidentifier")
            .IsRequired(false);

        builder.Property(e => e.LoanStatus)
            .HasColumnName("LoanStatus")
            .HasColumnType("tinyint")
            .IsRequired()
            .HasConversion<byte>();

        builder.Property(e => e.RowVersion)
            .HasColumnName("RowVersion")
            .HasColumnType("rowversion")
            .IsRequired()
            .IsRowVersion();


        builder.HasOne(e => e.BookCopy)
            .WithMany(p => p.Loans)
            .HasForeignKey(e => new { e.TenantId, e.BookCopyId })
            .HasPrincipalKey(p => new { p.TenantId, p.BookCopyId })
            .HasConstraintName("FK_Loans_Copy")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);

        builder.HasOne(e => e.CustomerProfile)
            .WithMany(p => p.Loans)
            .HasForeignKey(e => new { e.TenantId, e.CustomerProfileId })
            .HasPrincipalKey(p => new { p.TenantId, p.CustomerProfileId })
            .HasConstraintName("FK_Loans_Customer")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);

        builder.HasOne(e => e.Branch)
            .WithMany(p => p.LoansAsBranch)
            .HasForeignKey(e => new { e.TenantId, e.BranchId })
            .HasPrincipalKey(p => new { p.TenantId, p.BranchId })
            .HasConstraintName("FK_Loans_Branch")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);

        builder.HasOne(e => e.ReturnedToBranch)
            .WithMany(p => p.LoansAsReturnedToBranch)
            .HasForeignKey(e => new { e.TenantId, e.ReturnedToBranchId })
            .HasPrincipalKey(p => new { p.TenantId, p.BranchId })
            .HasConstraintName("FK_Loans_ReturnBranch")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(false);

        builder.HasOne(e => e.CheckedOutByEmployee)
            .WithMany(p => p.Loans)
            .HasForeignKey(e => new { e.TenantId, e.CheckedOutByEmployeeId })
            .HasPrincipalKey(p => new { p.TenantId, p.EmployeeProfileId })
            .HasConstraintName("FK_Loans_CheckedOutByEmployee")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(false);

        var index_IX_Loans_Tenant_Customer_Due = builder.HasIndex(e => new { e.TenantId, e.CustomerProfileId, e.DueAtUtc })
            .HasDatabaseName("IX_Loans_Tenant_Customer_Due");
        index_IX_Loans_Tenant_Customer_Due.IncludeProperties("LoanStatus", "ReturnedAtUtc");
    }
}
