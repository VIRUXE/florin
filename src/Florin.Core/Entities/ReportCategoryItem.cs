// Auto-generated from iBank 5.0 CoreData model (clean-room port).
// Entity: ReportCategoryItem   (original Obj-C class: IGGReportCategoryItem)
using System;
using System.Collections.Generic;

namespace Florin.Core.Entities;

public class ReportCategoryItem
{
    public int Id { get; set; }
    public string? CategoryID { get; set; }
    public Report? Report { get; set; }   // delete rule: nullify
}
