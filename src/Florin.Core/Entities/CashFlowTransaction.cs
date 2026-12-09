// Auto-generated from iBank 5.0 CoreData model (clean-room port).
// Entity: CashFlowTransaction   (original Obj-C class: IGGCashFlowTransaction)
using System;
using System.Collections.Generic;

namespace Florin.Core.Entities;

public class CashFlowTransaction
{
    public int Id { get; set; }
    public DateTime? PCreationTime { get; set; }
    public DateTime? PDate { get; set; }
    public DateTime? PModificationDate { get; set; }
    public CashFlowBudget? PCashFlowBudget { get; set; }   // delete rule: nullify
    public ICollection<CashFlowLineItem> PCashFlowLineItems { get; set; } = new List<CashFlowLineItem>();
}
