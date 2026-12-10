using LibraryERP.Domain.Common.Interfaces;
using LibraryERP.Domain.Enums.Finance;

namespace LibraryERP.Domain.Entities.Finance;

/// <summary>Domain entity mapped to SQL Server table [finance].[Payments].</summary>
public class Payment : ITenantOwned
{
    /// <summary>SQL primary key: PaymentId.</summary>
    /// <summary>SQL: bigint NOT NULL; identity.</summary>
    public long PaymentId { get; set; }
    /// <summary>SQL: uniqueidentifier NOT NULL.</summary>
    public Guid TenantId { get; set; }
    /// <summary>SQL: bigint NULL.</summary>
    public long? InvoiceId { get; set; }
    /// <summary>SQL: tinyint NOT NULL.</summary>
    public PaymentMethod PaymentMethod { get; set; }
    /// <summary>SQL: tinyint NOT NULL.</summary>
    public PaymentStatus PaymentStatus { get; set; }
    /// <summary>SQL: decimal(19,4) NOT NULL.</summary>
    public decimal Amount { get; set; }
    /// <summary>SQL: char(3) NOT NULL.</summary>
    public string CurrencyCode { get; set; } = null!;
    /// <summary>SQL: nvarchar(80) NULL.</summary>
    public string? ProviderCode { get; set; }
    /// <summary>SQL: nvarchar(200) NULL.</summary>
    public string? ProviderTransactionId { get; set; }
    /// <summary>SQL: datetime2(3) NULL.</summary>
    public DateTime? PaidAtUtc { get; set; }
    /// <summary>SQL: datetime2(3) NOT NULL.</summary>
    public DateTime CreatedAtUtc { get; set; }

    // Navigation properties are CLR-only; map every relationship explicitly in Infrastructure.
    /// <summary>Principal navigation for FK_Payments_Tenant.</summary>
    public global::LibraryERP.Domain.Entities.Platform.Tenant Tenant { get; set; } = null!;
    /// <summary>Principal navigation for FK_Payments_InvoiceCurrency.</summary>
    public global::LibraryERP.Domain.Entities.Finance.Invoice? Invoice { get; set; }
    /// <summary>Collection navigation for FK_PaymentAttempts_Payment.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Finance.PaymentAttempt> PaymentAttempts { get; set; } = new List<global::LibraryERP.Domain.Entities.Finance.PaymentAttempt>();
    /// <summary>Collection navigation for FK_Refunds_PaymentCurrency.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Finance.Refund> Refunds { get; set; } = new List<global::LibraryERP.Domain.Entities.Finance.Refund>();
}
