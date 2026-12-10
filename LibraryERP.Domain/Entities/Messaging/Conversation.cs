using LibraryERP.Domain.Common.Interfaces;
using LibraryERP.Domain.Enums.Messaging;

namespace LibraryERP.Domain.Entities.Messaging;

/// <summary>Domain entity mapped to SQL Server table [messaging].[Conversations].</summary>
public class Conversation : ITenantOwned
{
    /// <summary>SQL primary key: ConversationId.</summary>
    /// <summary>SQL: bigint NOT NULL; identity.</summary>
    public long ConversationId { get; set; }
    /// <summary>SQL: uniqueidentifier NOT NULL.</summary>
    public Guid TenantId { get; set; }
    /// <summary>SQL: uniqueidentifier NULL.</summary>
    public Guid? BranchId { get; set; }
    /// <summary>SQL: tinyint NOT NULL.</summary>
    public ConversationType ConversationType { get; set; }
    /// <summary>SQL: nvarchar(200) NULL.</summary>
    public string? Subject { get; set; }
    /// <summary>SQL: uniqueidentifier NOT NULL.</summary>
    public Guid CreatedByUserId { get; set; }
    /// <summary>SQL: datetime2(3) NOT NULL.</summary>
    public DateTime CreatedAtUtc { get; set; }
    /// <summary>SQL: bit NOT NULL.</summary>
    public bool IsClosed { get; set; }

    // Navigation properties are CLR-only; map every relationship explicitly in Infrastructure.
    /// <summary>Principal navigation for FK_Conversations_Tenant.</summary>
    public global::LibraryERP.Domain.Entities.Platform.Tenant Tenant { get; set; } = null!;
    /// <summary>Principal navigation for FK_Conversations_Branch.</summary>
    public global::LibraryERP.Domain.Entities.Organization.Branch? Branch { get; set; }
    /// <summary>Principal navigation for FK_Conversations_CreatorTenantAccess.</summary>
    public global::LibraryERP.Domain.Entities.Security.UserTenantAccess CreatorTenantAccess { get; set; } = null!;
    /// <summary>Collection navigation for FK_ConversationParticipants_ConversationTenant.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Messaging.ConversationParticipant> ConversationParticipants { get; set; } = new List<global::LibraryERP.Domain.Entities.Messaging.ConversationParticipant>();
}
