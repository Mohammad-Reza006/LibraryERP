namespace LibraryERP.Domain.Enums.Devices;

/// <summary>Byte-backed code mapping for devices.DeviceCommands.Status in LibraryERP v0.4.</summary>
public enum DeviceCommandStatus : byte
{
    Pending = 1,
    Running = 2,
    Succeeded = 3,
    Failed = 4,
    Cancelled = 5,
    TimedOut = 6,
}
