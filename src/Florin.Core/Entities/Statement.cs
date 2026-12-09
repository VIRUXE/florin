// Auto-generated from iBank 5.0 CoreData model (clean-room port).
// Entity: Statement   (original Obj-C class: IGGStatement)
using System;
using System.Collections.Generic;

namespace Florin.Core.Entities;

public class Statement
{
    public int Id { get; set; }
    public decimal? BeginningBalance { get; set; }
    public DateTime? EndDate { get; set; }
    public decimal? EndingBalance { get; set; }
    public short? Index { get; set; }
    public string? Name { get; set; }
    public string? Note { get; set; }
    public DateTime? StartDate { get; set; }
    public Account? Account { get; set; }   // delete rule: nullify
    public StatementFileAttachment? FileAttachment { get; set; }   // delete rule: cascade
    public ICollection<LineItem> LineItems { get; set; } = new List<LineItem>();
}
