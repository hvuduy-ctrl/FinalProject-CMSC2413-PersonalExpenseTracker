
namespace PersonalExpenseTracker.Models;

public sealed class Income : Transaction
{
    public Income(int id, string description,
        decimal amount, DateTime occurredOn)
        : base(id, description, amount, occurredOn)
    {
    }

    public override string Type => "Income";

    public override decimal SignedAmount => Amount;
}
