// Auto-generated from iBank 5.0 CoreData model (clean-room port).
// Entity: TransactionFileAttachment   (original Obj-C class: IGGTransactionFileAttachment)
using System;
using System.Collections.Generic;

namespace Florin.Core.Entities;

public class TransactionFileAttachment : FileAttachment
{
    public bool? UseAsDisplayImage { get; set; }
    public Transaction? Transaction { get; set; }   // delete rule: nullify
}
