using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LibraryERP.Domain.Entities.Circulation;

namespace LibraryERP.Infrastructure.Persistence.Configurations.Circulation;

public sealed class BookCopyConfiguration : IEntityTypeConfiguration<BookCopy>
{
    public void Configure(EntityTypeBuilder<BookCopy> builder)
    {
        builder.ToTable("BookCopies", "circulation", table =>
        {
            table.HasCheckConstraint("CK_BookCopies_AcquisitionCost_NonNegative", "AcquisitionCost IS NULL OR AcquisitionCost >= 0");
            table.HasCheckConstraint("CK_Code_BookCopies_ConditionStatus", "ConditionStatus IN (1, 2, 3, 4, 5)");
            table.HasCheckConstraint("CK_Code_BookCopies_CirculationStatus", "CirculationStatus IN (1, 2, 3, 4, 5, 6)");
        });

        builder.HasKey(e => e.BookCopyId)
            .HasName("PK_BookCopies");

        builder.HasAlternateKey(e => new { e.TenantId, e.BookCopyId })
            .HasName("UQ_BookCopies_Tenant_Id");

        builder.Property(e => e.BookCopyId)
            .HasColumnName("BookCopyId")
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

        builder.Property(e => e.BookEditionId)
            .HasColumnName("BookEditionId")
            .HasColumnType("bigint")
            .IsRequired();

        builder.Property(e => e.Barcode)
            .HasColumnName("Barcode")
            .HasColumnType("nvarchar(100)")
            .IsRequired()
            .HasMaxLength(100)
            .IsUnicode(true);

        builder.Property(e => e.AcquisitionDate)
            .HasColumnName("AcquisitionDate")
            .HasColumnType("date")
            .IsRequired(false);

        builder.Property(e => e.AcquisitionCost)
            .HasColumnName("AcquisitionCost")
            .HasColumnType("decimal(19,4)")
            .IsRequired(false)
            .HasPrecision(19, 4);

        builder.Property(e => e.ConditionStatus)
            .HasColumnName("ConditionStatus")
            .HasColumnType("tinyint")
            .IsRequired()
            .HasDefaultValueSql("1")
            .HasConversion<byte>();

        builder.Property(e => e.CirculationStatus)
            .HasColumnName("CirculationStatus")
            .HasColumnType("tinyint")
            .IsRequired()
            .HasDefaultValueSql("1")
            .HasConversion<byte>();

        builder.Property(e => e.IsDeleted)
            .HasColumnName("IsDeleted")
            .HasColumnType("bit")
            .IsRequired()
            .HasDefaultValueSql("0");

        builder.Property(e => e.RowVersion)
            .HasColumnName("RowVersion")
            .HasColumnType("rowversion")
            .IsRequired()
            .IsRowVersion();


        builder.HasOne(e => e.Branch)
            .WithMany(p => p.BookCopies)
            .HasForeignKey(e => new { e.TenantId, e.BranchId })
            .HasPrincipalKey(p => new { p.TenantId, p.BranchId })
            .HasConstraintName("FK_BookCopies_Branch")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);

        builder.HasOne(e => e.BookEdition)
            .WithMany(p => p.BookCopies)
            .HasForeignKey(e => e.BookEditionId)
            .HasPrincipalKey(p => p.BookEditionId)
            .HasConstraintName("FK_BookCopies_Edition")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);

        builder.HasIndex(e => new { e.TenantId, e.Barcode })
            .IsUnique()
            .HasDatabaseName("UQ_BookCopies_Barcode");

        builder.HasIndex(e => new { e.TenantId, e.BranchId, e.CirculationStatus })
            .HasFilter("IsDeleted = 0")
            .HasDatabaseName("IX_BookCopies_Branch_Status");
    }
}
