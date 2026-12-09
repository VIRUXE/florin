// Auto-generated from iBank 5.0 CoreData model (clean-room port).
// Entity: SyncedDevice   (original Obj-C class: SyncedDevice)
using System;
using System.Collections.Generic;

namespace Florin.Core.Entities;

public class SyncedDevice
{
    public int Id { get; set; }
    public string? DeviceID { get; set; }
    public DateTime? LastSyncDate { get; set; }
    public string? Name { get; set; }
    public string? ServerURLString { get; set; }
    public short? SyncMethod { get; set; }
    public short? SyncVersion { get; set; }
    public short? Type { get; set; }
    public string? Username { get; set; }
}
