// Auto-generated from iBank 5.0 CoreData model (clean-room port).
// Entity: CashFlowCategory   (original Obj-C class: IGGCashFlowCategory)
using System;
using System.Collections.Generic;

namespace Florin.Core.Entities;

public class CashFlowCategory
{
    public int Id { get; set; }
    public string? PAccountID { get; set; }
    public DateTime? PCreationTime { get; set; }
    public short? PFillPriority { get; set; }
    public DateTime? PModificationDate { get; set; }
    public CashFlowBudget? PCashFlowBudget { get; set; }   // delete rule: nullify
    public ICollection<CashFlowLineItem> PCashFlowLineItems { get; set; } = new List<CashFlowLineItem>();
}
