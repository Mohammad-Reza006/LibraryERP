using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LibraryERP.Domain.Entities.Circulation;

namespace LibraryERP.Infrastructure.Persistence.Configurations.Circulation;

public sealed class BookReservationConfiguration : IEntityTypeConfiguration<BookReservation>
{
    public void Configure(EntityTypeBuilder<BookReservation> builder)
    {
        builder.ToTable("BookReservations", "circulation", table =>
        {
            table.HasCheckConstraint("CK_BookReservations_QueuePosition_Positive", "QueuePosition IS NULL OR QueuePosition > 0");
            table.HasCheckConstraint("CK_BookReservations_ExpiryAfterRequest", "ExpiresAtUtc IS NULL OR ExpiresAtUtc > RequestedAtUtc");
            table.HasCheckConstraint("CK_Code_BookReservations_Status", "Status IN (1, 2, 3, 4, 5)");
        });

        builder.HasKey(e => e.BookReservationId)
            .HasName("PK_BookReservations");

        builder.Property(e => e.BookReservationId)
            .HasColumnName("BookReservationId")
            .HasColumnType("bigint")
            .IsRequired()
            .UseIdentityColumn(1, 1);

        builder.Property(e => e.TenantId)
            .HasColumnName("TenantId")
            .HasColumnType("uniqueidentifier")
            .IsRequired();

        builder.Property(e => e.CustomerProfileId)
            .HasColumnName("CustomerProfileId")
            .HasColumnType("bigint")
            .IsRequired();

        builder.Property(e => e.BookEditionId)
            .HasColumnName("BookEditionId")
            .HasColumnType("bigint")
            .IsRequired();

        builder.Property(e => e.PickupBranchId)
            .HasColumnName("PickupBranchId")
            .HasColumnType("uniqueidentifier")
            .IsRequired();

        builder.Property(e => e.QueuePosition)
            .HasColumnName("QueuePosition")
            .HasColumnType("int")
            .IsRequired(false);

        builder.Property(e => e.Status)
            .HasColumnName("Status")
            .HasColumnType("tinyint")
            .IsRequired()
            .HasConversion<byte>();

        builder.Property(e => e.RequestedAtUtc)
            .HasColumnName("RequestedAtUtc")
            .HasColumnType("datetime2(3)")
            .IsRequired()
            .HasPrecision(3)
            .HasDefaultValueSql("SYSUTCDATETIME()");

        builder.Property(e => e.ExpiresAtUtc)
            .HasColumnName("ExpiresAtUtc")
            .HasColumnType("datetime2(3)")
            .IsRequired(false)
            .HasPrecision(3);


        builder.HasOne(e => e.CustomerProfile)
            .WithMany(p => p.BookReservations)
            .HasForeignKey(e => new { e.TenantId, e.CustomerProfileId })
            .HasPrincipalKey(p => new { p.TenantId, p.CustomerProfileId })
            .HasConstraintName("FK_BookReservations_Customer")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);

        builder.HasOne(e => e.BookEdition)
            .WithMany(p => p.BookReservations)
            .HasForeignKey(e => e.BookEditionId)
            .HasPrincipalKey(p => p.BookEditionId)
            .HasConstraintName("FK_BookReservations_Edition")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);

        builder.HasOne(e => e.PickupBranch)
            .WithMany(p => p.BookReservations)
            .HasForeignKey(e => new { e.TenantId, e.PickupBranchId })
            .HasPrincipalKey(p => new { p.TenantId, p.BranchId })
            .HasConstraintName("FK_BookReservations_Branch")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);
    }
}
