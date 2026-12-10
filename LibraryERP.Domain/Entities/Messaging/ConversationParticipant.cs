using LibraryERP.Domain.Common.Interfaces;

namespace LibraryERP.Domain.Entities.Messaging;

/// <summary>Domain entity mapped to SQL Server table [messaging].[ConversationParticipants].</summary>
public class ConversationParticipant : ITenantOwned
{
    /// <summary>SQL primary key: ConversationParticipantId.</summary>
    /// <summary>SQL: bigint NOT NULL; identity.</summary>
    public long ConversationParticipantId { get; set; }
    /// <summary>SQL: bigint NOT NULL.</summary>
    public long ConversationId { get; set; }
    /// <summary>SQL: uniqueidentifier NOT NULL.</summary>
    public Guid UserId { get; set; }
    /// <summary>SQL: datetime2(3) NOT NULL.</summary>
    public DateTime JoinedAtUtc { get; set; }
    /// <summary>SQL: datetime2(3) NULL.</summary>
    public DateTime? LeftAtUtc { get; set; }
    /// <summary>SQL: datetime2(3) NULL.</summary>
    public DateTime? LastReadAtUtc { get; set; }
    /// <summary>SQL: uniqueidentifier NOT NULL.</summary>
    public Guid TenantId { get; set; }

    // Navigation properties are CLR-only; map every relationship explicitly in Infrastructure.
    /// <summary>Principal navigation for FK_ConversationParticipants_ConversationTenant.</summary>
    public global::LibraryERP.Domain.Entities.Messaging.Conversation Conversation { get; set; } = null!;
    /// <summary>Principal navigation for FK_ConversationParticipants_TenantAccess.</summary>
    public global::LibraryERP.Domain.Entities.Security.UserTenantAccess UserTenantAccess { get; set; } = null!;
    /// <summary>Collection navigation for FK_Messages_ConversationParticipant.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Messaging.Message> Messages { get; set; } = new List<global::LibraryERP.Domain.Entities.Messaging.Message>();
}
