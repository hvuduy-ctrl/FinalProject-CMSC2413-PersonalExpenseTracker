namespace PersonalExpenseTracker
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblDescription = new Label();
            txtDescription = new TextBox();
            lblAmount = new Label();
            txtAmount = new TextBox();
            lblType = new Label();
            cmbType = new ComboBox();
            btnAdd = new Button();
            btnDelete = new Button();
            dgvTransactions = new DataGridView();
            lblIncome = new Label();
            lblExpense = new Label();
            lblBalance = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvTransactions).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitle.ForeColor = Color.FromArgb(23, 43, 77);
            lblTitle.Location = new Point(14, 21);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(430, 40);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "PERSONAL EXPENSE TRACKER";
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.ForeColor = Color.FromArgb(71, 85, 105);
            lblDescription.Location = new Point(14, 71);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(100, 23);
            lblDescription.TabIndex = 1;
            lblDescription.Text = "Description:";
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(14, 98);
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(140, 30);
            txtDescription.TabIndex = 3;
            // 
            // lblAmount
            // 
            lblAmount.AutoSize = true;
            lblAmount.ForeColor = Color.FromArgb(71, 85, 105);
            lblAmount.Location = new Point(318, 70);
            lblAmount.Name = "lblAmount";
            lblAmount.Size = new Size(76, 23);
            lblAmount.TabIndex = 4;
            lblAmount.Text = "Amount:";
            // 
            // txtAmount
            // 
            txtAmount.Location = new Point(318, 98);
            txtAmount.Name = "txtAmount";
            txtAmount.Size = new Size(140, 30);
            txtAmount.TabIndex = 5;
            // 
            // lblType
            // 
            lblType.AutoSize = true;
            lblType.ForeColor = Color.FromArgb(71, 85, 105);
            lblType.Location = new Point(660, 70);
            lblType.Name = "lblType";
            lblType.Size = new Size(49, 23);
            lblType.TabIndex = 6;
            lblType.Text = "Type:";
            // 
            // cmbType
            // 
            cmbType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbType.FormattingEnabled = true;
            cmbType.Location = new Point(660, 97);
            cmbType.Name = "cmbType";
            cmbType.Size = new Size(169, 31);
            cmbType.TabIndex = 7;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(37, 99, 235);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(14, 164);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(106, 33);
            btnAdd.TabIndex = 8;
            btnAdd.Text = "Add Transaction";
            btnAdd.UseVisualStyleBackColor = false;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(220, 53, 69);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(159, 164);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(106, 33);
            btnDelete.TabIndex = 9;
            btnDelete.Text = "Delete Selected";
            btnDelete.UseVisualStyleBackColor = false;
            // 
            // dgvTransactions
            // 
            dgvTransactions.AllowUserToAddRows = false;
            dgvTransactions.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTransactions.BackgroundColor = Color.White;
            dgvTransactions.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTransactions.Location = new Point(14, 229);
            dgvTransactions.MultiSelect = false;
            dgvTransactions.Name = "dgvTransactions";
            dgvTransactions.ReadOnly = true;
            dgvTransactions.RowHeadersWidth = 51;
            dgvTransactions.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTransactions.Size = new Size(999, 346);
            dgvTransactions.TabIndex = 10;
            // 
            // lblIncome
            // 
            lblIncome.AutoSize = true;
            lblIncome.ForeColor = Color.FromArgb(22, 163, 74);
            lblIncome.Location = new Point(14, 599);
            lblIncome.Name = "lblIncome";
            lblIncome.Size = new Size(116, 23);
            lblIncome.TabIndex = 11;
            lblIncome.Text = "Income: $0.00";
            // 
            // lblExpense
            // 
            lblExpense.AutoSize = true;
            lblExpense.ForeColor = Color.FromArgb(220, 53, 69);
            lblExpense.Location = new Point(214, 599);
            lblExpense.Name = "lblExpense";
            lblExpense.Size = new Size(128, 23);
            lblExpense.TabIndex = 12;
            lblExpense.Text = "Expenses: $0.00";
            // 
            // lblBalance
            // 
            lblBalance.AutoSize = true;
            lblBalance.ForeColor = Color.FromArgb(37, 99, 235);
            lblBalance.Location = new Point(465, 599);
            lblBalance.Name = "lblBalance";
            lblBalance.Size = new Size(118, 23);
            lblBalance.TabIndex = 13;
            lblBalance.Text = "Balance: $0.00";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 246, 251);
            ClientSize = new Size(1026, 668);
            Controls.Add(lblBalance);
            Controls.Add(lblExpense);
            Controls.Add(lblIncome);
            Controls.Add(dgvTransactions);
            Controls.Add(btnDelete);
            Controls.Add(btnAdd);
            Controls.Add(cmbType);
            Controls.Add(lblType);
            Controls.Add(txtAmount);
            Controls.Add(lblAmount);
            Controls.Add(txtDescription);
            Controls.Add(lblDescription);
            Controls.Add(lblTitle);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Personal Expense Tracker";
            ((System.ComponentModel.ISupportInitialize)dgvTransactions).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private Label lblDescription;
        private Label label3;
        private TextBox txtDescription;
        private Label lblAmount;
        private TextBox txtAmount;
        private Label lblType;
        private ComboBox cmbType;
        private Button btnAdd;
        private Button btnDelete;
        private DataGridView dgvTransactions;
        private Label lblIncome;
        private Label lblExpense;
        private Label lblBalance;
        private Label label1;
        private Label label2;
        private Label label4;
        private Label label5;
    }
}
