namespace LibraryERP.Domain.Enums.Crm;

/// <summary>Byte-backed code mapping for crm.ServiceRequests.Status in LibraryERP v0.4.</summary>
public enum ServiceRequestStatus : byte
{
    Open = 1,
    InProgress = 2,
    WaitingForCustomer = 3,
    Resolved = 4,
    Closed = 5,
    Cancelled = 6,
}
