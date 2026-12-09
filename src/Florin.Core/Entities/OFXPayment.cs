// Auto-generated from iBank 5.0 CoreData model (clean-room port).
// Entity: OFXPayment   (original Obj-C class: IGGOFXPayment)
using System;
using System.Collections.Generic;

namespace Florin.Core.Entities;

public class OFXPayment
{
    public int Id { get; set; }
    public string? PBillerReferenceInfo { get; set; }
    public string? PCurrencyCode { get; set; }
    public DateTime? PDueDate { get; set; }
    public DateTime? PLastStatusCheckDate { get; set; }
    public string? PMemo { get; set; }
    public string? PPayeeAccountNumber { get; set; }
    public string? PPaymentId { get; set; }
    public string? PPaymentScheduleId { get; set; }
    public short? PStatus { get; set; }
    public DateTime? PStatusDate { get; set; }
    public decimal? PTransactionAmount { get; set; }
    public OFXPayee? PPayee { get; set; }   // delete rule: nullify
    public OFXPaymentAccountInfo? PPayerBankAccount { get; set; }   // delete rule: nullify
    public OFXPaymentService? PPaymentService { get; set; }   // delete rule: nullify
}
