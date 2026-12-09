// Auto-generated from iBank 5.0 CoreData model (clean-room port).
// Entity: Price   (original Obj-C class: IGGSecurityPrice)
using System;
using System.Collections.Generic;

namespace Florin.Core.Entities;

public class Price
{
    public int Id { get; set; }
    public decimal? ClosingPrice { get; set; }
    public DateTime? Date { get; set; }
    public decimal? HighPrice { get; set; }
    public decimal? LowPrice { get; set; }
    public decimal? OpeningPrice { get; set; }
    public string SecurityID { get; set; } = string.Empty;
    public float? Volume { get; set; }
}
