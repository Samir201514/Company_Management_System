using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CSProject
{
    public partial class UCTabTransaction : UserControl
    {
        private const string DefaultSql =
            @"SELECT t.TransactionId, tt.TypeName, t.Date, t.Amount, u.UserName
              FROM [Transaction] t
              INNER JOIN TransactionType tt ON t.TypeId = tt.TypeId
              LEFT JOIN UserDetails u ON t.ApprovedBy = u.UserId
              ORDER BY t.TransactionId;";

        private DataAccess Da { get; set; }
        private Panel PnlMain { get; set; }
        private TabControl Tab { get; set; }
        private TabPage TabTransactionPage { get; set; }
        public string LoggedInRole { get; set; }

        public UCTabTransaction()
        {
            InitializeComponent();
            this.Da = new DataAccess();
        }

        public UCTabTransaction(FormOwner fo, Panel pnlMain, TabControl tab, TabPage tabTransactionPage) : this()
        {
            this.PnlMain = pnlMain;
            this.Tab = tab;
            this.TabTransactionPage = tabTransactionPage;
        }

        public UCTabTransaction(FormManager fm, Panel pnlMain, TabControl tab, TabPage tabTransactionPage) : this()
        {
            this.PnlMain = pnlMain;
            this.Tab = tab;
            this.TabTransactionPage = tabTransactionPage;
        }

        public void PopulateGridViewTransaction(string sql = DefaultSql, params SqlParameter[] parameters)
        {
            try
            {
                var dt = this.Da.ExecuteQueryTable(sql, parameters);
                this.dgvTransaction.AutoGenerateColumns = false;
                this.dgvTransaction.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading transactions: " + ex.Message);
            }
        }

        private void ShowDetails(string transactionIdOrNull)
        {
            var details = new UCTransactionDetails(this, this.PnlMain, this.Tab, this.TabTransactionPage);
            this.PnlMain.Controls.Clear();
            this.PnlMain.Controls.Add(details);
            details.Dock = DockStyle.Fill;
            if (transactionIdOrNull != null)
                details.ShowTransactionDetailsById(transactionIdOrNull);
        }

        private void btnEnterTransaction_Click(object sender, EventArgs e)
        {
            this.ShowDetails(null);
        }

        private void txtAutoSearch_TextChanged(object sender, EventArgs e)
        {
            var text = this.txtAutoSearch.Text.Trim();
            if (text.Length == 0)
            {
                this.PopulateGridViewTransaction();
                return;
            }

            var sql = @"SELECT t.TransactionId, tt.TypeName, t.Date, t.Amount, u.UserName
                        FROM [Transaction] t
                        INNER JOIN TransactionType tt ON t.TypeId = tt.TypeId
                        LEFT JOIN UserDetails u ON t.ApprovedBy = u.UserId
                        WHERE (t.TransactionId LIKE @q OR tt.TypeName LIKE @q OR u.UserName LIKE @q)
                        ORDER BY t.TransactionId ASC;";

            this.PopulateGridViewTransaction(sql, new SqlParameter("@q", DataAccess.Like(text)));
        }

        private void btnEditTransaction_Click(object sender, EventArgs e)
        {
            if (this.dgvTransaction.SelectedRows.Count < 1)
            {
                MessageBox.Show("Please select a row first to Edit.", "Alert", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                return;
            }
            this.ShowDetails(this.dgvTransaction.CurrentRow.Cells[0].Value.ToString());
        }

        private void btnRemoveTransaction_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.dgvTransaction.SelectedRows.Count < 1)
                {
                    MessageBox.Show("Please select a row first to Delete.", "Alert", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                    return;
                }

                var id = this.dgvTransaction.CurrentRow.Cells[0].Value.ToString();
                var type = this.dgvTransaction.CurrentRow.Cells[1].Value.ToString();

                DialogResult result = MessageBox.Show("Are you sure to delete transaction " + id + " (" + type + ")?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.No)
                    return;

                var count = this.Da.ExecuteDMLQuery("DELETE FROM [Transaction] WHERE TransactionId = @id;", new SqlParameter("@id", id));

                if (count == 1)
                    MessageBox.Show("Transaction " + id.ToUpper() + " has been deleted successfully");
                else
                    MessageBox.Show("Transaction hasn't been deleted");

                this.PopulateGridViewTransaction();
            }
            catch (Exception exc)
            {
                MessageBox.Show("An error has occurred: " + exc.Message);
            }
        }

        private void dgvTransaction_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            this.dgvTransaction.ClearSelection();
            this.dgvTransaction.CurrentCell = null;
        }

        private void UCTabTransaction_Load(object sender, EventArgs e)
        {
            // Only the Owner may delete transactions.
            this.btnRemoveTransaction.Visible = this.LoggedInRole == Roles.Owner;
        }
    }
}
