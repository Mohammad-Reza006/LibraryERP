using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LibraryERP.Domain.Entities.Messaging;

namespace LibraryERP.Infrastructure.Persistence.Configurations.Messaging;

public sealed class ConversationConfiguration : IEntityTypeConfiguration<Conversation>
{
    public void Configure(EntityTypeBuilder<Conversation> builder)
    {
        builder.ToTable("Conversations", "messaging", table =>
        {
            table.HasCheckConstraint("CK_Code_Conversations_ConversationType", "ConversationType IN (1, 2, 3)");
        });

        builder.HasKey(e => e.ConversationId)
            .HasName("PK_Conversations");

        builder.HasAlternateKey(e => new { e.TenantId, e.ConversationId })
            .HasName("UQ_Conversations_Tenant_Id");

        builder.Property(e => e.ConversationId)
            .HasColumnName("ConversationId")
            .HasColumnType("bigint")
            .IsRequired()
            .UseIdentityColumn(1, 1);

        builder.Property(e => e.TenantId)
            .HasColumnName("TenantId")
            .HasColumnType("uniqueidentifier")
            .IsRequired();

        builder.Property(e => e.BranchId)
            .HasColumnName("BranchId")
            .HasColumnType("uniqueidentifier")
            .IsRequired(false);

        builder.Property(e => e.ConversationType)
            .HasColumnName("ConversationType")
            .HasColumnType("tinyint")
            .IsRequired()
            .HasConversion<byte>();

        builder.Property(e => e.Subject)
            .HasColumnName("Subject")
            .HasColumnType("nvarchar(200)")
            .IsRequired(false)
            .HasMaxLength(200)
            .IsUnicode(true);

        builder.Property(e => e.CreatedByUserId)
            .HasColumnName("CreatedByUserId")
            .HasColumnType("uniqueidentifier")
            .IsRequired();

        builder.Property(e => e.CreatedAtUtc)
            .HasColumnName("CreatedAtUtc")
            .HasColumnType("datetime2(3)")
            .IsRequired()
            .HasPrecision(3)
            .HasDefaultValueSql("SYSUTCDATETIME()");

        builder.Property(e => e.IsClosed)
            .HasColumnName("IsClosed")
            .HasColumnType("bit")
            .IsRequired()
            .HasDefaultValueSql("0");


        builder.HasOne(e => e.Tenant)
            .WithMany(p => p.Conversations)
            .HasForeignKey(e => e.TenantId)
            .HasPrincipalKey(p => p.TenantId)
            .HasConstraintName("FK_Conversations_Tenant")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);

        builder.HasOne(e => e.Branch)
            .WithMany(p => p.Conversations)
            .HasForeignKey(e => new { e.TenantId, e.BranchId })
            .HasPrincipalKey(p => new { p.TenantId, p.BranchId })
            .HasConstraintName("FK_Conversations_Branch")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(false);

        builder.HasOne(e => e.CreatorTenantAccess)
            .WithMany(p => p.Conversations)
            .HasForeignKey(e => new { e.CreatedByUserId, e.TenantId })
            .HasPrincipalKey(p => new { p.UserId, p.TenantId })
            .HasConstraintName("FK_Conversations_CreatorTenantAccess")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);
    }
}
