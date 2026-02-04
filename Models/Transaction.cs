namespace BudgetTracker.Models;

public sealed class Transaction
{
    public Guid Id { get; init; }
    public DateTime Timestamp { get; init; }
    public TransactionType Type { get; init; }
    public string Description { get; init; } = "";
    public decimal Amount { get; init; }
    public DateOnly Date { get; init; }
}
