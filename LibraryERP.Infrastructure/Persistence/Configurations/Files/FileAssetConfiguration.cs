using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LibraryERP.Domain.Entities.Files;

namespace LibraryERP.Infrastructure.Persistence.Configurations.Files;

public sealed class FileAssetConfiguration : IEntityTypeConfiguration<FileAsset>
{
    public void Configure(EntityTypeBuilder<FileAsset> builder)
    {
        builder.ToTable("FileAssets", "files", table =>
        {
            table.HasCheckConstraint("CK_FileAssets_Size", "SizeBytes >= 0");
            table.HasCheckConstraint("CK_FileAssets_RequiredMetadata", "LEN(LTRIM(RTRIM(StorageProvider))) > 0\n                AND LEN(LTRIM(RTRIM(StorageKey))) > 0\n                AND LEN(LTRIM(RTRIM(OriginalFileName))) > 0\n                AND LEN(LTRIM(RTRIM(ContentType))) > 0");
            table.HasCheckConstraint("CK_FileAssets_Sha256_Format", "Sha256Hash IS NULL\n                OR (LEN(RTRIM(Sha256Hash)) = 64 AND Sha256Hash NOT LIKE ''%[^0-9A-Fa-f]%'')");
            table.HasCheckConstraint("CK_Code_FileAssets_Classification", "Classification IN (1, 2, 3, 4)");
        });

        builder.HasKey(e => e.FileAssetId)
            .HasName("PK_FileAssets");

        builder.Property(e => e.FileAssetId)
            .HasColumnName("FileAssetId")
            .HasColumnType("bigint")
            .IsRequired()
            .UseIdentityColumn(1, 1);

        builder.Property(e => e.TenantId)
            .HasColumnName("TenantId")
            .HasColumnType("uniqueidentifier")
            .IsRequired(false);

        builder.Property(e => e.StorageProvider)
            .HasColumnName("StorageProvider")
            .HasColumnType("nvarchar(50)")
            .IsRequired()
            .HasMaxLength(50)
            .IsUnicode(true);

        builder.Property(e => e.StorageKey)
            .HasColumnName("StorageKey")
            .HasColumnType("nvarchar(1000)")
            .IsRequired()
            .HasMaxLength(1000)
            .IsUnicode(true);

        builder.Property(e => e.OriginalFileName)
            .HasColumnName("OriginalFileName")
            .HasColumnType("nvarchar(255)")
            .IsRequired()
            .HasMaxLength(255)
            .IsUnicode(true);

        builder.Property(e => e.ContentType)
            .HasColumnName("ContentType")
            .HasColumnType("nvarchar(150)")
            .IsRequired()
            .HasMaxLength(150)
            .IsUnicode(true);

        builder.Property(e => e.SizeBytes)
            .HasColumnName("SizeBytes")
            .HasColumnType("bigint")
            .IsRequired();

        builder.Property(e => e.Sha256Hash)
            .HasColumnName("Sha256Hash")
            .HasColumnType("char(64)")
            .IsRequired(false)
            .HasMaxLength(64)
            .IsUnicode(false)
            .IsFixedLength();

        builder.Property(e => e.Classification)
            .HasColumnName("Classification")
            .HasColumnType("tinyint")
            .IsRequired()
            .HasConversion<byte>();

        builder.Property(e => e.UploadedByUserId)
            .HasColumnName("UploadedByUserId")
            .HasColumnType("uniqueidentifier")
            .IsRequired(false);

        builder.Property(e => e.CreatedAtUtc)
            .HasColumnName("CreatedAtUtc")
            .HasColumnType("datetime2(3)")
            .IsRequired()
            .HasPrecision(3)
            .HasDefaultValueSql("SYSUTCDATETIME()");

        builder.Property(e => e.IsDeleted)
            .HasColumnName("IsDeleted")
            .HasColumnType("bit")
            .IsRequired()
            .HasDefaultValueSql("0");


        builder.HasOne(e => e.Tenant)
            .WithMany(p => p.FileAssets)
            .HasForeignKey(e => e.TenantId)
            .HasPrincipalKey(p => p.TenantId)
            .HasConstraintName("FK_FileAssets_Tenant")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(false);

        builder.HasOne(e => e.UploadedByUser)
            .WithMany(p => p.FileAssets)
            .HasForeignKey(e => e.UploadedByUserId)
            .HasPrincipalKey(p => p.UserId)
            .HasConstraintName("FK_FileAssets_Uploader")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(false);

        builder.HasOne(e => e.UploaderTenantAccess)
            .WithMany(p => p.FileAssets)
            .HasForeignKey(e => new { e.UploadedByUserId, e.TenantId })
            .HasPrincipalKey(p => new { p.UserId, p.TenantId })
            .HasConstraintName("FK_FileAssets_UploaderTenantAccess")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(false);

        builder.HasIndex(e => new { e.TenantId, e.FileAssetId })
            .IsUnique()
            .HasFilter(null)
            .HasDatabaseName("UQ_FileAssets_Tenant_Id");
    }
}
