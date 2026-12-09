// Auto-generated from iBank 5.0 CoreData model (clean-room port).
// Entity: PrintCheck   (original Obj-C class: IGGPrintCheck)
using System;
using System.Collections.Generic;

namespace Florin.Core.Entities;

public class PrintCheck
{
    public int Id { get; set; }
    public string? AccountID { get; set; }
    public byte[]? CheckData { get; set; }
    public short? CheckStyle { get; set; }
    public byte[]? CustomCheckData { get; set; }
    public byte[]? PrintInfo { get; set; }
}
