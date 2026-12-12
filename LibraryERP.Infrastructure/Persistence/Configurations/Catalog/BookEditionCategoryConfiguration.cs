using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LibraryERP.Domain.Entities.Catalog;

namespace LibraryERP.Infrastructure.Persistence.Configurations.Catalog;

public sealed class BookEditionCategoryConfiguration : IEntityTypeConfiguration<BookEditionCategory>
{
    public void Configure(EntityTypeBuilder<BookEditionCategory> builder)
    {
        builder.ToTable("BookEditionCategories", "catalog");

        builder.HasKey(e => new { e.BookEditionId, e.CategoryId })
            .HasName("PK_BookEditionCategories");

        builder.Property(e => e.BookEditionId)
            .HasColumnName("BookEditionId")
            .HasColumnType("bigint")
            .IsRequired()
            .ValueGeneratedNever();

        builder.Property(e => e.CategoryId)
            .HasColumnName("CategoryId")
            .HasColumnType("bigint")
            .IsRequired()
            .ValueGeneratedNever();


        builder.HasOne(e => e.BookEdition)
            .WithMany(p => p.BookEditionCategories)
            .HasForeignKey(e => e.BookEditionId)
            .HasPrincipalKey(p => p.BookEditionId)
            .HasConstraintName("FK_BookEditionCategories_Edition")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);

        builder.HasOne(e => e.Category)
            .WithMany(p => p.BookEditionCategories)
            .HasForeignKey(e => e.CategoryId)
            .HasPrincipalKey(p => p.CategoryId)
            .HasConstraintName("FK_BookEditionCategories_Category")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);
    }
}
