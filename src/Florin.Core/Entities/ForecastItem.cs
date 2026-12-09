// Auto-generated from iBank 5.0 CoreData model (clean-room port).
// Entity: ForecastItem   (original Obj-C class: ForecastItem)
using System;
using System.Collections.Generic;

namespace Florin.Core.Entities;

public class ForecastItem
{
    public int Id { get; set; }
    public string? AccountID { get; set; }
    public decimal? AverageChange { get; set; }
    public decimal? ForecastBalance { get; set; }
    public short? IncludeRules { get; set; }
    public short? ResolutionPeriod { get; set; }
    public Forecast? Forecast { get; set; }   // delete rule: nullify
}
