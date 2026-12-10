namespace LibraryERP.Domain.Enums.Devices;

/// <summary>Byte-backed code mapping for devices.Devices.Status in LibraryERP v0.4.</summary>
public enum DeviceStatus : byte
{
    Active = 1,
    Inactive = 2,
    Maintenance = 3,
    Faulty = 4,
    Retired = 5,
}
