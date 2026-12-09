// Auto-generated from iBank 5.0 CoreData model (clean-room port).
// Entity: Transaction   (original Obj-C class: IGGTransaction)
using System;
using System.Collections.Generic;

namespace Florin.Core.Entities;

public class Transaction
{
    public int Id { get; set; }
    public long? CheckNumber { get; set; }
    public bool? Cleared { get; set; }
    public DateTime CreationTime { get; set; }
    public DateTime Date { get; set; }
    public bool? Expanded { get; set; }
    public DateTime? ModificationDate { get; set; }
    public string? Note { get; set; }
    public bool? PAdjustment { get; set; }
    public string? Title { get; set; }
    public decimal? UnbalancedAmount { get; set; }
    public string? UniqueID { get; set; }
    public bool? Void { get; set; }
    public Currency? Currency { get; set; }   // delete rule: nullify
    public TransactionFileAttachment? FileAttachment { get; set; }   // delete rule: cascade
    public ICollection<LineItem> LineItems { get; set; } = new List<LineItem>();
    public TransactionType? TransactionType { get; set; }   // delete rule: nullify
}
