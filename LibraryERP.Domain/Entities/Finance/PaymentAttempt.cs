using LibraryERP.Domain.Common.Interfaces;
using LibraryERP.Domain.Enums.Finance;

namespace LibraryERP.Domain.Entities.Finance;

/// <summary>Domain entity mapped to SQL Server table [finance].[PaymentAttempts].</summary>
public class PaymentAttempt
{
    /// <summary>SQL primary key: PaymentAttemptId.</summary>
    /// <summary>SQL: bigint NOT NULL; identity.</summary>
    public long PaymentAttemptId { get; set; }
    /// <summary>SQL: bigint NOT NULL.</summary>
    public long PaymentId { get; set; }
    /// <summary>SQL: smallint NOT NULL.</summary>
    public short AttemptNumber { get; set; }
    /// <summary>SQL: nvarchar(80) NULL.</summary>
    public string? ProviderCode { get; set; }
    /// <summary>SQL: nvarchar(200) NULL.</summary>
    public string? ProviderReference { get; set; }
    /// <summary>SQL: tinyint NOT NULL.</summary>
    public PaymentAttemptStatus Status { get; set; }
    /// <summary>SQL: datetime2(3) NOT NULL.</summary>
    public DateTime RequestedAtUtc { get; set; }
    /// <summary>SQL: datetime2(3) NULL.</summary>
    public DateTime? RespondedAtUtc { get; set; }
    /// <summary>SQL: nvarchar(100) NULL.</summary>
    public string? ResponseCode { get; set; }
    /// <summary>SQL: nvarchar(1000) NULL.</summary>
    public string? ResponseMessage { get; set; }

    // Navigation properties are CLR-only; map every relationship explicitly in Infrastructure.
    /// <summary>Principal navigation for FK_PaymentAttempts_Payment.</summary>
    public global::LibraryERP.Domain.Entities.Finance.Payment Payment { get; set; } = null!;
}
