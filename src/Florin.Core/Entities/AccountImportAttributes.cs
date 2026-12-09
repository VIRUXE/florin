// Auto-generated from iBank 5.0 CoreData model (clean-room port).
// Entity: AccountImportAttributes   (original Obj-C class: AccountImportAttributes)
using System;
using System.Collections.Generic;

namespace Florin.Core.Entities;

public class AccountImportAttributes
{
    public int Id { get; set; }
    public string? AccountID { get; set; }
    public bool? ApplyMemorizedInfo { get; set; }
    public byte[]? Attibutes { get; set; }
    public string? BankID { get; set; }
    public string? CsvCustomDateFormat { get; set; }
    public byte[]? CsvImportOrder { get; set; }
    public string? OfxAddress { get; set; }
    public string? Password { get; set; }
    public string? QifCustomDateFormat { get; set; }
    public string? SeparatorString { get; set; }
    public byte[]? TableColumns { get; set; }
    public string? UserKey { get; set; }
}
