using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LibraryERP.Domain.Entities.Catalog;

namespace LibraryERP.Infrastructure.Persistence.Configurations.Catalog;

public sealed class BookWorkConfiguration : IEntityTypeConfiguration<BookWork>
{
    public void Configure(EntityTypeBuilder<BookWork> builder)
    {
        builder.ToTable("BookWorks", "catalog");

        builder.HasKey(e => e.BookWorkId)
            .HasName("PK_BookWorks");

        builder.Property(e => e.BookWorkId)
            .HasColumnName("BookWorkId")
            .HasColumnType("bigint")
            .IsRequired()
            .UseIdentityColumn(1, 1);

        builder.Property(e => e.Title)
            .HasColumnName("Title")
            .HasColumnType("nvarchar(500)")
            .IsRequired()
            .HasMaxLength(500)
            .IsUnicode(true);

        builder.Property(e => e.Subtitle)
            .HasColumnName("Subtitle")
            .HasColumnType("nvarchar(500)")
            .IsRequired(false)
            .HasMaxLength(500)
            .IsUnicode(true);

        builder.Property(e => e.Description)
            .HasColumnName("Description")
            .HasColumnType("nvarchar(max)")
            .IsRequired(false)
            .IsUnicode(true);

        builder.Property(e => e.OriginalLanguageCode)
            .HasColumnName("OriginalLanguageCode")
            .HasColumnType("nvarchar(10)")
            .IsRequired(false)
            .HasMaxLength(10)
            .IsUnicode(true);

        builder.Property(e => e.CreatedAtUtc)
            .HasColumnName("CreatedAtUtc")
            .HasColumnType("datetime2(3)")
            .IsRequired()
            .HasPrecision(3)
            .HasDefaultValueSql("SYSUTCDATETIME()");

    }
}
