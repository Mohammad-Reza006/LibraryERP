using LibraryERP.Domain.Common.Interfaces;
using LibraryERP.Domain.Enums.Finance;

namespace LibraryERP.Domain.Entities.Finance;

/// <summary>Domain entity mapped to SQL Server table [finance].[Invoices].</summary>
public class Invoice : ITenantOwned
{
    /// <summary>SQL primary key: InvoiceId.</summary>
    /// <summary>SQL: bigint NOT NULL; identity.</summary>
    public long InvoiceId { get; set; }
    /// <summary>SQL: uniqueidentifier NOT NULL.</summary>
    public Guid TenantId { get; set; }
    /// <summary>SQL: bigint NULL.</summary>
    public long? CustomerProfileId { get; set; }
    /// <summary>SQL: nvarchar(60) NOT NULL.</summary>
    public string InvoiceNumber { get; set; } = null!;
    /// <summary>SQL: tinyint NOT NULL.</summary>
    public InvoiceType InvoiceType { get; set; }
    /// <summary>SQL: tinyint NOT NULL.</summary>
    public InvoiceStatus Status { get; set; }
    /// <summary>SQL: datetime2(3) NOT NULL.</summary>
    public DateTime IssuedAtUtc { get; set; }
    /// <summary>SQL: datetime2(3) NULL.</summary>
    public DateTime? DueAtUtc { get; set; }
    /// <summary>SQL: decimal(19,4) NOT NULL.</summary>
    public decimal Subtotal { get; set; }
    /// <summary>SQL: decimal(19,4) NOT NULL.</summary>
    public decimal TaxTotal { get; set; }
    /// <summary>SQL: decimal(19,4) NOT NULL.</summary>
    public decimal TotalAmount { get; set; }
    /// <summary>SQL: char(3) NOT NULL.</summary>
    public string CurrencyCode { get; set; } = null!;
    /// <summary>SQL: nvarchar(50) NULL.</summary>
    public string? SourceModule { get; set; }
    /// <summary>SQL: nvarchar(100) NULL.</summary>
    public string? SourceReference { get; set; }

    // Navigation properties are CLR-only; map every relationship explicitly in Infrastructure.
    /// <summary>Principal navigation for FK_Invoices_Tenant.</summary>
    public global::LibraryERP.Domain.Entities.Platform.Tenant Tenant { get; set; } = null!;
    /// <summary>Principal navigation for FK_Invoices_Customer.</summary>
    public global::LibraryERP.Domain.Entities.Crm.CustomerProfile? CustomerProfile { get; set; }
    /// <summary>Collection navigation for FK_Payments_InvoiceCurrency.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Finance.Payment> Payments { get; set; } = new List<global::LibraryERP.Domain.Entities.Finance.Payment>();
}
