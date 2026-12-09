// Auto-generated from iBank 5.0 CoreData model (clean-room port).
// Entity: LineItem   (original Obj-C class: IGGLineItem)
using System;
using System.Collections.Generic;

namespace Florin.Core.Entities;

public class LineItem
{
    public int Id { get; set; }
    public decimal Amount { get; set; }
    public bool? Cleared { get; set; }
    public DateTime? CreationTime { get; set; }
    public bool? Debit { get; set; }
    public decimal? ExchangeRate { get; set; }
    public short? IntraDaySortIndex { get; set; }
    public string? Memo { get; set; }
    public decimal? RunBalance { get; set; }
    public string? UniqueID { get; set; }
    public Account? Account { get; set; }   // delete rule: nullify
    public SecurityLineItem? PSecurityLineItem { get; set; }   // delete rule: nullify
    public ICollection<LineItemSource> PSources { get; set; } = new List<LineItemSource>();
    public Statement? Statement { get; set; }   // delete rule: nullify
    public Transaction? Transaction { get; set; }   // delete rule: nullify
}
