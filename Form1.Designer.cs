// Form1.Designer.cs
// All controls are explicitly defined here so the form compiles
// without needing the Visual Studio Designer.

using System;
using System.Drawing;
using System.Windows.Forms;

namespace PersonalFinanceTracker
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        // ── Summary Panel controls ────────────────────────────────────────────
        private Panel    pnlSummary;
        private Label    lblIncomeTitle;
        private Label    lblIncomeValue;
        private Label    lblExpenseTitle;
        private Label    lblExpenseValue;
        private Label    lblBalanceTitle;
        private Label    lblBalanceValue;

        // ── Entry Panel controls ──────────────────────────────────────────────
        private Panel       pnlEntry;
        private Label       lblAmount;
        private TextBox     txtAmount;
        private Label       lblCategory;
        private ComboBox    cboCategory;
        private GroupBox    grpType;
        private RadioButton rdoIncome;
        private RadioButton rdoExpense;
        private Label       lblDate;
        private DateTimePicker dtpDate;
        private Label       lblNotes;
        private TextBox     txtNotes;
        private Button      btnAdd;

        // ── Grid & Delete controls ────────────────────────────────────────────
        private DataGridView dgvTransactions;
        private Button       btnDelete;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            // ── Instantiate all controls ──────────────────────────────────────
            this.components      = new System.ComponentModel.Container();
            this.pnlSummary      = new Panel();
            this.lblIncomeTitle  = new Label();
            this.lblIncomeValue  = new Label();
            this.lblExpenseTitle = new Label();
            this.lblExpenseValue = new Label();
            this.lblBalanceTitle = new Label();
            this.lblBalanceValue = new Label();

            this.pnlEntry    = new Panel();
            this.lblAmount   = new Label();
            this.txtAmount   = new TextBox();
            this.lblCategory = new Label();
            this.cboCategory = new ComboBox();
            this.grpType     = new GroupBox();
            this.rdoIncome   = new RadioButton();
            this.rdoExpense  = new RadioButton();
            this.lblDate     = new Label();
            this.dtpDate     = new DateTimePicker();
            this.lblNotes    = new Label();
            this.txtNotes    = new TextBox();
            this.btnAdd      = new Button();

            this.dgvTransactions = new DataGridView();
            this.btnDelete       = new Button();

            // Suspend layout for clean construction
            this.SuspendLayout();
            this.pnlSummary.SuspendLayout();
            this.pnlEntry.SuspendLayout();
            this.grpType.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTransactions)).BeginInit();

            // ════════════════════════════════════════════════════════════════════
            // SUMMARY PANEL  (top strip, full width, height 90)
            // ════════════════════════════════════════════════════════════════════
            this.pnlSummary.BackColor = Color.FromArgb(30, 30, 45);
            this.pnlSummary.Bounds    = new Rectangle(0, 0, 900, 90);
            this.pnlSummary.Name      = "pnlSummary";

            this.lblIncomeTitle.Text      = "TOTAL INCOME";
            this.lblIncomeTitle.ForeColor = Color.LightGray;
            this.lblIncomeTitle.Font      = new Font("Segoe UI", 9F);
            this.lblIncomeTitle.Bounds    = new Rectangle(40, 12, 200, 20);
            this.lblIncomeTitle.Name      = "lblIncomeTitle";

            this.lblIncomeValue.Text      = "$0.00";
            this.lblIncomeValue.ForeColor = Color.LimeGreen;
            this.lblIncomeValue.Font      = new Font("Segoe UI", 18F, FontStyle.Bold);
            this.lblIncomeValue.Bounds    = new Rectangle(40, 32, 220, 45);
            this.lblIncomeValue.Name      = "lblIncomeValue";

            this.lblExpenseTitle.Text      = "TOTAL EXPENSES";
            this.lblExpenseTitle.ForeColor = Color.LightGray;
            this.lblExpenseTitle.Font      = new Font("Segoe UI", 9F);
            this.lblExpenseTitle.Bounds    = new Rectangle(320, 12, 200, 20);
            this.lblExpenseTitle.Name      = "lblExpenseTitle";

            this.lblExpenseValue.Text      = "$0.00";
            this.lblExpenseValue.ForeColor = Color.OrangeRed;
            this.lblExpenseValue.Font      = new Font("Segoe UI", 18F, FontStyle.Bold);
            this.lblExpenseValue.Bounds    = new Rectangle(320, 32, 220, 45);
            this.lblExpenseValue.Name      = "lblExpenseValue";

            this.lblBalanceTitle.Text      = "NET BALANCE";
            this.lblBalanceTitle.ForeColor = Color.LightGray;
            this.lblBalanceTitle.Font      = new Font("Segoe UI", 9F);
            this.lblBalanceTitle.Bounds    = new Rectangle(620, 12, 200, 20);
            this.lblBalanceTitle.Name      = "lblBalanceTitle";

            this.lblBalanceValue.Text      = "$0.00";
            this.lblBalanceValue.ForeColor = Color.LimeGreen;
            this.lblBalanceValue.Font      = new Font("Segoe UI", 18F, FontStyle.Bold);
            this.lblBalanceValue.Bounds    = new Rectangle(620, 32, 250, 45);
            this.lblBalanceValue.Name      = "lblBalanceValue";

            this.pnlSummary.Controls.AddRange(new Control[]
            {
                this.lblIncomeTitle,  this.lblIncomeValue,
                this.lblExpenseTitle, this.lblExpenseValue,
                this.lblBalanceTitle, this.lblBalanceValue
            });

            // ════════════════════════════════════════════════════════════════════
            // ENTRY PANEL  (left column, below summary, 280 wide)
            // ════════════════════════════════════════════════════════════════════
            this.pnlEntry.BackColor = Color.FromArgb(40, 40, 58);
            this.pnlEntry.Bounds    = new Rectangle(0, 90, 280, 510);
            this.pnlEntry.Name      = "pnlEntry";

            this.lblAmount.Text      = "Amount ($)";
            this.lblAmount.ForeColor = Color.LightGray;
            this.lblAmount.Font      = new Font("Segoe UI", 9F);
            this.lblAmount.Bounds    = new Rectangle(15, 18, 240, 18);
            this.lblAmount.Name      = "lblAmount";

            this.txtAmount.BackColor   = Color.FromArgb(55, 55, 75);
            this.txtAmount.ForeColor   = Color.White;
            this.txtAmount.Font        = new Font("Segoe UI", 10F);
            this.txtAmount.Bounds      = new Rectangle(15, 38, 248, 28);
            this.txtAmount.Name        = "txtAmount";
            this.txtAmount.BorderStyle = BorderStyle.FixedSingle;

            this.lblCategory.Text      = "Category";
            this.lblCategory.ForeColor = Color.LightGray;
            this.lblCategory.Font      = new Font("Segoe UI", 9F);
            this.lblCategory.Bounds    = new Rectangle(15, 80, 240, 18);
            this.lblCategory.Name      = "lblCategory";

            this.cboCategory.BackColor     = Color.FromArgb(55, 55, 75);
            this.cboCategory.ForeColor     = Color.White;
            this.cboCategory.Font          = new Font("Segoe UI", 10F);
            this.cboCategory.Bounds        = new Rectangle(15, 100, 248, 28);
            this.cboCategory.Name          = "cboCategory";
            this.cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            // Pre-populated categories exactly as required
            this.cboCategory.Items.AddRange(new object[] {
                "Salary", "Freelance", "Food", "Transport", "Utilities", "Other"
            });

            // GroupBox keeps Income/Expense radio buttons mutually exclusive and
            // isolated from any other radio buttons elsewhere on the form.
            this.grpType.Text      = "Transaction Type";
            this.grpType.ForeColor = Color.LightGray;
            this.grpType.Font      = new Font("Segoe UI", 9F);
            this.grpType.Bounds    = new Rectangle(15, 142, 248, 65);
            this.grpType.Name      = "grpType";
            this.grpType.BackColor = Color.FromArgb(40, 40, 58);

            this.rdoIncome.Text      = "Income";
            this.rdoIncome.ForeColor = Color.LimeGreen;
            this.rdoIncome.Font      = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.rdoIncome.Bounds    = new Rectangle(12, 24, 90, 24);
            this.rdoIncome.Name      = "rdoIncome";

            this.rdoExpense.Text      = "Expense";
            this.rdoExpense.ForeColor = Color.OrangeRed;
            this.rdoExpense.Font      = new Font("Segoe UI", 9F, FontStyle.Bold);
            this.rdoExpense.Bounds    = new Rectangle(130, 24, 100, 24);
            this.rdoExpense.Name      = "rdoExpense";

            this.grpType.Controls.Add(this.rdoIncome);
            this.grpType.Controls.Add(this.rdoExpense);

            this.lblDate.Text      = "Date";
            this.lblDate.ForeColor = Color.LightGray;
            this.lblDate.Font      = new Font("Segoe UI", 9F);
            this.lblDate.Bounds    = new Rectangle(15, 222, 240, 18);
            this.lblDate.Name      = "lblDate";

            this.dtpDate.Bounds = new Rectangle(15, 242, 248, 28);
            this.dtpDate.Name   = "dtpDate";
            this.dtpDate.Format = DateTimePickerFormat.Short;
            this.dtpDate.Font   = new Font("Segoe UI", 10F);

            this.lblNotes.Text      = "Notes (optional)";
            this.lblNotes.ForeColor = Color.LightGray;
            this.lblNotes.Font      = new Font("Segoe UI", 9F);
            this.lblNotes.Bounds    = new Rectangle(15, 285, 240, 18);
            this.lblNotes.Name      = "lblNotes";

            this.txtNotes.BackColor   = Color.FromArgb(55, 55, 75);
            this.txtNotes.ForeColor   = Color.White;
            this.txtNotes.Font        = new Font("Segoe UI", 10F);
            this.txtNotes.Bounds      = new Rectangle(15, 305, 248, 60);
            this.txtNotes.Name        = "txtNotes";
            this.txtNotes.Multiline   = true;
            this.txtNotes.BorderStyle = BorderStyle.FixedSingle;

            this.btnAdd.Text      = "+ Add Transaction";
            this.btnAdd.Font      = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnAdd.ForeColor = Color.White;
            this.btnAdd.BackColor = Color.FromArgb(80, 120, 220);
            this.btnAdd.FlatStyle = FlatStyle.Flat;
            this.btnAdd.FlatAppearance.BorderSize = 0;
            this.btnAdd.Bounds    = new Rectangle(15, 385, 248, 42);
            this.btnAdd.Name      = "btnAdd";
            this.btnAdd.Cursor    = Cursors.Hand;
            this.btnAdd.Click    += new EventHandler(this.btnAdd_Click);

            this.pnlEntry.Controls.AddRange(new Control[]
            {
                this.lblAmount, this.txtAmount,
                this.lblCategory, this.cboCategory,
                this.grpType,
                this.lblDate, this.dtpDate,
                this.lblNotes, this.txtNotes,
                this.btnAdd
            });

            // ════════════════════════════════════════════════════════════════════
            // DATAGRIDVIEW  (right section, below summary)
            // ════════════════════════════════════════════════════════════════════
            this.dgvTransactions.Name             = "dgvTransactions";
            this.dgvTransactions.Bounds           = new Rectangle(290, 90, 610, 460);
            this.dgvTransactions.BackgroundColor  = Color.FromArgb(25, 25, 40);
            this.dgvTransactions.GridColor        = Color.FromArgb(60, 60, 80);
            this.dgvTransactions.BorderStyle      = BorderStyle.None;
            this.dgvTransactions.RowHeadersVisible    = false;
            this.dgvTransactions.AllowUserToAddRows    = false;
            this.dgvTransactions.AllowUserToDeleteRows = false;
            this.dgvTransactions.ReadOnly              = true;
            this.dgvTransactions.SelectionMode         = DataGridViewSelectionMode.FullRowSelect;
            this.dgvTransactions.MultiSelect            = false;
            this.dgvTransactions.AutoSizeColumnsMode    = DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTransactions.Font                   = new Font("Segoe UI", 9.5F);

            this.dgvTransactions.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(50, 50, 70);
            this.dgvTransactions.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            this.dgvTransactions.ColumnHeadersDefaultCellStyle.Font      = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            this.dgvTransactions.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            this.dgvTransactions.ColumnHeadersHeight                     = 36;
            this.dgvTransactions.EnableHeadersVisualStyles               = false;

            this.dgvTransactions.DefaultCellStyle.BackColor          = Color.FromArgb(35, 35, 52);
            this.dgvTransactions.DefaultCellStyle.ForeColor          = Color.WhiteSmoke;
            this.dgvTransactions.DefaultCellStyle.SelectionBackColor = Color.FromArgb(80, 120, 220);
            this.dgvTransactions.DefaultCellStyle.SelectionForeColor = Color.White;
            this.dgvTransactions.DefaultCellStyle.Padding            = new Padding(4, 0, 4, 0);
            this.dgvTransactions.RowTemplate.Height                  = 30;

            this.dgvTransactions.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(42, 42, 62);

            // Exactly 5 columns in the required order: Date, Type, Category, Amount, Notes
            var colDate     = new DataGridViewTextBoxColumn { Name = "colDate",     HeaderText = "Date",     DataPropertyName = "Date"     };
            var colType     = new DataGridViewTextBoxColumn { Name = "colType",     HeaderText = "Type",     DataPropertyName = "Type"     };
            var colCategory = new DataGridViewTextBoxColumn { Name = "colCategory", HeaderText = "Category", DataPropertyName = "Category" };
            var colAmount   = new DataGridViewTextBoxColumn { Name = "colAmount",   HeaderText = "Amount",   DataPropertyName = "Amount"   };
            var colNotes    = new DataGridViewTextBoxColumn { Name = "colNotes",    HeaderText = "Notes",    DataPropertyName = "Notes"    };

            colDate.DefaultCellStyle.Format       = "MM/dd/yyyy";
            colAmount.DefaultCellStyle.Format     = "C2";
            colAmount.DefaultCellStyle.Alignment  = DataGridViewContentAlignment.MiddleRight;
            colDate.FillWeight     = 80F;
            colType.FillWeight     = 70F;
            colCategory.FillWeight = 90F;
            colAmount.FillWeight   = 80F;
            colNotes.FillWeight    = 180F;

            this.dgvTransactions.Columns.AddRange(new DataGridViewColumn[]
            {
                colDate, colType, colCategory, colAmount, colNotes
            });

            // ════════════════════════════════════════════════════════════════════
            // DELETE BUTTON  (below DataGridView)
            // ════════════════════════════════════════════════════════════════════
            this.btnDelete.Text      = "Delete Selected";
            this.btnDelete.Font      = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnDelete.ForeColor = Color.White;
            this.btnDelete.BackColor = Color.FromArgb(180, 60, 60);
            this.btnDelete.FlatStyle = FlatStyle.Flat;
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.Bounds    = new Rectangle(290, 558, 610, 36);
            this.btnDelete.Name      = "btnDelete";
            this.btnDelete.Cursor    = Cursors.Hand;
            this.btnDelete.Click    += new EventHandler(this.btnDelete_Click);

            // ════════════════════════════════════════════════════════════════════
            // FORM PROPERTIES
            // ════════════════════════════════════════════════════════════════════
            this.ClientSize      = new Size(900, 600);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox     = false;
            this.Text            = "Personal Finance Tracker";
            this.Name            = "Form1";
            this.BackColor       = Color.FromArgb(25, 25, 40);
            this.Font            = new Font("Segoe UI", 9F);
            this.StartPosition   = FormStartPosition.CenterScreen;

            this.Controls.AddRange(new Control[]
            {
                this.pnlSummary,
                this.pnlEntry,
                this.dgvTransactions,
                this.btnDelete
            });

            this.grpType.ResumeLayout(false);
            this.pnlEntry.ResumeLayout(false);
            this.pnlSummary.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTransactions)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion
    }
}
