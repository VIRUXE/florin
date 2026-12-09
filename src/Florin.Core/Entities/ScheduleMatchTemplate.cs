// Auto-generated from iBank 5.0 CoreData model (clean-room port).
// Entity: ScheduleMatchTemplate   (original Obj-C class: IGGScheduleMatchTemplate)
using System;
using System.Collections.Generic;

namespace Florin.Core.Entities;

public class ScheduleMatchTemplate : MatchTemplate
{
    public string? AccountID { get; set; }
    public long? NumberOfPosts { get; set; }
    public DateTime? PEffectiveDateStart { get; set; }
    public DateTime? PStartDate { get; set; }
    public short? PostDaysBeforeDate { get; set; }
    public short? RepeatInterval { get; set; }
    public short? RepeatMultiplier { get; set; }
    public bool? UnlimitedRepeat { get; set; }
    public RecurringTransaction? PRecurringTransaction { get; set; }   // delete rule: nullify
}
