// Auto-generated from iBank 5.0 CoreData model (clean-room port).
// Entity: PrimaryAccount   (original Obj-C class: IGGPrimaryAccount)
using System;
using System.Collections.Generic;

namespace Florin.Core.Entities;

public class PrimaryAccount : Account
{
    public string? AddressBookID { get; set; }
    public string? BankName { get; set; }
    public bool? FinancialAccount { get; set; }
    public bool? IncludeInTotal { get; set; }
    public decimal? InterestRate { get; set; }
    public DateTime? LastImportDate { get; set; }
    public decimal? MaxCredit { get; set; }
    public decimal? MinBalance { get; set; }
    public decimal? MinPayment { get; set; }
    public string? Number { get; set; }
    public bool? Overdrawn { get; set; }
    public string? RoutingNumber { get; set; }
    public int? Type { get; set; }
    public string? WebAddress { get; set; }
    public Currency? Currency { get; set; }   // delete rule: nullify
    public FIOrganization? Organization { get; set; }   // delete rule: nullify
}
