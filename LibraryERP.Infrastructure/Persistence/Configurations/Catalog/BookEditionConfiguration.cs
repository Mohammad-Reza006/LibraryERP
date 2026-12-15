using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LibraryERP.Domain.Entities.Catalog;

namespace LibraryERP.Infrastructure.Persistence.Configurations.Catalog;

public sealed class BookEditionConfiguration : IEntityTypeConfiguration<BookEdition>
{
    public void Configure(EntityTypeBuilder<BookEdition> builder)
    {
        builder.ToTable("BookEditions", "catalog", table =>
        {
            table.HasCheckConstraint("CK_BookEditions_PageCount", "PageCount IS NULL OR PageCount > 0");
            table.HasCheckConstraint("CK_BookEditions_ISBN13_Format", "ISBN13 IS NULL\n                OR (LEN(RTRIM(ISBN13)) = 13 AND RTRIM(ISBN13) NOT LIKE '%[^0-9]%')");
        });

        builder.HasKey(e => e.BookEditionId)
            .HasName("PK_BookEditions");

        builder.Property(e => e.BookEditionId)
            .HasColumnName("BookEditionId")
            .HasColumnType("bigint")
            .IsRequired()
            .UseIdentityColumn(1, 1);

        builder.Property(e => e.BookWorkId)
            .HasColumnName("BookWorkId")
            .HasColumnType("bigint")
            .IsRequired();

        builder.Property(e => e.PublisherId)
            .HasColumnName("PublisherId")
            .HasColumnType("bigint")
            .IsRequired(false);

        builder.Property(e => e.EditionNumber)
            .HasColumnName("EditionNumber")
            .HasColumnType("nvarchar(50)")
            .IsRequired(false)
            .HasMaxLength(50)
            .IsUnicode(true);

        builder.Property(e => e.ISBN13)
            .HasColumnName("ISBN13")
            .HasColumnType("char(13)")
            .IsRequired(false)
            .HasMaxLength(13)
            .IsUnicode(false)
            .IsFixedLength();

        builder.Property(e => e.PublicationYear)
            .HasColumnName("PublicationYear")
            .HasColumnType("smallint")
            .IsRequired(false);

        builder.Property(e => e.LanguageCode)
            .HasColumnName("LanguageCode")
            .HasColumnType("nvarchar(10)")
            .IsRequired(false)
            .HasMaxLength(10)
            .IsUnicode(true);

        builder.Property(e => e.PageCount)
            .HasColumnName("PageCount")
            .HasColumnType("int")
            .IsRequired(false);

        builder.Property(e => e.CoverFileId)
            .HasColumnName("CoverFileId")
            .HasColumnType("bigint")
            .IsRequired(false);


        builder.HasOne(e => e.BookWork)
            .WithMany(p => p.BookEditions)
            .HasForeignKey(e => e.BookWorkId)
            .HasPrincipalKey(p => p.BookWorkId)
            .HasConstraintName("FK_BookEditions_Work")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);

        builder.HasOne(e => e.Publisher)
            .WithMany(p => p.BookEditions)
            .HasForeignKey(e => e.PublisherId)
            .HasPrincipalKey(p => p.PublisherId)
            .HasConstraintName("FK_BookEditions_Publisher")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(false);

        builder.HasOne(e => e.CoverFile)
            .WithMany(p => p.BookEditions)
            .HasForeignKey(e => e.CoverFileId)
            .HasPrincipalKey(p => p.FileAssetId)
            .HasConstraintName("FK_BookEditions_CoverFile")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(false);

        builder.HasIndex(e => e.ISBN13)
            .IsUnique()
            .HasFilter("ISBN13 IS NOT NULL")
            .HasDatabaseName("UX_BookEditions_ISBN13");
    }
}
