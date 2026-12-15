using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LibraryERP.Domain.Entities.Catalog;

namespace LibraryERP.Infrastructure.Persistence.Configurations.Catalog;

public sealed class PublisherConfiguration : IEntityTypeConfiguration<Publisher>
{
    public void Configure(EntityTypeBuilder<Publisher> builder)
    {
        builder.ToTable("Publishers", "catalog");

        builder.HasKey(e => e.PublisherId)
            .HasName("PK_Publishers");

        builder.Property(e => e.PublisherId)
            .HasColumnName("PublisherId")
            .HasColumnType("bigint")
            .IsRequired()
            .UseIdentityColumn(1, 1);

        builder.Property(e => e.Name)
            .HasColumnName("Name")
            .HasColumnType("nvarchar(200)")
            .IsRequired()
            .HasMaxLength(200)
            .IsUnicode(true);

        builder.Property(e => e.CountryCode)
            .HasColumnName("CountryCode")
            .HasColumnType("char(2)")
            .IsRequired(false)
            .HasMaxLength(2)
            .IsUnicode(false)
            .IsFixedLength();


        builder.HasIndex(e => e.Name)
            .IsUnique()
            .HasDatabaseName("UQ_Publishers_Name");
    }
}
