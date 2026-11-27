using System;
using System.Windows.Forms;
using MetroFramework.Forms;

namespace CSProject
{
    public partial class FormOwner : MetroForm
    {
        private FormLogin Fl { get; set; }
        private UCUserDetails UserDetails { get; set; }
        private UCTabHome TabHome { get; set; }
        private UCTabDepartment TabDepartment { get; set; }
        private UCTabTransaction TabTransaction { get; set; }
        private bool loggingOut;

        public FormOwner()
        {
            InitializeComponent();

            this.TabHome = new UCTabHome(this, this.pnlMain, this.tab, this.tabHome);
            this.tabHome.Controls.Add(this.TabHome);
            this.TabHome.Dock = DockStyle.Fill;
            this.TabHome.PopulateGridViewHome();
        }

        public FormOwner(FormLogin fl) : this()
        {
            this.Fl = fl;
        }

        private void btnProfile_Click(object sender, EventArgs e)
        {
            this.UserDetails = new UCUserDetails(this.TabHome, this.pnlMain, this.tab, this.tabHome, Roles.Owner);
            this.UserDetails.Dock = DockStyle.Fill;
            this.pnlMain.Controls.Clear();
            this.pnlMain.Controls.Add(this.UserDetails);
            this.UserDetails.ShowUserDetailsById(Session.UserId);
            this.UserDetails.ReadOnlyTextBox();
        }

        private void tab_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this.tab.SelectedTab == this.tabHome)
            {
                this.TabHome.PopulateGridViewHome();
            }
            else if (this.tab.SelectedTab == this.tabDepartment)
            {
                if (this.TabDepartment == null)
                {
                    this.TabDepartment = new UCTabDepartment(this, this.pnlMain, this.tab, this.tabDepartment);
                    this.TabDepartment.LoggedInRole = Roles.Owner;
                    this.tabDepartment.Controls.Add(this.TabDepartment);
                    this.TabDepartment.Dock = DockStyle.Fill;
                }
                this.TabDepartment.PopulateGridViewDepartment();
            }
            else if (this.tab.SelectedTab == this.tabTransaction)
            {
                if (this.TabTransaction == null)
                {
                    this.TabTransaction = new UCTabTransaction(this, this.pnlMain, this.tab, this.tabTransaction);
                    this.TabTransaction.LoggedInRole = Roles.Owner;
                    this.tabTransaction.Controls.Add(this.TabTransaction);
                    this.TabTransaction.Dock = DockStyle.Fill;
                }
                this.TabTransaction.PopulateGridViewTransaction();
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.loggingOut = true;
            Session.End();
            if (this.Fl != null)
            {
                this.Fl.ClearLoginTxtBox();
                this.Fl.Show();
            }
            this.Close();   // really closes this window instead of leaving hidden forms piling up
        }

        private void FormOwner_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (!this.loggingOut)
                Application.Exit();
        }
    }
}
