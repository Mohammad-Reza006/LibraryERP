namespace LibraryERP.Domain.Enums.Devices;

/// <summary>Byte-backed code mapping for devices.SecurityIncidents.Status in LibraryERP v0.4.</summary>
public enum SecurityIncidentStatus : byte
{
    New = 1,
    UnderReview = 2,
    Confirmed = 3,
    FalsePositive = 4,
    Resolved = 5,
}
