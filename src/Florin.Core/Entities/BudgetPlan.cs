// Auto-generated from iBank 5.0 CoreData model (clean-room port).
// Entity: BudgetPlan   (original Obj-C class: IGGBudgetPlan)
using System;
using System.Collections.Generic;

namespace Florin.Core.Entities;

public class BudgetPlan
{
    public int Id { get; set; }
    public DateTime? PCreationTime { get; set; }
    public string? PCurrencyID { get; set; }
    public byte[]? PExcludedDestinationAccountIds { get; set; }
    public byte[]? PExcludedSourceAccountIds { get; set; }
    public bool? PIncludeUncategorizedLineItems { get; set; }
    public byte[]? PIncludedDestinationAccountIds { get; set; }
    public byte[]? PIncludedSourceAccountIds { get; set; }
    public DateTime? PModificationDate { get; set; }
    public string? PName { get; set; }
    public short? PSortIndex { get; set; }
    public string? PUniqueID { get; set; }
    public ICollection<BudgetPlanCategory> PBudgetPlanCategories { get; set; } = new List<BudgetPlanCategory>();
    public CashFlowBudget? PCashFlowBudget { get; set; }   // delete rule: cascade
}
