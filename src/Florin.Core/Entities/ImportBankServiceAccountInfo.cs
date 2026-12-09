// Auto-generated from iBank 5.0 CoreData model (clean-room port).
// Entity: ImportBankServiceAccountInfo   (original Obj-C class: IGGImportBankServiceAccountInfo)
using System;
using System.Collections.Generic;

namespace Florin.Core.Entities;

public class ImportBankServiceAccountInfo
{
    public int Id { get; set; }
    public byte[]? PAccountNumberData { get; set; }
    public string PAccountingAccountId { get; set; } = string.Empty;
    public decimal? PAvailableBalance { get; set; }
    public long PBankServiceAccountId { get; set; }
    public long PBankServiceId { get; set; }
    public long PBankServiceItemId { get; set; }
    public short? PConnectionType { get; set; }
    public DateTime PCreationTime { get; set; }
    public decimal? PCurrentBalance { get; set; }
    public DateTime? PImportSessionDate { get; set; }
    public int PImportSessionResultCode { get; set; }
    public short PImportSessionResultDomain { get; set; }
    public DateTime? PLastImportedTransactionDate { get; set; }
    public decimal? PLastPaymentAmount { get; set; }
    public DateTime? PLastPaymentDate { get; set; }
    public DateTime? PLastSuccessfulImportDate { get; set; }
    public DateTime? PModificationDate { get; set; }
    public DateTime? PNextPaymentDate { get; set; }
    public decimal? PNextPaymentMinimum { get; set; }
    public string? POFXAccountKey { get; set; }
    public short? POFXAccountKind { get; set; }
    public string? POFXApplicationId { get; set; }
    public short? POFXBankAccountType { get; set; }
    public string? POFXBranchId { get; set; }
    public string? POFXBrokerId { get; set; }
    public string? POFXClientUID { get; set; }
    public string? POFXSourceId { get; set; }
    public byte[]? PRoutingNumberData { get; set; }
    public string PUniqueID { get; set; } = string.Empty;
}
