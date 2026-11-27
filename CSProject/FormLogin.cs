using MetroFramework.Forms;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CSProject
{
    public partial class FormLogin : MetroForm
    {
        private const int MaxFailedAttempts = 5;
        private const int LockoutSeconds = 30;

        private DataAccess Da { get; set; }
        private int failedAttempts;
        private readonly Timer lockoutTimer = new Timer { Interval = LockoutSeconds * 1000 };

        public string LoggedInRole { get; set; }

        public FormLogin()
        {
            InitializeComponent();
            this.Da = new DataAccess();
            this.AcceptButton = this.btnLogin;   // Enter key logs in

            this.lockoutTimer.Tick += (s, e) =>
            {
                this.lockoutTimer.Stop();
                this.failedAttempts = 0;
                this.btnLogin.Enabled = true;
            };
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            var userId = this.txtUserId.Text.Trim();
            var password = this.txtPassword.Text;

            if (userId.Length == 0 || password.Length == 0)
            {
                MessageBox.Show("Please enter both User Id and Password.", "Login", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DataTable dt;
            try
            {
                dt = Da.ExecuteQueryTable(
                    "SELECT UserId, Password, RoleId FROM UserDetails WHERE UserId = @id;",
                    new SqlParameter("@id", userId));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not reach the database. Check the connection string in App.config.\n\n" + ex.Message,
                                "Database error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var row = dt.Rows.Count == 1 ? dt.Rows[0] : null;
            var stored = row == null || row["Password"] == DBNull.Value ? null : row["Password"].ToString();

            if (row == null || !PasswordHasher.Verify(password, stored))
            {
                this.RegisterFailure();
                return;
            }

            var dbUserId = row["UserId"].ToString();
            var roleId = row["RoleId"].ToString();

            if (roleId != Roles.Owner && roleId != Roles.Manager)
            {
                MessageBox.Show("Your account does not have access to this application.\nOnly the Owner and Manager can sign in.",
                                "Access denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            this.UpgradeLegacyPassword(dbUserId, password, stored);

            this.failedAttempts = 0;
            this.LoggedInRole = roleId;
            Session.Start(dbUserId, roleId);
            this.Hide();

            if (roleId == Roles.Owner)
                new FormOwner(this).Show();
            else
                new FormManager(this).Show();
        }

        private void RegisterFailure()
        {
            this.failedAttempts++;
            if (this.failedAttempts >= MaxFailedAttempts)
            {
                this.btnLogin.Enabled = false;
                this.lockoutTimer.Start();
                MessageBox.Show("Too many failed attempts. Please wait " + LockoutSeconds + " seconds and try again.",
                                "Login locked", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                MessageBox.Show("Invalid User Id or Password.", "Login failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            this.txtPassword.Clear();
        }

        /// <summary>Old accounts stored plain-text passwords. After a successful login, replace with a hash.</summary>
        private void UpgradeLegacyPassword(string userId, string password, string stored)
        {
            if (PasswordHasher.IsHashed(stored))
                return;
            try
            {
                Da.ExecuteDMLQuery("UPDATE UserDetails SET Password = @pw WHERE UserId = @id;",
                    new SqlParameter("@pw", PasswordHasher.Hash(password)),
                    new SqlParameter("@id", userId));
            }
            catch (SqlException)
            {
                // Password column is probably too short for a hash - see Database/01_password_column.sql.
                // Login still works with the old value; it just isn't upgraded yet.
            }
        }

        public void ClearLoginTxtBox()
        {
            this.txtUserId.Clear();
            this.txtPassword.Clear();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            this.ClearLoginTxtBox();
        }
    }
}
