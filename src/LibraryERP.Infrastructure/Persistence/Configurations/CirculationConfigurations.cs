using LibraryERP.Domain.Entities.Circulation;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraryERP.Infrastructure.Persistence.Configurations;

public class CirculationConfigurations : IEntityTypeConfiguration<Member>,
    IEntityTypeConfiguration<BorrowingRule>,
    IEntityTypeConfiguration<Loan>,
    IEntityTypeConfiguration<Reservation>,
    IEntityTypeConfiguration<Fine>
{
    public void Configure(EntityTypeBuilder<Member> b)
    {
        b.ToTable("Members", "circulation");
        b.HasKey(x => x.Id);
        b.Property(x => x.FullName).IsRequired().HasMaxLength(200);
        b.Property(x => x.Email).IsRequired().HasMaxLength(200);
        b.Property(x => x.Phone).HasMaxLength(50);
        b.Property(x => x.MembershipNumber).IsRequired().HasMaxLength(50);
        b.HasIndex(x => x.MembershipNumber).IsUnique();
        b.HasIndex(x => x.Email).IsUnique();
        b.Property(x => x.JoinedAtUtc).HasDefaultValueSql("SYSUTCDATETIME()");
        b.Property(x => x.RowVersion).IsRowVersion();
    }

    public void Configure(EntityTypeBuilder<BorrowingRule> b)
    {
        b.ToTable("BorrowingRules", "circulation");
        b.HasKey(x => x.Id);
        b.Property(x => x.Name).IsRequired().HasMaxLength(100);
        b.Property(x => x.DailyFineRate).HasPrecision(18, 2);
        b.Property(x => x.CreatedAtUtc).HasDefaultValueSql("SYSUTCDATETIME()");
        b.Property(x => x.RowVersion).IsRowVersion();
    }

    public void Configure(EntityTypeBuilder<Loan> b)
    {
        b.ToTable("Loans", "circulation");
        b.HasKey(x => x.Id);
        b.Property(x => x.BorrowedAtUtc).HasDefaultValueSql("SYSUTCDATETIME()");
        b.Property(x => x.RowVersion).IsRowVersion();
        b.HasOne(x => x.Copy).WithMany(x => x.Loans).HasForeignKey(x => x.CopyId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Member).WithMany(x => x.Loans).HasForeignKey(x => x.MemberId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => new { x.MemberId, x.Status });
        b.HasIndex(x => new { x.CopyId, x.Status });
    }

    public void Configure(EntityTypeBuilder<Reservation> b)
    {
        b.ToTable("Reservations", "circulation");
        b.HasKey(x => x.Id);
        b.Property(x => x.ReservedAtUtc).HasDefaultValueSql("SYSUTCDATETIME()");
        b.Property(x => x.RowVersion).IsRowVersion();
        b.HasOne(x => x.Work).WithMany(x => x.Reservations).HasForeignKey(x => x.WorkId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Edition).WithMany(x => x.Reservations).HasForeignKey(x => x.EditionId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Member).WithMany(x => x.Reservations).HasForeignKey(x => x.MemberId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => new { x.WorkId, x.Status, x.QueuePosition });
    }

    public void Configure(EntityTypeBuilder<Fine> b)
    {
        b.ToTable("Fines", "circulation");
        b.HasKey(x => x.Id);
        b.Property(x => x.Amount).HasPrecision(18, 2);
        b.Property(x => x.Reason).HasMaxLength(300);
        b.Property(x => x.IssuedAtUtc).HasDefaultValueSql("SYSUTCDATETIME()");
        b.Property(x => x.RowVersion).IsRowVersion();
        b.HasOne(x => x.Loan).WithMany(x => x.Fines).HasForeignKey(x => x.LoanId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Member).WithMany(x => x.Fines).HasForeignKey(x => x.MemberId).OnDelete(DeleteBehavior.Restrict);
        b.HasIndex(x => new { x.MemberId, x.Status });
    }
}