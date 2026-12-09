// Auto-generated from iBank 5.0 CoreData model (clean-room port).
// Entity: RecurringTransaction   (original Obj-C class: IGGRecurringTransaction)
using System;
using System.Collections.Generic;

namespace Florin.Core.Entities;

public class RecurringTransaction
{
    public int Id { get; set; }
    public int? PAttributes { get; set; }
    public DateTime? PCreationTime { get; set; }
    public DateTime? PFirstUnprocessedEventDate { get; set; }
    public DateTime? PModificationDate { get; set; }
    public int? PPriority { get; set; }
    public short? PRemindDaysInAdvance { get; set; }
    public string? PUniqueID { get; set; }
    public byte[]? PUnprocessedEvents { get; set; }
    public ICollection<ScheduleMatchTemplate> PScheduleMatchTemplates { get; set; } = new List<ScheduleMatchTemplate>();
}
