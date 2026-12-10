using LibraryERP.Domain.Common.Interfaces;
using LibraryERP.Domain.Enums.Finance;

namespace LibraryERP.Domain.Entities.Finance;

/// <summary>Domain entity mapped to SQL Server table [finance].[Refunds].</summary>
public class Refund : ITenantOwned
{
    /// <summary>SQL primary key: RefundId.</summary>
    /// <summary>SQL: bigint NOT NULL; identity.</summary>
    public long RefundId { get; set; }
    /// <summary>SQL: uniqueidentifier NOT NULL.</summary>
    public Guid TenantId { get; set; }
    /// <summary>SQL: bigint NOT NULL.</summary>
    public long PaymentId { get; set; }
    /// <summary>SQL: decimal(19,4) NOT NULL.</summary>
    public decimal Amount { get; set; }
    /// <summary>SQL: char(3) NOT NULL.</summary>
    public string CurrencyCode { get; set; } = null!;
    /// <summary>SQL: nvarchar(500) NULL.</summary>
    public string? Reason { get; set; }
    /// <summary>SQL: tinyint NOT NULL.</summary>
    public RefundStatus Status { get; set; }
    /// <summary>SQL: datetime2(3) NOT NULL.</summary>
    public DateTime RequestedAtUtc { get; set; }
    /// <summary>SQL: datetime2(3) NULL.</summary>
    public DateTime? ProcessedAtUtc { get; set; }

    // Navigation properties are CLR-only; map every relationship explicitly in Infrastructure.
    /// <summary>Principal navigation for FK_Refunds_Tenant.</summary>
    public global::LibraryERP.Domain.Entities.Platform.Tenant Tenant { get; set; } = null!;
    /// <summary>Principal navigation for FK_Refunds_PaymentCurrency.</summary>
    public global::LibraryERP.Domain.Entities.Finance.Payment Payment { get; set; } = null!;
}
