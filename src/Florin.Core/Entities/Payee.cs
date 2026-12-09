// Auto-generated from iBank 5.0 CoreData model (clean-room port).
// Entity: Payee   (original Obj-C class: IGGPaymentPayee)
using System;
using System.Collections.Generic;

namespace Florin.Core.Entities;

public class Payee
{
    public int Id { get; set; }
    public OFXPayee? POFXPayee { get; set; }   // delete rule: nullify
    public ICollection<PayeeAccountDescriptor> PPayeeAccountDescriptors { get; set; } = new List<PayeeAccountDescriptor>();
    public PayeeInfo? PPayeeInfo { get; set; }   // delete rule: nullify
}
