using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LibraryERP.Domain.Entities.Catalog;

namespace LibraryERP.Infrastructure.Persistence.Configurations.Catalog;

public sealed class AuthorConfiguration : IEntityTypeConfiguration<Author>
{
    public void Configure(EntityTypeBuilder<Author> builder)
    {
        builder.ToTable("Authors", "catalog");

        builder.HasKey(e => e.AuthorId)
            .HasName("PK_Authors");

        builder.Property(e => e.AuthorId)
            .HasColumnName("AuthorId")
            .HasColumnType("bigint")
            .IsRequired()
            .UseIdentityColumn(1, 1);

        builder.Property(e => e.DisplayName)
            .HasColumnName("DisplayName")
            .HasColumnType("nvarchar(200)")
            .IsRequired()
            .HasMaxLength(200)
            .IsUnicode(true);

    }
}
