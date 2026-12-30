using LibraryERP.Domain.Entities.Catalog;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraryERP.Infrastructure.Persistence.Configurations;

public class CatalogConfigurations : IEntityTypeConfiguration<Author>,
    IEntityTypeConfiguration<Publisher>,
    IEntityTypeConfiguration<Category>,
    IEntityTypeConfiguration<BookWork>,
    IEntityTypeConfiguration<BookEdition>,
    IEntityTypeConfiguration<BookCopy>
{
    public void Configure(EntityTypeBuilder<Author> b)
    {
        b.ToTable("Authors", "catalog");
        b.HasKey(x => x.Id);
        b.Property(x => x.FullName).IsRequired().HasMaxLength(200);
        b.Property(x => x.Bio).HasMaxLength(1000);
        b.Property(x => x.CreatedAtUtc).HasDefaultValueSql("SYSUTCDATETIME()");
        b.Property(x => x.RowVersion).IsRowVersion();
    }

    public void Configure(EntityTypeBuilder<Publisher> b)
    {
        b.ToTable("Publishers", "catalog");
        b.HasKey(x => x.Id);
        b.Property(x => x.Name).IsRequired().HasMaxLength(200);
        b.Property(x => x.Country).HasMaxLength(100);
        b.Property(x => x.CreatedAtUtc).HasDefaultValueSql("SYSUTCDATETIME()");
        b.Property(x => x.RowVersion).IsRowVersion();
    }

    public void Configure(EntityTypeBuilder<Category> b)
    {
        b.ToTable("Categories", "catalog");
        b.HasKey(x => x.Id);
        b.Property(x => x.Name).IsRequired().HasMaxLength(100);
        b.HasIndex(x => x.Name).IsUnique();
        b.Property(x => x.CreatedAtUtc).HasDefaultValueSql("SYSUTCDATETIME()");
        b.Property(x => x.RowVersion).IsRowVersion();
        b.HasOne(x => x.Parent).WithMany(x => x.Children).HasForeignKey(x => x.ParentId).OnDelete(DeleteBehavior.Restrict);
    }

    public void Configure(EntityTypeBuilder<BookWork> b)
    {
        b.ToTable("BookWorks", "catalog");
        b.HasKey(x => x.Id);
        b.Property(x => x.Title).IsRequired().HasMaxLength(300);
        b.Property(x => x.Subtitle).HasMaxLength(300);
        b.Property(x => x.Description).HasMaxLength(2000);
        b.Property(x => x.CreatedAtUtc).HasDefaultValueSql("SYSUTCDATETIME()");
        b.Property(x => x.RowVersion).IsRowVersion();
        b.HasOne(x => x.Author).WithMany(x => x.Works).HasForeignKey(x => x.AuthorId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Category).WithMany(x => x.Works).HasForeignKey(x => x.CategoryId).OnDelete(DeleteBehavior.Restrict);
    }

    public void Configure(EntityTypeBuilder<BookEdition> b)
    {
        b.ToTable("BookEditions", "catalog");
        b.HasKey(x => x.Id);
        b.Property(x => x.Isbn).IsRequired().HasMaxLength(20);
        b.Property(x => x.Format).HasMaxLength(50);
        b.Property(x => x.Language).HasMaxLength(50);
        b.HasIndex(x => x.Isbn).IsUnique();
        b.Property(x => x.CreatedAtUtc).HasDefaultValueSql("SYSUTCDATETIME()");
        b.Property(x => x.RowVersion).IsRowVersion();
        b.HasOne(x => x.Work).WithMany(x => x.Editions).HasForeignKey(x => x.WorkId).OnDelete(DeleteBehavior.Cascade);
        b.HasOne(x => x.Publisher).WithMany(x => x.Editions).HasForeignKey(x => x.PublisherId).OnDelete(DeleteBehavior.Restrict);
    }

    public void Configure(EntityTypeBuilder<BookCopy> b)
    {
        b.ToTable("BookCopies", "catalog");
        b.HasKey(x => x.Id);
        b.Property(x => x.Barcode).IsRequired().HasMaxLength(50);
        b.Property(x => x.Location).HasMaxLength(100);
        b.Property(x => x.Condition).HasMaxLength(100);
        b.HasIndex(x => x.Barcode).IsUnique();
        b.Property(x => x.AddedAtUtc).HasDefaultValueSql("SYSUTCDATETIME()");
        b.Property(x => x.RowVersion).IsRowVersion();
        b.HasOne(x => x.Edition).WithMany(x => x.Copies).HasForeignKey(x => x.EditionId).OnDelete(DeleteBehavior.Cascade);
    }
}