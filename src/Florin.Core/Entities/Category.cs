// Auto-generated from iBank 5.0 CoreData model (clean-room port).
// Entity: Category   (original Obj-C class: IGGCategory)
using System;
using System.Collections.Generic;

namespace Florin.Core.Entities;

public class Category : Account
{
    public byte[]? ColorData { get; set; }
    public string? ImageID { get; set; }
    public bool? IncludeInReport { get; set; }
    public string? TaxCode { get; set; }
}
