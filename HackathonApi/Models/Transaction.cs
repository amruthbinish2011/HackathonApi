namespace HackathonApi.Models;

public enum TransactionType
{
    Credit,
    Debit
}

public class Transaction
{
    public int Id { get; set; }
    public int AccountId { get; set; }
    public Account Account { get; set; } = null!;
    public DateTime Date { get; set; }
    public string Description { get; set; } = string.Empty;

    /// <summary>Always positive; <see cref="Type"/> gives the direction.</summary>
    public decimal Amount { get; set; }

    public TransactionType Type { get; set; }
    public decimal BalanceAfter { get; set; }
}
