// Auto-generated from iBank 5.0 CoreData model (clean-room port).
// Entity: CashFlowLineItem   (original Obj-C class: IGGCashFlowLineItem)
using System;
using System.Collections.Generic;

namespace Florin.Core.Entities;

public class CashFlowLineItem
{
    public int Id { get; set; }
    public decimal? PAmount { get; set; }
    public DateTime? PCreationTime { get; set; }
    public DateTime? PModificationDate { get; set; }
    public decimal? PRunningCashFlow { get; set; }
    public CashFlowCategory? PCashFlowCategory { get; set; }   // delete rule: nullify
    public CashFlowTransaction? PCashFlowTransaction { get; set; }   // delete rule: nullify
}
