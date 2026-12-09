// Auto-generated from iBank 5.0 CoreData model (clean-room port).
// Entity: SecurityLineItem   (original Obj-C class: IGGSecurityLineItem)
using System;
using System.Collections.Generic;

namespace Florin.Core.Entities;

public class SecurityLineItem
{
    public int Id { get; set; }
    public decimal? PAmount { get; set; }
    public decimal? PCommission { get; set; }
    public short? PDistributionType { get; set; }
    public decimal? PIncome { get; set; }
    public string? PIncomeCategoryLineItemID { get; set; }
    public decimal? PPriceMultiplier { get; set; }
    public decimal? PPricePerShare { get; set; }
    public decimal? PShares { get; set; }
    public LineItem? PLineItem { get; set; }   // delete rule: nullify
    public Security? PSecurity { get; set; }   // delete rule: nullify
}
