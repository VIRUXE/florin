// Auto-generated from iBank 5.0 CoreData model (clean-room port).
// Entity: Account   (original Obj-C class: IGGAccount)
using System;
using System.Collections.Generic;

namespace Florin.Core.Entities;

public class Account
{
    public int Id { get; set; }
    public DateTime CreationTime { get; set; }
    public bool? Debit { get; set; }
    public string? FullName { get; set; }
    public bool? Hidden { get; set; }
    public int? Index { get; set; }
    public DateTime? ModificationDate { get; set; }
    public string? Name { get; set; }
    public string? Note { get; set; }
    public decimal? ReconciledBalance { get; set; }
    public bool? Taxable { get; set; }
    public decimal? TotalBalance { get; set; }
    public string UniqueID { get; set; } = string.Empty;
    public ICollection<Account> ChildAccounts { get; set; } = new List<Account>();
    public ICollection<LineItem> LineItems { get; set; } = new List<LineItem>();
    public Account? ParentAccount { get; set; }   // delete rule: nullify
    public ICollection<Statement> Statements { get; set; } = new List<Statement>();
}
