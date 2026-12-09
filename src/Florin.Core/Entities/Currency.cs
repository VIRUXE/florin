// Auto-generated from iBank 5.0 CoreData model (clean-room port).
// Entity: Currency   (original Obj-C class: IGGCurrency)
using System;
using System.Collections.Generic;

namespace Florin.Core.Entities;

public class Currency
{
    public int Id { get; set; }
    public string? Code { get; set; }
    public DateTime CreationTime { get; set; }
    public DateTime? ModificationDate { get; set; }
    public string? Name { get; set; }
    public string? Symbol { get; set; }
    public string UniqueID { get; set; } = string.Empty;
    public ICollection<PrimaryAccount> Accounts { get; set; } = new List<PrimaryAccount>();
    public ICollection<Security> Securities { get; set; } = new List<Security>();
    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
}
