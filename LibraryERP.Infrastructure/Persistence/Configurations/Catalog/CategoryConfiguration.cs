using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LibraryERP.Domain.Entities.Catalog;

namespace LibraryERP.Infrastructure.Persistence.Configurations.Catalog;

public sealed class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.ToTable("Categories", "catalog", table =>
        {
            table.HasCheckConstraint("CK_Categories_NoDirectSelfParent", "ParentCategoryId IS NULL OR ParentCategoryId <> CategoryId");
        });

        builder.HasKey(e => e.CategoryId)
            .HasName("PK_Categories");

        builder.Property(e => e.CategoryId)
            .HasColumnName("CategoryId")
            .HasColumnType("bigint")
            .IsRequired()
            .UseIdentityColumn(1, 1);

        builder.Property(e => e.ParentCategoryId)
            .HasColumnName("ParentCategoryId")
            .HasColumnType("bigint")
            .IsRequired(false);

        builder.Property(e => e.Name)
            .HasColumnName("Name")
            .HasColumnType("nvarchar(150)")
            .IsRequired()
            .HasMaxLength(150)
            .IsUnicode(true);


        builder.HasOne(e => e.ParentCategory)
            .WithMany(p => p.Categories)
            .HasForeignKey(e => e.ParentCategoryId)
            .HasPrincipalKey(p => p.CategoryId)
            .HasConstraintName("FK_Categories_Parent")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(false);
    }
}
