// Auto-generated from iBank 5.0 CoreData model (clean-room port).
// Entity: SyncedEntityTracker   (original Obj-C class: SyncedEntityTracker)
using System;
using System.Collections.Generic;

namespace Florin.Core.Entities;

public class SyncedEntityTracker
{
    public int Id { get; set; }
    public short? Action { get; set; }
    public DateTime? CreationTime { get; set; }
    public string? DeviceID { get; set; }
    public string? TempID { get; set; }
    public short? Type { get; set; }
    public string? UniqueID { get; set; }
}
