using System.Security.Cryptography;
using HackathonApi.Models;

namespace HackathonApi.Services;

/// <summary>
/// Builds a realistic Savings + Current account pair with INR transactions.
/// Each account's BalanceAfter values chain correctly and the last one equals the account Balance.
/// </summary>
public static class DemoData
{
    private sealed record Template(string Description, TransactionType Type, decimal Min, decimal Max);

    private static readonly Template[] SavingsTemplates =
    [
        new("NEFT - Salary credit", TransactionType.Credit, 45_000m, 95_000m),
        new("Interest credit", TransactionType.Credit, 150m, 1_200m),
        new("UPI - Swiggy", TransactionType.Debit, 180m, 950m),
        new("UPI - Zomato", TransactionType.Debit, 200m, 1_100m),
        new("UPI - BigBasket groceries", TransactionType.Debit, 800m, 4_500m),
        new("ATM cash withdrawal", TransactionType.Debit, 2_000m, 10_000m),
        new("Electricity bill - BESCOM", TransactionType.Debit, 900m, 3_200m),
        new("Mobile recharge - Jio", TransactionType.Debit, 239m, 999m),
        new("IMPS from friend", TransactionType.Credit, 500m, 5_000m),
        new("Amazon Pay - shopping", TransactionType.Debit, 450m, 6_000m),
        new("SIP - Mutual fund", TransactionType.Debit, 2_000m, 10_000m),
    ];

    private static readonly Template[] CurrentTemplates =
    [
        new("NEFT - Client payment received", TransactionType.Credit, 25_000m, 2_50_000m),
        new("RTGS - Invoice settlement", TransactionType.Credit, 1_00_000m, 4_00_000m),
        new("Office rent payment", TransactionType.Debit, 25_000m, 80_000m),
        new("GST payment", TransactionType.Debit, 8_000m, 45_000m),
        new("Vendor payment - NEFT", TransactionType.Debit, 10_000m, 1_20_000m),
        new("Salary payout - staff", TransactionType.Debit, 30_000m, 1_50_000m),
        new("Cloud hosting - AWS", TransactionType.Debit, 3_000m, 25_000m),
        new("Bank charges", TransactionType.Debit, 59m, 590m),
    ];

    public static List<Account> CreateAccounts()
    {
        var now = DateTime.UtcNow;
        return
        [
            CreateAccount(AccountType.Savings, opening: Range(25_000m, 1_50_000m), SavingsTemplates, now),
            CreateAccount(AccountType.Current, opening: Range(2_00_000m, 8_00_000m), CurrentTemplates, now)
        ];
    }

    private static Account CreateAccount(AccountType type, decimal opening, Template[] templates, DateTime now)
    {
        var count = Random.Shared.Next(5, 9); // 5-8 transactions

        // Distinct random times within the last 30 days, oldest first.
        var dates = Enumerable.Range(0, count)
            .Select(_ => now.AddMinutes(-Random.Shared.Next(60, 30 * 24 * 60)))
            .Order()
            .ToList();

        var balance = opening;
        var transactions = new List<Transaction>(count);
        foreach (var date in dates)
        {
            var t = templates[Random.Shared.Next(templates.Length)];
            var amount = Range(t.Min, t.Max);
            var txType = t.Type;

            // Never let a debit overdraw the account; turn it into a smaller debit or skip to a credit.
            if (txType == TransactionType.Debit && amount > balance - 1_000m)
            {
                amount = Math.Round(Math.Max(balance - 1_000m, 0m) * 0.3m, 2);
                if (amount < 1m)
                {
                    t = templates.First(x => x.Type == TransactionType.Credit);
                    amount = Range(t.Min, t.Max);
                    txType = TransactionType.Credit;
                }
            }

            balance += txType == TransactionType.Credit ? amount : -amount;
            transactions.Add(new Transaction
            {
                Date = date,
                Description = t.Description,
                Amount = amount,
                Type = txType,
                BalanceAfter = balance
            });
        }

        return new Account
        {
            AccountNumber = NewAccountNumber(),
            AccountType = type,
            Balance = balance,
            Currency = "INR",
            CreatedAt = dates[0].AddDays(-1),
            Transactions = transactions
        };
    }

    private static decimal Range(decimal min, decimal max) =>
        Math.Round(min + (decimal)Random.Shared.NextDouble() * (max - min), 2);

    /// <summary>12-digit account number, first digit non-zero.</summary>
    private static string NewAccountNumber() =>
        RandomNumberGenerator.GetInt32(1, 10).ToString()
        + RandomNumberGenerator.GetInt32(0, 1_000_000).ToString("D6")
        + RandomNumberGenerator.GetInt32(0, 100_000).ToString("D5");
}
