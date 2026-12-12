using LibraryERP.Domain.Common.Interfaces;
using LibraryERP.Domain.Enums.Shop;

namespace LibraryERP.Domain.Entities.Shop;

/// <summary>Domain entity mapped to SQL Server table [shop].[OrderFulfillments].</summary>
public class OrderFulfillment : ITenantOwned
{
    /// <summary>SQL primary key: OrderFulfillmentId.</summary>
    /// <summary>SQL: bigint NOT NULL; identity.</summary>
    public long OrderFulfillmentId { get; set; }
    /// <summary>SQL: bigint NOT NULL.</summary>
    public long OrderId { get; set; }
    /// <summary>SQL: tinyint NOT NULL.</summary>
    public FulfillmentMethod FulfillmentType { get; set; }
    /// <summary>SQL: uniqueidentifier NULL.</summary>
    public Guid? BranchId { get; set; }
    /// <summary>SQL: nvarchar(200) NULL.</summary>
    public string? RecipientName { get; set; }
    /// <summary>SQL: nvarchar(1000) NULL.</summary>
    public string? DeliveryAddress { get; set; }
    /// <summary>SQL: nvarchar(100) NULL.</summary>
    public string? TrackingNumber { get; set; }
    /// <summary>SQL: tinyint NOT NULL.</summary>
    public FulfillmentStatus Status { get; set; }
    /// <summary>SQL: datetime2(3) NULL.</summary>
    public DateTime? DispatchedAtUtc { get; set; }
    /// <summary>SQL: datetime2(3) NULL.</summary>
    public DateTime? CompletedAtUtc { get; set; }
    /// <summary>SQL: uniqueidentifier NOT NULL.</summary>
    public Guid TenantId { get; set; }

    // Navigation properties are CLR-only; map every relationship explicitly in Infrastructure.
    /// <summary>Principal navigation for FK_OrderFulfillments_OrderTenant.</summary>
    public global::LibraryERP.Domain.Entities.Shop.Order Order { get; set; } = null!;
    /// <summary>Principal navigation for FK_OrderFulfillments_BranchTenant.</summary>
    public global::LibraryERP.Domain.Entities.Organization.Branch? Branch { get; set; }
    /// <summary>Principal navigation for FK_OrderFulfillments_Order_FulfillmentMethod.</summary>
    public global::LibraryERP.Domain.Entities.Shop.Order OrderByFulfillmentMethod { get; set; } = null!;
}
