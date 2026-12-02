
namespace PersonalExpenseTracker.Models;

public abstract class Transaction
{
    public int Id { get; }
    public string Description { get; }
    public decimal Amount { get; }
    public DateTime OccurredOn { get; }

    protected Transaction(int id, string description,
        decimal amount, DateTime occurredOn)
    {
        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Description is required.");

        if (amount < 0.01m || amount > 1_000_000m)
            throw new ArgumentOutOfRangeException(nameof(amount));

        Id = id;
        Description = description.Trim();
        Amount = decimal.Round(amount, 2);
        OccurredOn = occurredOn.Date;
    }

    public abstract string Type { get; }
    public abstract decimal SignedAmount { get; }
}
