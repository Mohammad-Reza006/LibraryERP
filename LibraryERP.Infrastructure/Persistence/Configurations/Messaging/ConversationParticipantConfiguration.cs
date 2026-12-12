using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LibraryERP.Domain.Entities.Messaging;

namespace LibraryERP.Infrastructure.Persistence.Configurations.Messaging;

public sealed class ConversationParticipantConfiguration : IEntityTypeConfiguration<ConversationParticipant>
{
    public void Configure(EntityTypeBuilder<ConversationParticipant> builder)
    {
        builder.ToTable("ConversationParticipants", "messaging", table =>
        {
            table.HasCheckConstraint("CK_ConversationParticipants_LeftAfterJoin", "LeftAtUtc IS NULL OR LeftAtUtc >= JoinedAtUtc");
            table.HasCheckConstraint("CK_ConversationParticipants_LastReadAfterJoin", "LastReadAtUtc IS NULL OR LastReadAtUtc >= JoinedAtUtc");
        });

        builder.HasKey(e => e.ConversationParticipantId)
            .HasName("PK_ConversationParticipants");

        builder.HasAlternateKey(e => new { e.ConversationId, e.UserId })
            .HasName("UQ_ConversationParticipants");

        builder.Property(e => e.ConversationParticipantId)
            .HasColumnName("ConversationParticipantId")
            .HasColumnType("bigint")
            .IsRequired()
            .UseIdentityColumn(1, 1);

        builder.Property(e => e.ConversationId)
            .HasColumnName("ConversationId")
            .HasColumnType("bigint")
            .IsRequired();

        builder.Property(e => e.UserId)
            .HasColumnName("UserId")
            .HasColumnType("uniqueidentifier")
            .IsRequired();

        builder.Property(e => e.JoinedAtUtc)
            .HasColumnName("JoinedAtUtc")
            .HasColumnType("datetime2(3)")
            .IsRequired()
            .HasPrecision(3)
            .HasDefaultValueSql("SYSUTCDATETIME()");

        builder.Property(e => e.LeftAtUtc)
            .HasColumnName("LeftAtUtc")
            .HasColumnType("datetime2(3)")
            .IsRequired(false)
            .HasPrecision(3);

        builder.Property(e => e.LastReadAtUtc)
            .HasColumnName("LastReadAtUtc")
            .HasColumnType("datetime2(3)")
            .IsRequired(false)
            .HasPrecision(3);

        builder.Property(e => e.TenantId)
            .HasColumnName("TenantId")
            .HasColumnType("uniqueidentifier")
            .IsRequired();


        builder.HasOne(e => e.Conversation)
            .WithMany(p => p.ConversationParticipants)
            .HasForeignKey(e => new { e.TenantId, e.ConversationId })
            .HasPrincipalKey(p => new { p.TenantId, p.ConversationId })
            .HasConstraintName("FK_ConversationParticipants_ConversationTenant")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);

        builder.HasOne(e => e.UserTenantAccess)
            .WithMany(p => p.ConversationParticipants)
            .HasForeignKey(e => new { e.UserId, e.TenantId })
            .HasPrincipalKey(p => new { p.UserId, p.TenantId })
            .HasConstraintName("FK_ConversationParticipants_TenantAccess")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);

        var index_IX_ConversationParticipants_Tenant_User_Conversation = builder.HasIndex(e => new { e.TenantId, e.UserId, e.ConversationId })
            .HasDatabaseName("IX_ConversationParticipants_Tenant_User_Conversation");
        index_IX_ConversationParticipants_Tenant_User_Conversation.IncludeProperties("LeftAtUtc", "LastReadAtUtc");
    }
}
