using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CSProject
{
    public partial class UCTabHome : UserControl
    {
        private const string DefaultSql =
            @"SELECT u.UserId, u.UserName, u.Gender, u.DOB, u.Salary, u.HireDate, d.DeptName
              FROM UserDetails u
              LEFT JOIN Department d ON u.DeptId = d.DeptId
              WHERE u.RoleId != 'R-001'
              ORDER BY u.RoleId, u.UserId;";

        private DataAccess Da { get; set; }
        private Panel PnlMain { get; set; }
        private TabControl Tab { get; set; }
        private TabPage TabHomePage { get; set; }

        public UCTabHome()
        {
            InitializeComponent();
            this.Da = new DataAccess();
        }

        public UCTabHome(FormOwner fo, Panel pnlMain, TabControl tab, TabPage tabHomePage) : this()
        {
            this.PnlMain = pnlMain;
            this.Tab = tab;
            this.TabHomePage = tabHomePage;
        }

        public UCTabHome(FormManager fm, Panel pnlMain, TabControl tab, TabPage tabHomePage) : this()
        {
            this.PnlMain = pnlMain;
            this.Tab = tab;
            this.TabHomePage = tabHomePage;
        }

        public void PopulateGridViewHome(string sql = DefaultSql, params SqlParameter[] parameters)
        {
            try
            {
                var dt = this.Da.ExecuteQueryTable(sql, parameters);
                this.dgvUserDetails.AutoGenerateColumns = false;
                this.dgvUserDetails.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading users: " + ex.Message);
            }
        }

        private void ShowDetails(string userId, bool editMode)
        {
            var details = new UCUserDetails(this, this.PnlMain, this.Tab, this.TabHomePage, null);
            details.Dock = DockStyle.Fill;
            this.PnlMain.Controls.Clear();
            this.PnlMain.Controls.Add(details);
            details.ShowUserDetailsById(userId);
            details.ReadOnlyTextBox();
            if (editMode)
                details.BeginEdit();
        }

        private void btnHire_Click(object sender, EventArgs e)
        {
            this.PnlMain.Controls.Clear();
            var userRole = new UCUserRole(this, this.PnlMain, this.Tab, this.TabHomePage);
            userRole.LoggedInRole = Session.RoleId;
            this.PnlMain.Controls.Add(userRole);
            userRole.Dock = DockStyle.Fill;
        }

        private void btnFire_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.dgvUserDetails.SelectedRows.Count < 1)
                {
                    MessageBox.Show("Please select a row first to Fire.", "Alert", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                    return;
                }

                var id = this.dgvUserDetails.CurrentRow.Cells[0].Value.ToString();
                var name = this.dgvUserDetails.CurrentRow.Cells[1].Value.ToString();

                if (string.Equals(id, Session.UserId, StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("You cannot fire yourself.", "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var targetRole = Convert.ToString(this.Da.ExecuteScalar(
                    "SELECT RoleId FROM UserDetails WHERE UserId = @id;", new SqlParameter("@id", id)));

                if (!UCUserDetails.CanModifyRole(Session.RoleId, targetRole))
                {
                    MessageBox.Show("Your role is not allowed to fire " + name + ".", "Not allowed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var result = MessageBox.Show("Are you sure you want to fire " + name + "?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.No)
                    return;

                var count = this.Da.ExecuteDMLQuery("DELETE FROM UserDetails WHERE UserId = @id;", new SqlParameter("@id", id));

                if (count == 1)
                    MessageBox.Show(name.ToUpper() + " has been fired from the company");
                else
                    MessageBox.Show("Data hasn't been deleted");

                this.PopulateGridViewHome();
            }
            catch (SqlException sqlEx) when (sqlEx.Number == 547)
            {
                MessageBox.Show("This person can't be removed yet because other records still refer to them " +
                                "(for example, they head a department or approved a transaction).\n\n" +
                                "Assign a new department head / reassign those records first.",
                                "Cannot fire", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception exc)
            {
                MessageBox.Show("An error has occurred: " + exc.Message);
            }
        }

        private void btnCheck_Click(object sender, EventArgs e)
        {
            if (this.dgvUserDetails.SelectedRows.Count < 1)
            {
                MessageBox.Show("Please select a row first to Check.", "Alert", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                return;
            }
            this.ShowDetails(this.dgvUserDetails.CurrentRow.Cells[0].Value.ToString(), false);
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (this.dgvUserDetails.SelectedRows.Count < 1)
            {
                MessageBox.Show("Please select a row first to Edit.", "Alert", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                return;
            }
            this.ShowDetails(this.dgvUserDetails.CurrentRow.Cells[0].Value.ToString(), true);
        }

        private void txtAutoSearch_TextChanged(object sender, EventArgs e)
        {
            var text = this.txtAutoSearch.Text.Trim();
            if (text.Length == 0)
            {
                this.PopulateGridViewHome();
                return;
            }

            var sql = @"SELECT u.UserId, u.UserName, u.Gender, u.DOB, u.Salary, u.HireDate, d.DeptName
                        FROM UserDetails u
                        LEFT JOIN Department d ON u.DeptId = d.DeptId
                        WHERE u.RoleId != 'R-001'
                          AND (u.UserId LIKE @q OR u.UserName LIKE @q OR d.DeptName LIKE @q)
                        ORDER BY u.UserId ASC;";

            this.PopulateGridViewHome(sql, new SqlParameter("@q", DataAccess.Like(text)));
        }

        private void dgvUserDetails_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            this.dgvUserDetails.ClearSelection();
            this.dgvUserDetails.CurrentCell = null;
        }
    }
}
