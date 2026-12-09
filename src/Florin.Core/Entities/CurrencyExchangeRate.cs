// Auto-generated from iBank 5.0 CoreData model (clean-room port).
// Entity: CurrencyExchangeRate   (original Obj-C class: IGGCurrencyExchangeRate)
using System;
using System.Collections.Generic;

namespace Florin.Core.Entities;

public class CurrencyExchangeRate
{
    public int Id { get; set; }
    public decimal? ExchangeRate { get; set; }
    public string? FromCode { get; set; }
    public string? ToCode { get; set; }
}
