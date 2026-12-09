// Auto-generated from iBank 5.0 CoreData model (clean-room port).
// Entity: StatementFileAttachment   (original Obj-C class: IGGStatementFileAttachment)
using System;
using System.Collections.Generic;

namespace Florin.Core.Entities;

public class StatementFileAttachment : FileAttachment
{
    public Statement? Statement { get; set; }   // delete rule: nullify
}
