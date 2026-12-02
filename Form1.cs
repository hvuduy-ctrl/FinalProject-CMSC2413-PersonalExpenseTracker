
using PersonalExpenseTracker.Data;
using PersonalExpenseTracker.Models;
using System.Globalization;

namespace PersonalExpenseTracker;

public partial class Form1 : Form
{
    private readonly TransactionRepository _repository;

    public Form1()
    {
        InitializeComponent();

        ApplyModernStyle();

        _repository = new TransactionRepository();

        // Set up transaction types
        cmbType.Items.Clear();
        cmbType.Items.AddRange(new object[]
        {
            "Income",
            "Expense"
        });
        cmbType.SelectedIndex = 0;
        cmbType.DropDownStyle = ComboBoxStyle.DropDownList;

        // Set up the transaction table
        dgvTransactions.ReadOnly = true;
        dgvTransactions.SelectionMode =
            DataGridViewSelectionMode.FullRowSelect;
        dgvTransactions.MultiSelect = false;
        dgvTransactions.AllowUserToAddRows = false;
        dgvTransactions.AutoSizeColumnsMode =
            DataGridViewAutoSizeColumnsMode.Fill;

        // Register button click events
        btnAdd.Click += BtnAdd_Click;
        btnDelete.Click += BtnDelete_Click;

        RefreshTransactions();
    }

    private void BtnAdd_Click(object? sender, EventArgs e)
    {
        string description = txtDescription.Text.Trim();

        if (string.IsNullOrWhiteSpace(description))
        {
            MessageBox.Show("Please enter a description.");
            return;
        }

        if (!decimal.TryParse(
                txtAmount.Text,
                NumberStyles.Number,
                CultureInfo.CurrentCulture,
                out decimal amount)
            || amount < 0.01m
            || amount > 1_000_000m)
        {
            MessageBox.Show("Please enter a valid amount.");
            return;
        }

        string? type = cmbType.SelectedItem?.ToString();

        if (type != "Income" && type != "Expense")
        {
            MessageBox.Show("Please select a type.");
            return;
        }

        Transaction transaction;

        if (type == "Income")
        {
            transaction = new Income(
                0, description, amount, DateTime.Today);
        }
        else
        {
            transaction = new Expense(
                0, description, amount, DateTime.Today);
        }

        try
        {
            _repository.Add(transaction);

            txtDescription.Clear();
            txtAmount.Clear();
            cmbType.SelectedIndex = 0;

            RefreshTransactions();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Error saving transaction: " + ex.Message);
        }
    }

    private void BtnDelete_Click(object? sender, EventArgs e)
    {
        if (dgvTransactions.SelectedRows.Count == 0)
        {
            MessageBox.Show("Please select a transaction.");
            return;
        }

        int id = Convert.ToInt32(
            dgvTransactions.SelectedRows[0].Cells["Id"].Value);

        DialogResult result = MessageBox.Show(
            "Delete this transaction?",
            "Confirm Delete",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (result != DialogResult.Yes)
            return;

        try
        {
            _repository.Delete(id);
            RefreshTransactions();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Error deleting transaction: " + ex.Message);
        }
    }

    private void RefreshTransactions()
    {
        List<Transaction> transactions = _repository.GetAll();

        dgvTransactions.DataSource = null;

        dgvTransactions.DataSource = transactions.Select(t => new
        {
            t.Id,
            t.Description,
            t.Type,
            Amount = t.Amount.ToString("N2"),
            Date = t.OccurredOn.ToString("MM-dd-yyyy")
        }).ToList();

        decimal totalIncome = transactions
            .OfType<Income>()
            .Sum(t => t.Amount);

        decimal totalExpense = transactions
            .OfType<Expense>()
            .Sum(t => t.Amount);

        decimal balance = transactions
            .Sum(t => t.SignedAmount);

        lblIncome.Text = $"Income: {totalIncome:C2}";
        lblExpense.Text = $"Expenses: {totalExpense:C2}";
        lblBalance.Text = $"Balance: {balance:C2}";

        dgvTransactions.ClearSelection();
    }

    private void ApplyModernStyle()
    {
        // Form
        BackColor = Color.FromArgb(243, 246, 251);
        Font = new Font("Segoe UI", 10);

        // Title
        lblTitle.Font = new Font(
            "Segoe UI", 17, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(23, 43, 77);

        // Input fields
        txtDescription.Font = new Font("Segoe UI", 10);
        txtAmount.Font = new Font("Segoe UI", 10);
        cmbType.Font = new Font("Segoe UI", 10);

        // Add button
        btnAdd.Text = "+ Add";
        btnAdd.BackColor = Color.FromArgb(37, 99, 235);
        btnAdd.ForeColor = Color.White;
        btnAdd.FlatStyle = FlatStyle.Flat;
        btnAdd.FlatAppearance.BorderSize = 0;
        btnAdd.Font = new Font(
            "Segoe UI", 10, FontStyle.Bold);

        // Delete button
        btnDelete.Text = "Delete";
        btnDelete.BackColor = Color.FromArgb(220, 53, 69);
        btnDelete.ForeColor = Color.White;
        btnDelete.FlatStyle = FlatStyle.Flat;
        btnDelete.FlatAppearance.BorderSize = 0;
        btnDelete.Font = new Font(
            "Segoe UI", 10, FontStyle.Bold);

        // DataGridView
        dgvTransactions.BackgroundColor = Color.White;
        dgvTransactions.BorderStyle = BorderStyle.None;
        dgvTransactions.EnableHeadersVisualStyles = false;
        dgvTransactions.RowHeadersVisible = false;
        dgvTransactions.RowTemplate.Height = 32;

        dgvTransactions.ColumnHeadersHeight = 38;
        dgvTransactions.ColumnHeadersHeightSizeMode =
            DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

        dgvTransactions.ColumnHeadersDefaultCellStyle.BackColor =
            Color.FromArgb(23, 43, 77);
        dgvTransactions.ColumnHeadersDefaultCellStyle.ForeColor =
            Color.White;
        dgvTransactions.ColumnHeadersDefaultCellStyle.Font =
            new Font("Segoe UI", 10, FontStyle.Bold);

        dgvTransactions.DefaultCellStyle.BackColor = Color.White;
        dgvTransactions.DefaultCellStyle.ForeColor =
            Color.FromArgb(30, 41, 59);
        dgvTransactions.DefaultCellStyle.SelectionBackColor =
            Color.FromArgb(219, 234, 254);
        dgvTransactions.DefaultCellStyle.SelectionForeColor =
            Color.FromArgb(23, 43, 77);

        dgvTransactions.AlternatingRowsDefaultCellStyle.BackColor =
            Color.FromArgb(248, 250, 252);

        dgvTransactions.GridColor =
            Color.FromArgb(226, 232, 240);

        // Summary labels
        lblIncome.ForeColor = Color.FromArgb(22, 163, 74);
        lblExpense.ForeColor = Color.FromArgb(220, 53, 69);
        lblBalance.ForeColor = Color.FromArgb(37, 99, 235);

        lblIncome.Font =
            new Font("Segoe UI", 10, FontStyle.Bold);
        lblExpense.Font =
            new Font("Segoe UI", 10, FontStyle.Bold);
        lblBalance.Font =
            new Font("Segoe UI", 10, FontStyle.Bold);
    }

}
