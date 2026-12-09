using Microsoft.EntityFrameworkCore;
using Florin.Core.Entities;

namespace Florin.Core;

/// <summary>EF Core context for the ported iBank 5 document model (SQLite).</summary>
public class FlorinDbContext : DbContext
{
    public FlorinDbContext(DbContextOptions<FlorinDbContext> options) : base(options) { }

    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<AccountImportAttributes> AccountImportAttributes => Set<AccountImportAttributes>();
    public DbSet<BudgetPlan> BudgetPlans => Set<BudgetPlan>();
    public DbSet<BudgetPlanCategory> BudgetPlanCategories => Set<BudgetPlanCategory>();
    public DbSet<CashFlowBudget> CashFlowBudgets => Set<CashFlowBudget>();
    public DbSet<CashFlowCategory> CashFlowCategories => Set<CashFlowCategory>();
    public DbSet<CashFlowLineItem> CashFlowLineItems => Set<CashFlowLineItem>();
    public DbSet<CashFlowTransaction> CashFlowTransactions => Set<CashFlowTransaction>();
    public DbSet<Currency> Currencies => Set<Currency>();
    public DbSet<CurrencyExchangeRate> CurrencyExchangeRates => Set<CurrencyExchangeRate>();
    public DbSet<DocumentAttributes> DocumentAttributes => Set<DocumentAttributes>();
    public DbSet<FIOrganization> FIOrganizations => Set<FIOrganization>();
    public DbSet<FileAttachment> FileAttachments => Set<FileAttachment>();
    public DbSet<Forecast> Forecasts => Set<Forecast>();
    public DbSet<ForecastItem> ForecastItems => Set<ForecastItem>();
    public DbSet<ImportBankServiceAccountInfo> ImportBankServiceAccountInfos => Set<ImportBankServiceAccountInfo>();
    public DbSet<LineItem> LineItems => Set<LineItem>();
    public DbSet<LineItemSource> LineItemSources => Set<LineItemSource>();
    public DbSet<LineItemTemplate> LineItemTemplates => Set<LineItemTemplate>();
    public DbSet<LoanDetails> LoanDetails => Set<LoanDetails>();
    public DbSet<MatchTemplate> MatchTemplates => Set<MatchTemplate>();
    public DbSet<OFXPayee> OFXPayees => Set<OFXPayee>();
    public DbSet<OFXPayment> OFXPayments => Set<OFXPayment>();
    public DbSet<OFXPaymentAccountInfo> OFXPaymentAccountInfos => Set<OFXPaymentAccountInfo>();
    public DbSet<OFXPaymentSchedule> OFXPaymentSchedules => Set<OFXPaymentSchedule>();
    public DbSet<OFXPaymentService> OFXPaymentServices => Set<OFXPaymentService>();
    public DbSet<Payee> Payees => Set<Payee>();
    public DbSet<PayeeAccountDescriptor> PayeeAccountDescriptors => Set<PayeeAccountDescriptor>();
    public DbSet<PayeeInfo> PayeeInfos => Set<PayeeInfo>();
    public DbSet<Price> Prices => Set<Price>();
    public DbSet<PrintCheck> PrintChecks => Set<PrintCheck>();
    public DbSet<RecurringTransaction> RecurringTransactions => Set<RecurringTransaction>();
    public DbSet<Report> Reports => Set<Report>();
    public DbSet<ReportAccountItem> ReportAccountItems => Set<ReportAccountItem>();
    public DbSet<ReportCategoryItem> ReportCategoryItems => Set<ReportCategoryItem>();
    public DbSet<Security> Securities => Set<Security>();
    public DbSet<SecurityLineItem> SecurityLineItems => Set<SecurityLineItem>();
    public DbSet<Statement> Statements => Set<Statement>();
    public DbSet<SyncedDevice> SyncedDevices => Set<SyncedDevice>();
    public DbSet<SyncedEntityTracker> SyncedEntityTrackers => Set<SyncedEntityTracker>();
    public DbSet<Transaction> Transactions => Set<Transaction>();
    public DbSet<TransactionTemplate> TransactionTemplates => Set<TransactionTemplate>();
    public DbSet<TransactionType> TransactionTypes => Set<TransactionType>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        // Table-per-hierarchy for the inheritance families:
        //   Category : Account
        //   GroupAccount : PrimaryAccount
        //   ImportSourceMatchTemplate : MatchTemplate
        //   PayeeMatchTemplate : MatchTemplate
        //   PredicateMatchTemplate : MatchTemplate
        //   PrimaryAccount : Account
        //   ScheduleMatchTemplate : MatchTemplate
        //   SmartAccount : PrimaryAccount
        //   StatementFileAttachment : FileAttachment
        //   TransactionFileAttachment : FileAttachment
        base.OnModelCreating(b);
    }
}
