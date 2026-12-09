// Auto-generated from iBank 5.0 CoreData model (clean-room port).
// Entity: TransactionType   (original Obj-C class: IGGTransactionType)
using System;
using System.Collections.Generic;

namespace Florin.Core.Entities;

public class TransactionType
{
    public int Id { get; set; }
    public bool? Debit { get; set; }
    public string? Name { get; set; }
    public short? SecurityRelated { get; set; }
    public string? ShortName { get; set; }
    public string? TypeDescription { get; set; }
    public string? UniqueID { get; set; }
    public bool? UsesChecks { get; set; }
    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
}
