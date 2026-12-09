// Auto-generated from iBank 5.0 CoreData model (clean-room port).
// Entity: PayeeAccountDescriptor   (original Obj-C class: IGGPaymentPayeeAccountDescriptor)
using System;
using System.Collections.Generic;

namespace Florin.Core.Entities;

public class PayeeAccountDescriptor
{
    public int Id { get; set; }
    public string? PAccountId { get; set; }
    public string? PName { get; set; }
    public Payee? PPayee { get; set; }   // delete rule: nullify
}
