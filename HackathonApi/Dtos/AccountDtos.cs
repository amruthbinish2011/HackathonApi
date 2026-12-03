namespace HackathonApi.Dtos;

public record AccountSummaryResponse(
    string CustomerName,
    decimal TotalBalance,
    string Currency,
    IReadOnlyList<AccountDto> Accounts,
    IReadOnlyList<TransactionDto> RecentTransactions);

public record AccountDto(
    int Id,
    string AccountNumber,
    string AccountType,
    decimal Balance,
    string Currency);

public record TransactionDto(
    int Id,
    string AccountNumber,
    DateTime Date,
    string Description,
    decimal Amount,
    string Type,
    decimal BalanceAfter);
