using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LibraryERP.Domain.Entities.Finance;

namespace LibraryERP.Infrastructure.Persistence.Configurations.Finance;

public sealed class PaymentAttemptConfiguration : IEntityTypeConfiguration<PaymentAttempt>
{
    public void Configure(EntityTypeBuilder<PaymentAttempt> builder)
    {
        builder.ToTable("PaymentAttempts", "finance", table =>
        {
            table.HasCheckConstraint("CK_PaymentAttempts_Number_Positive", "AttemptNumber > 0");
            table.HasCheckConstraint("CK_PaymentAttempts_ResponseAfterRequest", "RespondedAtUtc IS NULL OR RespondedAtUtc >= RequestedAtUtc");
            table.HasCheckConstraint("CK_Code_PaymentAttempts_Status", "Status IN (1, 2, 3, 4, 5)");
        });

        builder.HasKey(e => e.PaymentAttemptId)
            .HasName("PK_PaymentAttempts");

        builder.Property(e => e.PaymentAttemptId)
            .HasColumnName("PaymentAttemptId")
            .HasColumnType("bigint")
            .IsRequired()
            .UseIdentityColumn(1, 1);

        builder.Property(e => e.PaymentId)
            .HasColumnName("PaymentId")
            .HasColumnType("bigint")
            .IsRequired();

        builder.Property(e => e.AttemptNumber)
            .HasColumnName("AttemptNumber")
            .HasColumnType("smallint")
            .IsRequired();

        builder.Property(e => e.ProviderCode)
            .HasColumnName("ProviderCode")
            .HasColumnType("nvarchar(80)")
            .IsRequired(false)
            .HasMaxLength(80)
            .IsUnicode(true);

        builder.Property(e => e.ProviderReference)
            .HasColumnName("ProviderReference")
            .HasColumnType("nvarchar(200)")
            .IsRequired(false)
            .HasMaxLength(200)
            .IsUnicode(true);

        builder.Property(e => e.Status)
            .HasColumnName("Status")
            .HasColumnType("tinyint")
            .IsRequired()
            .HasConversion<byte>();

        builder.Property(e => e.RequestedAtUtc)
            .HasColumnName("RequestedAtUtc")
            .HasColumnType("datetime2(3)")
            .IsRequired()
            .HasPrecision(3);

        builder.Property(e => e.RespondedAtUtc)
            .HasColumnName("RespondedAtUtc")
            .HasColumnType("datetime2(3)")
            .IsRequired(false)
            .HasPrecision(3);

        builder.Property(e => e.ResponseCode)
            .HasColumnName("ResponseCode")
            .HasColumnType("nvarchar(100)")
            .IsRequired(false)
            .HasMaxLength(100)
            .IsUnicode(true);

        builder.Property(e => e.ResponseMessage)
            .HasColumnName("ResponseMessage")
            .HasColumnType("nvarchar(1000)")
            .IsRequired(false)
            .HasMaxLength(1000)
            .IsUnicode(true);


        builder.HasOne(e => e.Payment)
            .WithMany(p => p.PaymentAttempts)
            .HasForeignKey(e => e.PaymentId)
            .HasPrincipalKey(p => p.PaymentId)
            .HasConstraintName("FK_PaymentAttempts_Payment")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);

        builder.HasIndex(e => new { e.PaymentId, e.AttemptNumber })
            .IsUnique()
            .HasDatabaseName("UQ_PaymentAttempts");
    }
}
