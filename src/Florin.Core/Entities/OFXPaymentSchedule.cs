// Auto-generated from iBank 5.0 CoreData model (clean-room port).
// Entity: OFXPaymentSchedule   (original Obj-C class: IGGOFXPaymentSchedule)
using System;
using System.Collections.Generic;

namespace Florin.Core.Entities;

public class OFXPaymentSchedule
{
    public int Id { get; set; }
    public string? PBillerReferenceInfo { get; set; }
    public string? PCurrencyCode { get; set; }
    public decimal? PFinalPaymentAmount { get; set; }
    public decimal? PFirstPaymentAmount { get; set; }
    public string? PMemo { get; set; }
    public string? PPayeeAccountNumber { get; set; }
    public decimal? PPaymentAmount { get; set; }
    public short? PPaymentFrequency { get; set; }
    public string? PPaymentScheduleId { get; set; }
    public DateTime? PPaymentStartDate { get; set; }
    public short? PTotalPayments { get; set; }
    public OFXPayee? PPayee { get; set; }   // delete rule: nullify
    public OFXPaymentAccountInfo? PPayerBankAccount { get; set; }   // delete rule: nullify
    public OFXPaymentService? PPaymentService { get; set; }   // delete rule: nullify
    public ICollection<OFXPayment> PPayments { get; set; } = new List<OFXPayment>();
}
