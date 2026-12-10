namespace LibraryERP.Domain.Enums.Membership;

/// <summary>Byte-backed code mapping for membership.CustomerMemberships.Status in LibraryERP v0.4.</summary>
public enum CustomerMembershipStatus : byte
{
    Pending = 1,
    Active = 2,
    Suspended = 4,
    Cancelled = 5,
}
