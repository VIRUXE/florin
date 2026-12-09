// Auto-generated from iBank 5.0 CoreData model (clean-room port).
// Entity: Report   (original Obj-C class: IGGReport)
using System;
using System.Collections.Generic;

namespace Florin.Core.Entities;

public class Report
{
    public int Id { get; set; }
    public byte[]? AccountsPredicateData { get; set; }
    public string? CalendarID { get; set; }
    public byte[]? CategoriesPredicateData { get; set; }
    public short? CategoryFilterOption { get; set; }
    public string? CurrencyID { get; set; }
    public DateTime? Date { get; set; }
    public short? DateIntervalCount { get; set; }
    public short? DateIntervalType { get; set; }
    public short? DateRoundDirection { get; set; }
    public short? DurationIntervalCount { get; set; }
    public short? DurationIntervalType { get; set; }
    public bool? DurationOccursBeforeDate { get; set; }
    public bool? GenerateQuicklook { get; set; }
    public bool? IncludeScheduledTransactions { get; set; }
    public bool? IncludeUncategorizedLineItems { get; set; }
    public short? Index { get; set; }
    public string? Name { get; set; }
    public string? Note { get; set; }
    public DateTime? PCustomStartDate { get; set; }
    public short? Type { get; set; }
    public string? UniqueID { get; set; }
    public bool? UseAccountSmartCriteria { get; set; }
    public ICollection<ReportAccountItem> ReportAccountItems { get; set; } = new List<ReportAccountItem>();
    public ICollection<ReportCategoryItem> ReportCategoryItems { get; set; } = new List<ReportCategoryItem>();
}
