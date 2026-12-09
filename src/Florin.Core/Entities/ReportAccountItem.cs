// Auto-generated from iBank 5.0 CoreData model (clean-room port).
// Entity: ReportAccountItem   (original Obj-C class: IGGReportAccountItem)
using System;
using System.Collections.Generic;

namespace Florin.Core.Entities;

public class ReportAccountItem
{
    public int Id { get; set; }
    public string? AccountID { get; set; }
    public Report? Report { get; set; }   // delete rule: nullify
}
