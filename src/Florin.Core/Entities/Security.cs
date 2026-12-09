// Auto-generated from iBank 5.0 CoreData model (clean-room port).
// Entity: Security   (original Obj-C class: IGGSecurity)
using System;
using System.Collections.Generic;

namespace Florin.Core.Entities;

public class Security
{
    public int Id { get; set; }
    public DateTime CreationTime { get; set; }
    public string? Cusip { get; set; }
    public bool? ExcludeFromQuoteUpdates { get; set; }
    public bool? IsIndex { get; set; }
    public DateTime? ModificationDate { get; set; }
    public string? Name { get; set; }
    public string? Note { get; set; }
    public decimal? PContractSize { get; set; }
    public decimal? PParValue { get; set; }
    public short? RiskType { get; set; }
    public string? Symbol { get; set; }
    public bool? TradesInPence { get; set; }
    public short? Type { get; set; }
    public string? UniqueID { get; set; }
    public Currency? Currency { get; set; }   // delete rule: nullify
    public ICollection<SecurityLineItem> SecurityLineItems { get; set; } = new List<SecurityLineItem>();
}
