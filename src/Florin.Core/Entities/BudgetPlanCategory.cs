// Auto-generated from iBank 5.0 CoreData model (clean-room port).
// Entity: BudgetPlanCategory   (original Obj-C class: IGGBudgetPlanCategory)
using System;
using System.Collections.Generic;

namespace Florin.Core.Entities;

public class BudgetPlanCategory
{
    public int Id { get; set; }
    public string? PAccountID { get; set; }
    public decimal? PAmount { get; set; }
    public short? PAmountInterval { get; set; }
    public DateTime? PCreationTime { get; set; }
    public int? PEffectiveDate { get; set; }
    public DateTime? PModificationDate { get; set; }
    public string? PUniqueID { get; set; }
    public BudgetPlan? PBudgetPlan { get; set; }   // delete rule: nullify
}
