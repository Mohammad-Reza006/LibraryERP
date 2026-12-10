using LibraryERP.Domain.Common.Interfaces;
using LibraryERP.Domain.Enums.Shop;

namespace LibraryERP.Domain.Entities.Shop;

/// <summary>Domain entity mapped to SQL Server table [shop].[Orders].</summary>
public class Order : ITenantOwned, IConcurrencyTracked
{
    /// <summary>SQL primary key: OrderId.</summary>
    /// <summary>SQL: bigint NOT NULL; identity.</summary>
    public long OrderId { get; set; }
    /// <summary>SQL: uniqueidentifier NOT NULL.</summary>
    public Guid TenantId { get; set; }
    /// <summary>SQL: uniqueidentifier NULL.</summary>
    public Guid? BranchId { get; set; }
    /// <summary>SQL: bigint NOT NULL.</summary>
    public long CustomerProfileId { get; set; }
    /// <summary>SQL: nvarchar(60) NOT NULL.</summary>
    public string OrderNumber { get; set; } = null!;
    /// <summary>SQL: tinyint NOT NULL.</summary>
    public FulfillmentMethod FulfillmentMethod { get; set; }
    /// <summary>SQL: tinyint NOT NULL.</summary>
    public OrderStatus OrderStatus { get; set; }
    /// <summary>SQL: decimal(19,4) NOT NULL.</summary>
    public decimal Subtotal { get; set; }
    /// <summary>SQL: decimal(19,4) NOT NULL.</summary>
    public decimal DiscountTotal { get; set; }
    /// <summary>SQL: decimal(19,4) NOT NULL.</summary>
    public decimal ShippingTotal { get; set; }
    /// <summary>SQL: decimal(19,4) NOT NULL.</summary>
    public decimal GrandTotal { get; set; }
    /// <summary>SQL: char(3) NOT NULL.</summary>
    public string CurrencyCode { get; set; } = null!;
    /// <summary>SQL: datetime2(3) NOT NULL.</summary>
    public DateTime CreatedAtUtc { get; set; }
    /// <summary>SQL: rowversion NOT NULL; rowversion.</summary>
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();
    /// <summary>SQL: bigint NOT NULL.</summary>
    public long StorefrontId { get; set; }

    // Navigation properties are CLR-only; map every relationship explicitly in Infrastructure.
    /// <summary>Principal navigation for FK_Orders_Customer.</summary>
    public global::LibraryERP.Domain.Entities.Crm.CustomerProfile CustomerProfile { get; set; } = null!;
    /// <summary>Principal navigation for FK_Orders_Branch.</summary>
    public global::LibraryERP.Domain.Entities.Organization.Branch? Branch { get; set; }
    /// <summary>Principal navigation for FK_Orders_StorefrontTenant.</summary>
    public global::LibraryERP.Domain.Entities.Shop.Storefront Storefront { get; set; } = null!;
    /// <summary>Collection navigation for FK_OrderFulfillments_OrderTenant.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Shop.OrderFulfillment> OrderFulfillmentsAsOrder { get; set; } = new List<global::LibraryERP.Domain.Entities.Shop.OrderFulfillment>();
    /// <summary>Collection navigation for FK_OrderItems_OrderStorefrontCurrency.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Shop.OrderItem> OrderItems { get; set; } = new List<global::LibraryERP.Domain.Entities.Shop.OrderItem>();
    /// <summary>Collection navigation for FK_OrderFulfillments_Order_FulfillmentMethod.</summary>
    public ICollection<global::LibraryERP.Domain.Entities.Shop.OrderFulfillment> OrderFulfillmentsAsOrderByFulfillmentMethod { get; set; } = new List<global::LibraryERP.Domain.Entities.Shop.OrderFulfillment>();
}
