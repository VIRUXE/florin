// Auto-generated from iBank 5.0 CoreData model (clean-room port).
// Entity: TransactionTemplate   (original Obj-C class: IGGTransactionTemplate)
using System;
using System.Collections.Generic;

namespace Florin.Core.Entities;

public class TransactionTemplate
{
    public int Id { get; set; }
    public decimal? Amount { get; set; }
    public string? Note { get; set; }
    public bool? PActive { get; set; }
    public DateTime? PCreationTime { get; set; }
    public string? PCurrencyID { get; set; }
    public DateTime? PLastAppliedDate { get; set; }
    public DateTime? PModificationDate { get; set; }
    public string? Title { get; set; }
    public string? TransactionTypeID { get; set; }
    public string? UniqueID { get; set; }
    public bool? VariableAmount { get; set; }
    public ICollection<LineItemTemplate> LineItemTemplates { get; set; } = new List<LineItemTemplate>();
    public ICollection<MatchTemplate> MatchTemplates { get; set; } = new List<MatchTemplate>();
}
