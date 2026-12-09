// Auto-generated from iBank 5.0 CoreData model (clean-room port).
// Entity: Forecast   (original Obj-C class: Forecast)
using System;
using System.Collections.Generic;

namespace Florin.Core.Entities;

public class Forecast
{
    public int Id { get; set; }
    public string? CurrencyID { get; set; }
    public DateTime? EndDate { get; set; }
    public decimal? ForecastedBalance { get; set; }
    public bool? GenerateQuicklook { get; set; }
    public short? Index { get; set; }
    public int? Interval { get; set; }
    public string? Name { get; set; }
    public string? Note { get; set; }
    public DateTime? StartDate { get; set; }
    public ICollection<ForecastItem> ForecastItems { get; set; } = new List<ForecastItem>();
}
