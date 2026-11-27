using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CSProject
{
    public partial class UCTabDepartment : UserControl
    {
        private const string DefaultSql =
            @"SELECT d.DeptId, d.DeptName, u.UserName
              FROM Department d
              LEFT JOIN UserDetails u ON d.HOD = u.UserId
              ORDER BY d.DeptId;";

        private DataAccess Da { get; set; }
        private Panel PnlMain { get; set; }
        private TabControl Tab { get; set; }
        private TabPage TabDepartmentPage { get; set; }
        public string LoggedInRole { get; set; }

        public UCTabDepartment()
        {
            InitializeComponent();
            this.Da = new DataAccess();
        }

        public UCTabDepartment(FormOwner fo, Panel pnlMain, TabControl tab, TabPage tabDepartmentPage) : this()
        {
            this.PnlMain = pnlMain;
            this.Tab = tab;
            this.TabDepartmentPage = tabDepartmentPage;
        }

        public UCTabDepartment(FormManager fm, Panel pnlMain, TabControl tab, TabPage tabDepartmentPage) : this()
        {
            this.PnlMain = pnlMain;
            this.Tab = tab;
            this.TabDepartmentPage = tabDepartmentPage;
        }

        public void PopulateGridViewDepartment(string sql = DefaultSql, params SqlParameter[] parameters)
        {
            try
            {
                var dt = this.Da.ExecuteQueryTable(sql, parameters);
                this.dgvDepartment.AutoGenerateColumns = false;
                this.dgvDepartment.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading departments: " + ex.Message);
            }
        }

        private void ShowDetails(string deptIdOrNull)
        {
            var details = new UCDepartmentDetails(this, this.PnlMain, this.Tab, this.TabDepartmentPage);
            this.PnlMain.Controls.Clear();
            this.PnlMain.Controls.Add(details);
            details.Dock = DockStyle.Fill;
            if (deptIdOrNull != null)
                details.ShowDepartmentDetailsById(deptIdOrNull);
        }

        private void btnCreateDept_Click(object sender, EventArgs e)
        {
            this.ShowDetails(null);
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            var text = this.txtSearch.Text.Trim();
            if (text.Length == 0)
            {
                this.PopulateGridViewDepartment();
                return;
            }

            var sql = @"SELECT d.DeptId, d.DeptName, u.UserName
                        FROM Department d
                        LEFT JOIN UserDetails u ON d.HOD = u.UserId
                        WHERE (d.DeptId LIKE @q OR d.DeptName LIKE @q OR u.UserName LIKE @q)
                        ORDER BY d.DeptId ASC;";

            this.PopulateGridViewDepartment(sql, new SqlParameter("@q", DataAccess.Like(text)));
        }

        private void btnRemoveDept_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvDepartment.SelectedRows.Count < 1)
                {
                    MessageBox.Show("Please select a department first");
                    return;
                }

                string deptId = dgvDepartment.CurrentRow.Cells[0].Value.ToString();
                string deptName = dgvDepartment.CurrentRow.Cells[1].Value.ToString();

                var userCount = Convert.ToInt32(Da.ExecuteScalar(
                    "SELECT COUNT(*) FROM UserDetails WHERE DeptId = @id;", new SqlParameter("@id", deptId)));

                if (userCount > 0)
                {
                    MessageBox.Show("Cannot delete. " + userCount + " user(s) are in this department");
                    return;
                }

                if (MessageBox.Show("Delete " + deptName + "?", "Confirm", MessageBoxButtons.YesNo) == DialogResult.No)
                    return;

                int count = Da.ExecuteDMLQuery("DELETE FROM Department WHERE DeptId = @id;", new SqlParameter("@id", deptId));

                if (count == 1)
                    MessageBox.Show("Department deleted");
                else
                    MessageBox.Show("Delete failed");

                PopulateGridViewDepartment();
            }
            catch (Exception exc)
            {
                MessageBox.Show("Error: " + exc.Message);
            }
        }

        private void dgvDepartment_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            this.dgvDepartment.ClearSelection();
            this.dgvDepartment.CurrentCell = null;
        }

        private void btnEditDepartment_Click(object sender, EventArgs e)
        {
            if (this.dgvDepartment.SelectedRows.Count < 1)
            {
                MessageBox.Show("Please select a row first to Edit.", "Alert", MessageBoxButtons.OK, MessageBoxIcon.Hand);
                return;
            }
            this.ShowDetails(this.dgvDepartment.CurrentRow.Cells[0].Value.ToString());
        }

        private void UCTabDepartment_Load(object sender, EventArgs e)
        {
            var isOwner = this.LoggedInRole == Roles.Owner;
            this.btnCreateDept.Visible = isOwner;
            this.btnRemoveDept.Visible = isOwner;
        }
    }
}
