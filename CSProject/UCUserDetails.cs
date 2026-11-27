using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Windows.Forms;

namespace CSProject
{
    public partial class UCUserDetails : UserControl
    {
        private const int MinimumWorkingAge = 18;

        private DataAccess Da { get; set; }
        private Panel PnlMain { get; set; }
        private UCTabHome TabHome { get; set; }
        private string RoleId { get; set; }
        private TabControl Tab { get; set; }
        private TabPage TabHomePage { get; set; }

        /// <summary>True when this form replaces the current Manager/CEO (their login is reset on save).</summary>
        public bool IsReplacement { get; set; }

        public UCUserDetails()
        {
            InitializeComponent();
            this.Da = new DataAccess();
            this.txtUserId.ReadOnly = true;   // ids are generated - never typed
            this.UpdateCmbDeptName();
        }

        public UCUserDetails(UCTabHome tabHome, Panel pnlMain, TabControl tab, TabPage tabHomePage, string roleId) : this()
        {
            this.TabHome = tabHome;
            this.PnlMain = pnlMain;
            this.Tab = tab;
            this.TabHomePage = tabHomePage;
            this.RoleId = roleId;
            if (roleId != null)
                this.txtUserId.Text = this.AutoGenerateUserId(roleId);
        }

        /// <summary>Owner can change anyone. Manager can only change HR and Employees.</summary>
        public static bool CanModifyRole(string actorRole, string targetRole)
        {
            if (actorRole == Roles.Owner)
                return true;
            if (actorRole == Roles.Manager)
                return targetRole == Roles.HR || targetRole == Roles.Employee;
            return false;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.PnlMain.Controls.Clear();
            this.PnlMain.Controls.Add(this.Tab);
            this.TabHome.Dock = DockStyle.Fill;
            this.TabHomePage.Controls.Clear();
            this.TabHomePage.Controls.Add(this.TabHome);
            this.TabHome.PopulateGridViewHome();
        }

        public void UpdateCmbDeptName()
        {
            cmbDepartment.Items.Clear();
            DataTable dt = Da.ExecuteQueryTable("SELECT DeptName FROM Department ORDER BY DeptName;");

            foreach (DataRow row in dt.Rows)
            {
                cmbDepartment.Items.Add(row[0].ToString());
            }
        }

        private bool IsValidToSave(out decimal salary)
        {
            salary = 0;

            if (string.IsNullOrWhiteSpace(this.txtUserName.Text) ||
                (!rbMale.Checked && !rbFemale.Checked) ||
                string.IsNullOrWhiteSpace(this.txtSalary.Text) ||
                string.IsNullOrWhiteSpace(this.cmbDepartment.Text))
            {
                MessageBox.Show("Please fill all the empty fields");
                return false;
            }

            if (!decimal.TryParse(this.txtSalary.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out salary) || salary <= 0)
            {
                MessageBox.Show("Salary must be a valid number greater than zero!");
                this.txtSalary.Focus();
                return false;
            }

            if (this.cmbDepartment.FindStringExact(this.cmbDepartment.Text) < 0)
            {
                MessageBox.Show("Please choose a department from the list.");
                this.cmbDepartment.Focus();
                return false;
            }

            var dob = this.dtpDOB.Value.Date;
            var hire = this.dtpHireDate.Value.Date;

            if (dob.AddYears(MinimumWorkingAge) > DateTime.Today)
            {
                MessageBox.Show("Employee must be at least " + MinimumWorkingAge + " years old.");
                this.dtpDOB.Focus();
                return false;
            }

            if (hire < dob.AddYears(MinimumWorkingAge))
            {
                MessageBox.Show("Hire date can't be before the employee turned " + MinimumWorkingAge + ".");
                this.dtpHireDate.Focus();
                return false;
            }

            return true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                decimal salary;
                if (!this.IsValidToSave(out salary))
                    return;

                var userId = this.txtUserId.Text;
                var name = this.txtUserName.Text.Trim();
                var gender = rbMale.Checked ? "Male" : "Female";
                var dob = this.dtpDOB.Value;
                var hireDate = this.dtpHireDate.Value;
                var department = this.cmbDepartment.Text;

                var exists = Convert.ToInt32(this.Da.ExecuteScalar(
                    "SELECT COUNT(*) FROM UserDetails WHERE UserId = @id;",
                    new SqlParameter("@id", userId))) > 0;

                if (exists)
                {
                    // Editing someone else's record: make sure this role is allowed to.
                    var targetRole = Convert.ToString(this.Da.ExecuteScalar(
                        "SELECT RoleId FROM UserDetails WHERE UserId = @id;", new SqlParameter("@id", userId)));
                    if (!this.IsReplacement && !CanModifyRole(Session.RoleId, targetRole))
                    {
                        MessageBox.Show("Your role is not allowed to change this person's details.", "Not allowed",
                                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    string tempPassword = null;
                    var sql = @"UPDATE UserDetails
                                SET UserName = @name, Gender = @gender, DOB = @dob, HireDate = @hire, Salary = @salary,
                                    DeptId = (SELECT DeptId FROM Department WHERE DeptName = @dept)";
                    var ps = new System.Collections.Generic.List<SqlParameter>
                    {
                        new SqlParameter("@name", name),
                        new SqlParameter("@gender", gender),
                        DataAccess.DateOnly("@dob", dob),
                        DataAccess.DateOnly("@hire", hireDate),
                        DataAccess.Money("@salary", salary),
                        new SqlParameter("@dept", department),
                        new SqlParameter("@id", userId)
                    };

                    if (this.IsReplacement)
                    {
                        // New person takes over this seat: the previous person's password must stop working.
                        tempPassword = PasswordHasher.GenerateTemporaryPassword();
                        sql += ", Password = @pw";
                        ps.Add(new SqlParameter("@pw", PasswordHasher.Hash(tempPassword)));
                    }

                    sql += " WHERE UserId = @id;";
                    var count = this.Da.ExecuteDMLQuery(sql, ps.ToArray());

                    if (count == 1)
                    {
                        this.ReadOnlyTextBox();
                        MessageBox.Show(tempPassword == null
                            ? "Data has been updated"
                            : "Replaced successfully!\n\nTemporary password for " + userId + ":\n" + tempPassword +
                              "\n\nWrite it down now - it can't be shown again.");
                    }
                    else
                    {
                        MessageBox.Show("Data hasn't been updated");
                    }
                }
                else
                {
                    var tempPassword = PasswordHasher.GenerateTemporaryPassword();
                    var count = this.Da.ExecuteDMLQuery(
                        @"INSERT INTO UserDetails (UserId, Password, UserName, Gender, DOB, HireDate, Salary, RoleId, DeptId)
                          VALUES (@id, @pw, @name, @gender, @dob, @hire, @salary, @role,
                                  (SELECT DeptId FROM Department WHERE DeptName = @dept));",
                        new SqlParameter("@id", userId),
                        new SqlParameter("@pw", PasswordHasher.Hash(tempPassword)),
                        new SqlParameter("@name", name),
                        new SqlParameter("@gender", gender),
                        DataAccess.DateOnly("@dob", dob),
                        DataAccess.DateOnly("@hire", hireDate),
                        DataAccess.Money("@salary", salary),
                        new SqlParameter("@role", this.RoleId),
                        new SqlParameter("@dept", department));

                    if (count == 1)
                    {
                        this.ReadOnlyTextBox();
                        MessageBox.Show("Hired successfully!\n\nTemporary password for " + userId + ":\n" + tempPassword +
                                        "\n\nWrite it down now - it can't be shown again.");
                    }
                    else
                    {
                        MessageBox.Show("Hiring failed");
                    }
                }
            }
            catch (SqlException sqlEx) when (sqlEx.Number == 8152 || sqlEx.Number == 2628)
            {
                MessageBox.Show("The Password column in the database is too short to store a secure hash.\n" +
                                "Run Database\\01_password_column.sql once, then try again.",
                                "Database needs a small update", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception exc)
            {
                MessageBox.Show("An error has occurred: " + exc.Message);
            }
        }

        public void ShowUserDetailsById(string userId)
        {
            try
            {
                var dt = this.Da.ExecuteQueryTable(
                    @"SELECT u.UserId, u.UserName, u.Gender, u.DOB, u.Salary, u.HireDate, u.RoleId, d.DeptName
                      FROM UserDetails u
                      LEFT JOIN Department d ON u.DeptId = d.DeptId
                      WHERE u.UserId = @id;",
                    new SqlParameter("@id", userId));

                if (dt.Rows.Count == 1)
                {
                    var row = dt.Rows[0];
                    this.txtUserId.Text = row["UserId"].ToString();
                    this.txtUserName.Text = row["UserName"].ToString();

                    string gender = row["Gender"].ToString();
                    if (gender == "Male") this.rbMale.Checked = true;
                    else this.rbFemale.Checked = true;

                    this.dtpDOB.Value = Convert.ToDateTime(row["DOB"]);
                    this.dtpHireDate.Value = Convert.ToDateTime(row["HireDate"]);
                    this.txtSalary.Text = row["Salary"].ToString();
                    this.cmbDepartment.Text = row["DeptName"].ToString();

                    this.RoleId = row["RoleId"].ToString();
                    // Hide the Edit button when the logged-in role isn't allowed to change this person.
                    this.btnEdit.Visible = CanModifyRole(Session.RoleId, this.RoleId);
                }
                else
                {
                    MessageBox.Show("User details not found!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading details: " + ex.Message);
            }
        }

        public void ReadOnlyTextBox()
        {
            this.txtUserId.ReadOnly = true;
            this.txtUserName.ReadOnly = true;
            this.txtSalary.ReadOnly = true;
            this.rbFemale.Enabled = false;
            this.rbMale.Enabled = false;
            this.dtpDOB.Enabled = false;
            this.dtpHireDate.Enabled = false;
            this.cmbDepartment.Enabled = false;
            this.btnSave.Hide();
            this.btnCancel.Hide();
        }

        /// <summary>Switch an already-loaded record into edit mode (used by the Edit button on the Home tab).</summary>
        public void BeginEdit()
        {
            if (this.btnEdit.Visible)
                this.btnEdit_Click(this, EventArgs.Empty);
            else
                MessageBox.Show("Your role is not allowed to change this person's details.", "Not allowed",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            this.txtUserName.ReadOnly = false;
            this.txtSalary.ReadOnly = false;
            this.rbFemale.Enabled = true;
            this.rbMale.Enabled = true;
            this.dtpDOB.Enabled = true;
            this.dtpHireDate.Enabled = true;
            this.cmbDepartment.Enabled = true;
            this.btnSave.Show();
            this.btnCancel.Show();
            this.btnEdit.Hide();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(this.txtUserId.Text))
                return;

            var exists = Convert.ToInt32(this.Da.ExecuteScalar(
                "SELECT COUNT(*) FROM UserDetails WHERE UserId = @id;",
                new SqlParameter("@id", this.txtUserId.Text))) > 0;

            if (!exists)
            {
                // Brand-new hire that was never saved: nothing to reload, just go back.
                this.btnClose_Click(sender, e);
                return;
            }

            this.ReadOnlyTextBox();
            this.ShowUserDetailsById(this.txtUserId.Text);
        }

        public string AutoGenerateUserId(string roleId)
        {
            switch (roleId)
            {
                case Roles.Owner: return "Owner-01";
                case Roles.Manager: return "Manager-01";
                case Roles.Ceo: return "CEO-01";
                case Roles.HR: return this.Da.NextId("UserDetails", "UserId", "HR");
                default: return this.Da.NextId("UserDetails", "UserId", "Emp");
            }
        }
    }
}
