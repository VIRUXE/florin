// Auto-generated from iBank 5.0 CoreData model (clean-room port).
// Entity: FIOrganization   (original Obj-C class: IGGOrganization)
using System;
using System.Collections.Generic;

namespace Florin.Core.Entities;

public class FIOrganization
{
    public int Id { get; set; }
    public string? PHomeSite { get; set; }
    public string? PName { get; set; }
    public PrimaryAccount? PAccounts { get; set; }   // delete rule: nullify
}
