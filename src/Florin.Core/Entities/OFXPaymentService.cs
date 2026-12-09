// Auto-generated from iBank 5.0 CoreData model (clean-room port).
// Entity: OFXPaymentService   (original Obj-C class: IGGOFXPaymentService)
using System;
using System.Collections.Generic;

namespace Florin.Core.Entities;

public class OFXPaymentService
{
    public int Id { get; set; }
    public bool? PCanAddPayees { get; set; }
    public string? PFID { get; set; }
    public short? PMinimumCheckProcessingDays { get; set; }
    public string? PName { get; set; }
    public string? PORG { get; set; }
    public string? PPayeeSyncToken { get; set; }
    public string? PPaymentServiceId { get; set; }
    public bool? PServiceActive { get; set; }
    public string? PSourceId { get; set; }
    public short? PSyncMode { get; set; }
    public string? PURL { get; set; }
    public short? PWithdrawalDaysOffset { get; set; }
    public ICollection<OFXPayee> PPayees { get; set; } = new List<OFXPayee>();
    public ICollection<OFXPaymentAccountInfo> PPaymentAccounts { get; set; } = new List<OFXPaymentAccountInfo>();
    public ICollection<OFXPaymentSchedule> PPaymentSchedules { get; set; } = new List<OFXPaymentSchedule>();
    public ICollection<OFXPayment> PPayments { get; set; } = new List<OFXPayment>();
}
