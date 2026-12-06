using SysnetMoney.Entities.Accounts;
using SysnetMoney.Entities.Budgets;
using SysnetMoney.Entities.Categories;
using SysnetMoney.Entities.Payees;
using SysnetMoney.Entities.Scheduled;
using SysnetMoney.Entities.Transactions;

namespace SysnetMoney.Types.Backups;

public sealed record LocalBackupPayloadDto(
    int SchemaVersion,
    DateTime ExportedAtUtc,
    string AppName,
    IReadOnlyList<Account> Accounts,
    IReadOnlyList<Category> Categories,
    IReadOnlyList<Payee> Payees,
    IReadOnlyList<Transaction> Transactions,
    IReadOnlyList<ScheduledTransaction> ScheduledTransactions,
    IReadOnlyList<Budget> Budgets
);

public sealed record BackupImportResultDto(
    bool Success,
    string Message,
    int AccountsImported,
    int CategoriesImported,
    int PayeesImported,
    int TransactionsImported,
    int ScheduledImported,
    int BudgetsImported
);