// Auto-generated from iBank 5.0 CoreData model (clean-room port).
// Entity: LineItemTemplate   (original Obj-C class: IGGLineItemTemplate)
using System;
using System.Collections.Generic;

namespace Florin.Core.Entities;

public class LineItemTemplate
{
    public int Id { get; set; }
    public string? AccountID { get; set; }
    public DateTime? CreationTime { get; set; }
    public string? Memo { get; set; }
    public decimal? TransactionAmount { get; set; }
    public bool? VariableAmount { get; set; }
    public TransactionTemplate? TransactionTemplate { get; set; }   // delete rule: nullify
}
