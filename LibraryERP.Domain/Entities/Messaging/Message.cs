using LibraryERP.Domain.Common.Interfaces;
using LibraryERP.Domain.Enums.Messaging;

namespace LibraryERP.Domain.Entities.Messaging;

/// <summary>Domain entity mapped to SQL Server table [messaging].[Messages].</summary>
public class Message
{
    /// <summary>SQL primary key: MessageId.</summary>
    /// <summary>SQL: bigint NOT NULL; identity.</summary>
    public long MessageId { get; set; }
    /// <summary>SQL: bigint NOT NULL.</summary>
    public long ConversationId { get; set; }
    /// <summary>SQL: uniqueidentifier NOT NULL.</summary>
    public Guid SenderUserId { get; set; }
    /// <summary>SQL: tinyint NOT NULL.</summary>
    public MessageType MessageType { get; set; }
    /// <summary>SQL: nvarchar(max) NULL.</summary>
    public string? Body { get; set; }
    /// <summary>SQL: datetime2(3) NOT NULL.</summary>
    public DateTime SentAtUtc { get; set; }
    /// <summary>SQL: datetime2(3) NULL.</summary>
    public DateTime? EditedAtUtc { get; set; }
    /// <summary>SQL: datetime2(3) NULL.</summary>
    public DateTime? DeletedAtUtc { get; set; }

    // Navigation properties are CLR-only; map every relationship explicitly in Infrastructure.
    /// <summary>Principal navigation for FK_Messages_ConversationParticipant.</summary>
    public global::LibraryERP.Domain.Entities.Messaging.ConversationParticipant SenderParticipant { get; set; } = null!;
}
