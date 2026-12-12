using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LibraryERP.Domain.Entities.Catalog;

namespace LibraryERP.Infrastructure.Persistence.Configurations.Catalog;

public sealed class BookWorkAuthorConfiguration : IEntityTypeConfiguration<BookWorkAuthor>
{
    public void Configure(EntityTypeBuilder<BookWorkAuthor> builder)
    {
        builder.ToTable("BookWorkAuthors", "catalog", table =>
        {
            table.HasCheckConstraint("CK_BookWorkAuthors_AuthorOrder", "AuthorOrder > 0");
        });

        builder.HasKey(e => new { e.BookWorkId, e.AuthorId })
            .HasName("PK_BookWorkAuthors");

        builder.Property(e => e.BookWorkId)
            .HasColumnName("BookWorkId")
            .HasColumnType("bigint")
            .IsRequired()
            .ValueGeneratedNever();

        builder.Property(e => e.AuthorId)
            .HasColumnName("AuthorId")
            .HasColumnType("bigint")
            .IsRequired()
            .ValueGeneratedNever();

        builder.Property(e => e.AuthorOrder)
            .HasColumnName("AuthorOrder")
            .HasColumnType("smallint")
            .IsRequired()
            .HasDefaultValueSql("1");


        builder.HasOne(e => e.BookWork)
            .WithMany(p => p.BookWorkAuthors)
            .HasForeignKey(e => e.BookWorkId)
            .HasPrincipalKey(p => p.BookWorkId)
            .HasConstraintName("FK_BookWorkAuthors_Work")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);

        builder.HasOne(e => e.Author)
            .WithMany(p => p.BookWorkAuthors)
            .HasForeignKey(e => e.AuthorId)
            .HasPrincipalKey(p => p.AuthorId)
            .HasConstraintName("FK_BookWorkAuthors_Author")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);

        builder.HasIndex(e => new { e.BookWorkId, e.AuthorOrder })
            .IsUnique()
            .HasDatabaseName("UQ_BookWorkAuthors_Work_Order");
    }
}
