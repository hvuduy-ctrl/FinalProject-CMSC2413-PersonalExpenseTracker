
using Microsoft.Data.Sqlite;
using PersonalExpenseTracker.Models;
using System.Globalization;

namespace PersonalExpenseTracker.Data;

public class TransactionRepository
{
    private readonly string _connectionString;

    public TransactionRepository()
    {
        string folder = Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData),
            "PersonalExpenseTracker");

        Directory.CreateDirectory(folder);

        string dbPath = Path.Combine(folder, "expenses.db");
        _connectionString = $"Data Source={dbPath}";

        CreateDatabase();
    }

    private void CreateDatabase()
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var command = connection.CreateCommand();

        command.CommandText = """
            CREATE TABLE IF NOT EXISTS Transactions (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Description TEXT NOT NULL,
                AmountCents INTEGER NOT NULL,
                Type TEXT NOT NULL,
                OccurredOn TEXT NOT NULL
            );
            """;

        command.ExecuteNonQuery();
    }

    public void Add(Transaction transaction)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var command = connection.CreateCommand();

        command.CommandText = """
            INSERT INTO Transactions
            (Description, AmountCents, Type, OccurredOn)
            VALUES ($description, $amount, $type, $date);
            """;

        command.Parameters.AddWithValue(
            "$description", transaction.Description);

        command.Parameters.AddWithValue(
            "$amount", (long)(transaction.Amount * 100m));

        command.Parameters.AddWithValue(
            "$type", transaction.Type);

        command.Parameters.AddWithValue(
            "$date", transaction.OccurredOn.ToString(
                "yyyy-MM-dd", CultureInfo.InvariantCulture));

        command.ExecuteNonQuery();
    }

    public List<Transaction> GetAll()
    {
        var transactions = new List<Transaction>();

        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var command = connection.CreateCommand();

        command.CommandText = """
            SELECT Id, Description, AmountCents, Type, OccurredOn
            FROM Transactions
            ORDER BY Id ASC;
            """;

        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            int id = checked((int)reader.GetInt64(0));
            string description = reader.GetString(1);
            decimal amount = reader.GetInt64(2) / 100m;
            string type = reader.GetString(3);

            DateTime date = DateTime.ParseExact(
                reader.GetString(4),
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture);

            Transaction transaction = type switch
            {
                "Income" => new Income(id, description, amount, date),
                "Expense" => new Expense(id, description, amount, date),
                _ => throw new InvalidDataException(
                    "Unknown transaction type.")
            };

            transactions.Add(transaction);
        }

        return transactions;
    }

    public void Delete(int id)
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var command = connection.CreateCommand();

        command.CommandText =
            "DELETE FROM Transactions WHERE Id = $id;";

        command.Parameters.AddWithValue("$id", id);
        command.ExecuteNonQuery();
    }
}
