// Form1.cs
// Main form logic: event handlers, validation, summary refresh, and grid refresh.
// UI state is kept strictly separate from data via RefreshSummary() and RefreshGrid().

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace PersonalFinanceTracker
{
    public partial class Form1 : Form
    {
        // ── In-memory data store ──────────────────────────────────────────────
        // All transactions live here; no database or file I/O is used.
        private readonly List<Transaction> _transactions = new List<Transaction>();

        // ─────────────────────────────────────────────────────────────────────
        // FORM LOAD
        // ─────────────────────────────────────────────────────────────────────
        public Form1()
        {
            InitializeComponent();

            // Wire the CellFormatting event so the Type column gets colour-coded.
            dgvTransactions.CellFormatting += DgvTransactions_CellFormatting;

            // Initialise summary to zeroes on startup.
            RefreshSummary();
        }

        // ─────────────────────────────────────────────────────────────────────
        // ADD TRANSACTION HANDLER
        // Validates all inputs, creates a Transaction, appends it to the list,
        // refreshes the grid and summary, then clears the entry fields.
        // ─────────────────────────────────────────────────────────────────────
        private void btnAdd_Click(object sender, EventArgs e)
        {
            // ── Step 1: Validate Amount ───────────────────────────────────────
            decimal amount;
            if (!decimal.TryParse(txtAmount.Text.Trim(), out amount))
            {
                MessageBox.Show(
                    "Please enter a valid numeric amount.",
                    "Invalid Amount",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtAmount.Focus();
                return;
            }

            if (amount <= 0)
            {
                MessageBox.Show(
                    "Amount must be greater than zero.",
                    "Invalid Amount",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtAmount.Focus();
                return;
            }

            // ── Step 2: Validate Category ─────────────────────────────────────
            if (cboCategory.SelectedIndex < 0)
            {
                MessageBox.Show(
                    "Please select a category.",
                    "Category Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                cboCategory.Focus();
                return;
            }

            // ── Step 3: Validate Transaction Type (Income / Expense) ──────────
            if (!rdoIncome.Checked && !rdoExpense.Checked)
            {
                MessageBox.Show(
                    "Please select a transaction type: Income or Expense.",
                    "Type Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            // ── Step 4: Build the Transaction object and add to list ──────────
            string type     = rdoIncome.Checked ? "Income" : "Expense";
            string category = cboCategory.SelectedItem.ToString();
            DateTime date   = dtpDate.Value.Date;
            string notes    = txtNotes.Text.Trim();

            var transaction = new Transaction(date, type, category, amount, notes);
            _transactions.Add(transaction);

            // ── Step 5: Refresh UI ────────────────────────────────────────────
            RefreshGrid();
            RefreshSummary();

            // ── Step 6: Clear input fields for next entry ─────────────────────
            ClearInputFields();
        }

        // ─────────────────────────────────────────────────────────────────────
        // DELETE SELECTED HANDLER
        // Removes the highlighted row from both the DataGridView and the list.
        // Gracefully handles the "nothing selected" edge case.
        // ─────────────────────────────────────────────────────────────────────
        private void btnDelete_Click(object sender, EventArgs e)
        {
            // Guard: no row selected
            if (dgvTransactions.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Please select a transaction row to delete.",
                    "No Selection",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            // The selected row index maps directly to the _transactions list
            // because we always rebuild the DataSource from the full list in order.
            int selectedIndex = dgvTransactions.SelectedRows[0].Index;

            if (selectedIndex < 0 || selectedIndex >= _transactions.Count)
                return; // Defensive: index out of range (should never happen)

            // Remove from the in-memory list
            _transactions.RemoveAt(selectedIndex);

            // Refresh UI after deletion
            RefreshGrid();
            RefreshSummary();
        }

        // ─────────────────────────────────────────────────────────────────────
        // REFRESH GRID
        // Rebuilds the DataGridView DataSource from the current _transactions list.
        // ─────────────────────────────────────────────────────────────────────
        private void RefreshGrid()
        {
            // Rebind DataSource to trigger a full grid refresh
            dgvTransactions.DataSource = null;
            dgvTransactions.DataSource = _transactions.Select(t => new
            {
                Date     = t.Date,
                Type     = t.Type,
                Category = t.Category,
                Amount   = t.Amount,
                Notes    = t.Notes
            }).ToList();

            // Restore column formatting after rebind (DataSource = null clears it)
            if (dgvTransactions.Columns.Count >= 5)
            {
                dgvTransactions.Columns["Date"].DefaultCellStyle.Format      = "MM/dd/yyyy";
                dgvTransactions.Columns["Amount"].DefaultCellStyle.Format    = "C2";
                dgvTransactions.Columns["Amount"].DefaultCellStyle.Alignment =
                    DataGridViewContentAlignment.MiddleRight;

                dgvTransactions.Columns["Date"].FillWeight     = 80F;
                dgvTransactions.Columns["Type"].FillWeight     = 70F;
                dgvTransactions.Columns["Category"].FillWeight = 90F;
                dgvTransactions.Columns["Amount"].FillWeight   = 80F;
                dgvTransactions.Columns["Notes"].FillWeight    = 180F;

                dgvTransactions.Columns["Date"].HeaderText     = "Date";
                dgvTransactions.Columns["Type"].HeaderText     = "Type";
                dgvTransactions.Columns["Category"].HeaderText = "Category";
                dgvTransactions.Columns["Amount"].HeaderText   = "Amount";
                dgvTransactions.Columns["Notes"].HeaderText    = "Notes";
            }
        }

        // ─────────────────────────────────────────────────────────────────────
        // REFRESH SUMMARY
        // Recalculates Total Income, Total Expenses, and Net Balance from the
        // current _transactions list and updates the three summary labels.
        // Net Balance ForeColor = Red when negative, Green when zero or positive.
        // ─────────────────────────────────────────────────────────────────────
        private void RefreshSummary()
        {
            // Compute aggregates using LINQ
            decimal totalIncome  = _transactions
                .Where(t => t.Type == "Income")
                .Sum(t => t.Amount);

            decimal totalExpense = _transactions
                .Where(t => t.Type == "Expense")
                .Sum(t => t.Amount);

            decimal netBalance = totalIncome - totalExpense;

            // Update the three summary labels
            lblIncomeValue.Text  = totalIncome.ToString("C2");
            lblExpenseValue.Text = totalExpense.ToString("C2");
            lblBalanceValue.Text = netBalance.ToString("C2");

            // Color-code Net Balance: Red when negative, Green when zero or positive
            lblBalanceValue.ForeColor = netBalance < 0
                ? Color.OrangeRed
                : Color.LimeGreen;
        }

        // ─────────────────────────────────────────────────────────────────────
        // CLEAR INPUT FIELDS
        // Resets all entry controls to their default state after a successful add.
        // ─────────────────────────────────────────────────────────────────────
        private void ClearInputFields()
        {
            txtAmount.Clear();
            cboCategory.SelectedIndex = -1;
            rdoIncome.Checked  = false;
            rdoExpense.Checked = false;
            dtpDate.Value      = DateTime.Today;
            txtNotes.Clear();
            txtAmount.Focus();
        }

        // ─────────────────────────────────────────────────────────────────────
        // CELL FORMATTING — colour-code the Type column in the grid.
        // Income rows: green text; Expense rows: orange-red text.
        // ─────────────────────────────────────────────────────────────────────
        private void DgvTransactions_CellFormatting(
            object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvTransactions.Columns[e.ColumnIndex].Name == "Type"
                && e.Value != null)
            {
                e.CellStyle.ForeColor = e.Value.ToString() == "Income"
                    ? Color.LimeGreen
                    : Color.OrangeRed;
                e.CellStyle.Font = new Font(
                    dgvTransactions.Font, FontStyle.Bold);
            }
        }
    }
}
