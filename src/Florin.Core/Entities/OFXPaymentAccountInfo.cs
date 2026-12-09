// Auto-generated from iBank 5.0 CoreData model (clean-room port).
// Entity: OFXPaymentAccountInfo   (original Obj-C class: IGGOFXPaymentAccountInfo)
using System;
using System.Collections.Generic;

namespace Florin.Core.Entities;

public class OFXPaymentAccountInfo
{
    public int Id { get; set; }
    public string? PAccountBranchId { get; set; }
    public string? PAccountKey { get; set; }
    public byte[]? PAccountNumberData { get; set; }
    public byte[]? PAccountRoutingNumberData { get; set; }
    public short? PAccountStatus { get; set; }
    public string? PAccountType { get; set; }
    public string? PAccountingAccountId { get; set; }
    public string? PPaymentScheduleSyncToken { get; set; }
    public string? PPaymentSyncToken { get; set; }
    public ICollection<OFXPaymentSchedule> PPaymentSchedules { get; set; } = new List<OFXPaymentSchedule>();
    public OFXPaymentService? PPaymentService { get; set; }   // delete rule: nullify
    public ICollection<OFXPayment> PPayments { get; set; } = new List<OFXPayment>();
}
