using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Windows.Forms;

namespace CSProject
{
    public partial class UCTransactionDetails : UserControl
    {
        private DataAccess Da { get; set; }
        private Panel PnlMain { get; set; }
        private UCTabTransaction TabTransaction { get; set; }
        private TabControl Tab { get; set; }
        private TabPage TabTransactionPage { get; set; }

        public UCTransactionDetails()
        {
            InitializeComponent();
            this.Da = new DataAccess();

            this.btnEdit.Hide();
            this.txtTransactionId.ReadOnly = true;   // ids are generated - never typed
            this.LoadLookups();
        }

        public UCTransactionDetails(UCTabTransaction tabTransaction, Panel pnlMain, TabControl tab, TabPage tabTransactionPage) : this()
        {
            this.TabTransaction = tabTransaction;
            this.PnlMain = pnlMain;
            this.Tab = tab;
            this.TabTransactionPage = tabTransactionPage;
            this.txtTransactionId.Text = this.AutoGenerateTransactionId();
            this.cmbApprovedBy.Text = Session.UserId;   // the person entering it is the approver by default
        }

        /// <summary>Fill the type and approver lists from the database instead of hard-coded names.</summary>
        private void LoadLookups()
        {
            this.cmbTypeName.Items.Clear();
            foreach (DataRow row in Da.ExecuteQueryTable("SELECT TypeName FROM TransactionType ORDER BY TypeId;").Rows)
                this.cmbTypeName.Items.Add(row[0].ToString());

            this.cmbApprovedBy.Items.Clear();
            var approvers = Da.ExecuteQueryTable(
                "SELECT UserId FROM UserDetails WHERE RoleId IN (@owner, @manager) ORDER BY RoleId, UserId;",
                new SqlParameter("@owner", Roles.Owner),
                new SqlParameter("@manager", Roles.Manager));
            foreach (DataRow row in approvers.Rows)
                this.cmbApprovedBy.Items.Add(row[0].ToString());
        }

        public string AutoGenerateTransactionId()
        {
            return this.Da.NextId("[Transaction]", "TransactionId", "T");
        }

        private bool IsValidToSave(out decimal amount)
        {
            amount = 0;

            if (string.IsNullOrWhiteSpace(this.txtTransactionId.Text) ||
                string.IsNullOrWhiteSpace(this.txtTransactionAmount.Text) ||
                string.IsNullOrWhiteSpace(this.cmbApprovedBy.Text) ||
                string.IsNullOrWhiteSpace(this.cmbTypeName.Text))
            {
                MessageBox.Show("Please fill all the empty fields");
                return false;
            }

            if (!decimal.TryParse(this.txtTransactionAmount.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out amount) || amount <= 0)
            {
                MessageBox.Show("Amount must be a valid number greater than zero!");
                this.txtTransactionAmount.Focus();
                return false;
            }

            if (this.cmbTypeName.FindStringExact(this.cmbTypeName.Text) < 0)
            {
                MessageBox.Show("Please choose a transaction type from the list.");
                this.cmbTypeName.Focus();
                return false;
            }

            if (this.cmbApprovedBy.FindStringExact(this.cmbApprovedBy.Text) < 0)
            {
                MessageBox.Show("Please choose an approver from the list.");
                this.cmbApprovedBy.Focus();
                return false;
            }

            return true;
        }

        public void ReadOnlyTextBox()
        {
            this.txtTransactionId.ReadOnly = true;
            this.txtTransactionAmount.ReadOnly = true;
            this.cmbApprovedBy.Enabled = false;
            this.dtpTransactionDate.Enabled = false;
            this.cmbTypeName.Enabled = false;
            this.btnSave.Hide();
        }

        public void ShowTransactionDetailsById(string transactionId)
        {
            try
            {
                var dt = this.Da.ExecuteQueryTable(
                    @"SELECT t.TransactionId, t.Date, t.Amount, tt.TypeName, t.ApprovedBy
                      FROM [Transaction] t
                      INNER JOIN TransactionType tt ON t.TypeId = tt.TypeId
                      WHERE t.TransactionId = @id;",
                    new SqlParameter("@id", transactionId));

                if (dt.Rows.Count == 1)
                {
                    var row = dt.Rows[0];
                    this.txtTransactionId.Text = row["TransactionId"].ToString();
                    this.dtpTransactionDate.Value = Convert.ToDateTime(row["Date"]);
                    this.txtTransactionAmount.Text = row["Amount"].ToString();
                    this.cmbTypeName.Text = row["TypeName"].ToString();
                    this.cmbApprovedBy.Text = row["ApprovedBy"].ToString();
                    this.ReadOnlyTextBox();
                    this.btnEdit.Show();
                }
                else
                {
                    MessageBox.Show("Transaction details not found!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading transaction details: " + ex.Message);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            this.txtTransactionAmount.ReadOnly = false;
            this.cmbApprovedBy.Enabled = true;
            this.dtpTransactionDate.Enabled = true;
            this.cmbTypeName.Enabled = true;
            this.btnSave.Show();
            this.btnEdit.Hide();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.PnlMain.Controls.Clear();
            this.PnlMain.Controls.Add(this.Tab);
            this.TabTransaction.Dock = DockStyle.Fill;
            this.TabTransactionPage.Controls.Clear();
            this.TabTransactionPage.Controls.Add(this.TabTransaction);
            this.TabTransaction.PopulateGridViewTransaction();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                decimal amount;
                if (!this.IsValidToSave(out amount))
                    return;

                var transactionId = this.txtTransactionId.Text;
                var date = this.dtpTransactionDate.Value;
                var typeName = this.cmbTypeName.Text;
                var approvedBy = this.cmbApprovedBy.Text;

                var exists = Convert.ToInt32(this.Da.ExecuteScalar(
                    "SELECT COUNT(*) FROM [Transaction] WHERE TransactionId = @id;",
                    new SqlParameter("@id", transactionId))) > 0;

                if (exists)
                {
                    var count = this.Da.ExecuteDMLQuery(
                        @"UPDATE [Transaction]
                          SET Date = @date, Amount = @amount,
                              TypeId = (SELECT TypeId FROM TransactionType WHERE TypeName = @type),
                              ApprovedBy = @approver
                          WHERE TransactionId = @id;",
                        DataAccess.DateOnly("@date", date),
                        DataAccess.Money("@amount", amount),
                        new SqlParameter("@type", typeName),
                        new SqlParameter("@approver", approvedBy),
                        new SqlParameter("@id", transactionId));

                    if (count == 1)
                    {
                        this.ReadOnlyTextBox();
                        this.btnEdit.Show();
                        MessageBox.Show("Transaction data has been updated");
                    }
                    else
                    {
                        MessageBox.Show("Transaction data hasn't been updated");
                    }
                }
                else
                {
                    var count = this.Da.ExecuteDMLQuery(
                        @"INSERT INTO [Transaction] (TransactionId, Date, Amount, TypeId, ApprovedBy)
                          VALUES (@id, @date, @amount,
                                  (SELECT TypeId FROM TransactionType WHERE TypeName = @type), @approver);",
                        new SqlParameter("@id", transactionId),
                        DataAccess.DateOnly("@date", date),
                        DataAccess.Money("@amount", amount),
                        new SqlParameter("@type", typeName),
                        new SqlParameter("@approver", approvedBy));

                    if (count == 1)
                    {
                        this.ReadOnlyTextBox();
                        this.btnEdit.Show();
                        MessageBox.Show("Transaction added successfully!");
                    }
                    else
                    {
                        MessageBox.Show("Transaction failed to add");
                    }
                }
            }
            catch (Exception exc)
            {
                MessageBox.Show("An error has occurred: " + exc.Message);
            }
        }
    }
}
