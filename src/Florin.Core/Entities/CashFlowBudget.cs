// Auto-generated from iBank 5.0 CoreData model (clean-room port).
// Entity: CashFlowBudget   (original Obj-C class: IGGCashFlowBudget)
using System;
using System.Collections.Generic;

namespace Florin.Core.Entities;

public class CashFlowBudget
{
    public int Id { get; set; }
    public BudgetPlan? PBudgetPlan { get; set; }   // delete rule: nullify
    public ICollection<CashFlowCategory> PCashFlowCategories { get; set; } = new List<CashFlowCategory>();
    public ICollection<CashFlowTransaction> PCashFlowTransactions { get; set; } = new List<CashFlowTransaction>();
}
