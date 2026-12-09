// Auto-generated from iBank 5.0 CoreData model (clean-room port).
// Entity: OFXPayee   (original Obj-C class: IGGOFXPayee)
using System;
using System.Collections.Generic;

namespace Florin.Core.Entities;

public class OFXPayee
{
    public int Id { get; set; }
    public short? PMinimumProcessingDays { get; set; }
    public string? PPayeeId { get; set; }
    public short? PPayeeIdScope { get; set; }
    public string? PPayeeListId { get; set; }
    public Payee? PPayee { get; set; }   // delete rule: cascade
    public ICollection<OFXPaymentSchedule> PPaymentSchedules { get; set; } = new List<OFXPaymentSchedule>();
    public OFXPaymentService? PPaymentService { get; set; }   // delete rule: nullify
    public ICollection<OFXPayment> PPayments { get; set; } = new List<OFXPayment>();
}
