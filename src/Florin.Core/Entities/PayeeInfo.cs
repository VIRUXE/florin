// Auto-generated from iBank 5.0 CoreData model (clean-room port).
// Entity: PayeeInfo   (original Obj-C class: IGGPaymentPayeeInfo)
using System;
using System.Collections.Generic;

namespace Florin.Core.Entities;

public class PayeeInfo
{
    public int Id { get; set; }
    public string? PBankAccountId { get; set; }
    public string? PBankAccountKey { get; set; }
    public short? PBankAccountType { get; set; }
    public string? PBankBranchId { get; set; }
    public string? PBankRoutingId { get; set; }
    public string? PCity { get; set; }
    public string? PCountryCode { get; set; }
    public string? PName { get; set; }
    public string? PPhone { get; set; }
    public string? PPostalCode { get; set; }
    public string? PState { get; set; }
    public string? PStreet1 { get; set; }
    public string? PStreet2 { get; set; }
    public string? PStreet3 { get; set; }
    public ICollection<Payee> PPayees { get; set; } = new List<Payee>();
}
