using System;
using System.Windows.Forms;

namespace CSProject
{
    public partial class UCUserRole : UserControl
    {
        private UCTabHome TabHome { get; set; }
        private Panel PnlMain { get; set; }
        private TabControl Tab { get; set; }
        private TabPage TabHomePage { get; set; }
        public string LoggedInRole { get; set; }

        public UCUserRole()
        {
            InitializeComponent();
        }

        public UCUserRole(UCTabHome tabHome, Panel pnlMain, TabControl tab, TabPage tabHomePage) : this()
        {
            this.TabHome = tabHome;
            this.PnlMain = pnlMain;
            this.Tab = tab;
            this.TabHomePage = tabHomePage;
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

        private void OpenUserForm(string roleId, bool isReplacement)
        {
            try
            {
                var details = new UCUserDetails(this.TabHome, this.PnlMain, this.Tab, this.TabHomePage, roleId);
                details.IsReplacement = isReplacement;
                details.Dock = DockStyle.Fill;
                this.PnlMain.Controls.Clear();
                this.PnlMain.Controls.Add(details);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnHireHR_Click(object sender, EventArgs e)
        {
            this.OpenUserForm(Roles.HR, false);
        }

        private void btnHireEmp_Click(object sender, EventArgs e)
        {
            this.OpenUserForm(Roles.Employee, false);
        }

        private void btnReplaceCEO_Click(object sender, EventArgs e)
        {
            this.OpenUserForm(Roles.Ceo, true);
        }

        private void btnReplaceManager_Click(object sender, EventArgs e)
        {
            this.OpenUserForm(Roles.Manager, true);
        }

        private void UCUserRole_Load(object sender, EventArgs e)
        {
            // Only the Owner may replace the Manager or the CEO.
            var isOwner = (this.LoggedInRole ?? Session.RoleId) == Roles.Owner;
            this.btnReplaceManager.Visible = isOwner;
            this.btnReplaceCEO.Visible = isOwner;
        }
    }
}
