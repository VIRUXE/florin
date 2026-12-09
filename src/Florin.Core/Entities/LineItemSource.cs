// Auto-generated from iBank 5.0 CoreData model (clean-room port).
// Entity: LineItemSource   (original Obj-C class: IGGLineItemSource)
using System;
using System.Collections.Generic;

namespace Florin.Core.Entities;

public class LineItemSource
{
    public int Id { get; set; }
    public decimal? PAmount { get; set; }
    public DateTime? PCreationTime { get; set; }
    public DateTime? PDate { get; set; }
    public string? PDetails { get; set; }
    public string PSourceIdentifier { get; set; } = string.Empty;
    public string PSourceType { get; set; } = string.Empty;
    public short? PTransactionFlags { get; set; }
    public LineItem? PLineItem { get; set; }   // delete rule: nullify
}
