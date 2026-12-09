// Auto-generated from iBank 5.0 CoreData model (clean-room port).
// Entity: LoanDetails   (original Obj-C class: IGGLoanDetails)
using System;
using System.Collections.Generic;

namespace Florin.Core.Entities;

public class LoanDetails
{
    public int Id { get; set; }
    public bool? PBalloonLoanFlag { get; set; }
    public bool? PCompoundingPerYear { get; set; }
    public decimal? PExtraPrincipalAmount { get; set; }
    public string? PFeeDetails { get; set; }
    public string? PInterestAndFeesRecuringTransactionID { get; set; }
    public string? PInterestCategoryID { get; set; }
    public bool? PInterestOnlyLoanFlag { get; set; }
    public decimal? PInterestRate { get; set; }
    public short? PInterestRoundingMode { get; set; }
    public string? PLoanAccountID { get; set; }
    public decimal? PMinimumPrincipalAndInterest { get; set; }
    public short? PPayOffPaymentDue { get; set; }
    public string? PPaymentAccountID { get; set; }
    public DateTime? PPaymentDate { get; set; }
    public string? PPaymentRecuringTransactionID { get; set; }
    public short? PPaymentsPerYear { get; set; }
    public DateTime? PSemiMonthlyPaymentDate { get; set; }
    public bool? PVariableRateLoanFlag { get; set; }
}
