
namespace PersonalExpenseTracker.Models;

public sealed class Expense : Transaction
{
    public Expense(int id, string description,
        decimal amount, DateTime occurredOn)
        : base(id, description, amount, occurredOn)
    {
    }

    public override string Type => "Expense";

    public override decimal SignedAmount => -Amount;
}
