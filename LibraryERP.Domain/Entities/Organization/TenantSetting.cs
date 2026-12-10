using LibraryERP.Domain.Common.Interfaces;

namespace LibraryERP.Domain.Entities.Organization;

/// <summary>Domain entity mapped to SQL Server table [organization].[TenantSettings].</summary>
public class TenantSetting : ITenantOwned
{
    /// <summary>SQL primary key: TenantSettingId.</summary>
    /// <summary>SQL: bigint NOT NULL; identity.</summary>
    public long TenantSettingId { get; set; }
    /// <summary>SQL: uniqueidentifier NOT NULL.</summary>
    public Guid TenantId { get; set; }
    /// <summary>SQL: nvarchar(150) NOT NULL.</summary>
    public string SettingKey { get; set; } = null!;
    /// <summary>SQL: nvarchar(max) NULL.</summary>
    public string? SettingValue { get; set; }
    /// <summary>SQL: datetime2(3) NOT NULL.</summary>
    public DateTime UpdatedAtUtc { get; set; }

    // Navigation properties are CLR-only; map every relationship explicitly in Infrastructure.
    /// <summary>Principal navigation for FK_TenantSettings_Tenant.</summary>
    public global::LibraryERP.Domain.Entities.Platform.Tenant Tenant { get; set; } = null!;
}
