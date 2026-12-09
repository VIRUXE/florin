// Auto-generated from iBank 5.0 CoreData model (clean-room port).
// Entity: MatchTemplate   (original Obj-C class: IGGMatchTemplate)
using System;
using System.Collections.Generic;

namespace Florin.Core.Entities;

public class MatchTemplate
{
    public int Id { get; set; }
    public DateTime? PCreationTime { get; set; }
    public DateTime? PModificationDate { get; set; }
    public string? UniqueID { get; set; }
    public TransactionTemplate? TransactionTemplate { get; set; }   // delete rule: nullify
}
