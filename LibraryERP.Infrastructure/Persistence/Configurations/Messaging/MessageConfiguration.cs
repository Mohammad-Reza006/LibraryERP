using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using LibraryERP.Domain.Entities.Messaging;

namespace LibraryERP.Infrastructure.Persistence.Configurations.Messaging;

public sealed class MessageConfiguration : IEntityTypeConfiguration<Message>
{
    public void Configure(EntityTypeBuilder<Message> builder)
    {
        builder.ToTable("Messages", "messaging", table =>
        {
            table.HasCheckConstraint("CK_Messages_LifecycleChronology", "(EditedAtUtc IS NULL OR EditedAtUtc >= SentAtUtc)\n                AND (DeletedAtUtc IS NULL OR DeletedAtUtc >= SentAtUtc)\n                AND (EditedAtUtc IS NULL OR DeletedAtUtc IS NULL OR EditedAtUtc <= DeletedAtUtc)");
            table.HasCheckConstraint("CK_Code_Messages_MessageType", "MessageType IN (1, 4)");
        });

        builder.HasKey(e => e.MessageId)
            .HasName("PK_Messages");

        builder.Property(e => e.MessageId)
            .HasColumnName("MessageId")
            .HasColumnType("bigint")
            .IsRequired()
            .UseIdentityColumn(1, 1);

        builder.Property(e => e.ConversationId)
            .HasColumnName("ConversationId")
            .HasColumnType("bigint")
            .IsRequired();

        builder.Property(e => e.SenderUserId)
            .HasColumnName("SenderUserId")
            .HasColumnType("uniqueidentifier")
            .IsRequired();

        builder.Property(e => e.MessageType)
            .HasColumnName("MessageType")
            .HasColumnType("tinyint")
            .IsRequired()
            .HasConversion<byte>();

        builder.Property(e => e.Body)
            .HasColumnName("Body")
            .HasColumnType("nvarchar(max)")
            .IsRequired(false)
            .IsUnicode(true);

        builder.Property(e => e.SentAtUtc)
            .HasColumnName("SentAtUtc")
            .HasColumnType("datetime2(3)")
            .IsRequired()
            .HasPrecision(3)
            .HasDefaultValueSql("SYSUTCDATETIME()");

        builder.Property(e => e.EditedAtUtc)
            .HasColumnName("EditedAtUtc")
            .HasColumnType("datetime2(3)")
            .IsRequired(false)
            .HasPrecision(3);

        builder.Property(e => e.DeletedAtUtc)
            .HasColumnName("DeletedAtUtc")
            .HasColumnType("datetime2(3)")
            .IsRequired(false)
            .HasPrecision(3);


        builder.HasOne(e => e.SenderParticipant)
            .WithMany(p => p.Messages)
            .HasForeignKey(e => new { e.ConversationId, e.SenderUserId })
            .HasPrincipalKey(p => new { p.ConversationId, p.UserId })
            .HasConstraintName("FK_Messages_ConversationParticipant")
            .OnDelete(DeleteBehavior.NoAction)
            .IsRequired(true);

        var index_IX_Messages_Conversation_Sent = builder.HasIndex(e => new { e.ConversationId, e.SentAtUtc, e.MessageId })
            .HasDatabaseName("IX_Messages_Conversation_Sent");
        index_IX_Messages_Conversation_Sent.IsDescending(false, true, true);
    }
}
