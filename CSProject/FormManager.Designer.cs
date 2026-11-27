namespace CSProject
{
    partial class FormManager
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlSide = new MetroFramework.Controls.MetroPanel();
            this.btnLogout = new MetroFramework.Controls.MetroButton();
            this.btnProfile = new MetroFramework.Controls.MetroButton();
            this.pnlMain = new MetroFramework.Controls.MetroPanel();
            this.tab = new MetroFramework.Controls.MetroTabControl();
            this.tabHome = new System.Windows.Forms.TabPage();
            this.tabDepartment = new System.Windows.Forms.TabPage();
            this.tabTransaction = new System.Windows.Forms.TabPage();
            this.lblDashboard = new MetroFramework.Controls.MetroLabel();
            this.pnlSide.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.tab.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlSide
            // 
            this.pnlSide.Controls.Add(this.lblDashboard);
            this.pnlSide.Controls.Add(this.btnLogout);
            this.pnlSide.Controls.Add(this.btnProfile);
            this.pnlSide.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSide.HorizontalScrollbarBarColor = true;
            this.pnlSide.HorizontalScrollbarHighlightOnWheel = false;
            this.pnlSide.HorizontalScrollbarSize = 10;
            this.pnlSide.Location = new System.Drawing.Point(20, 60);
            this.pnlSide.Name = "pnlSide";
            this.pnlSide.Size = new System.Drawing.Size(200, 720);
            this.pnlSide.TabIndex = 1;
            this.pnlSide.VerticalScrollbarBarColor = true;
            this.pnlSide.VerticalScrollbarHighlightOnWheel = false;
            this.pnlSide.VerticalScrollbarSize = 10;
            // 
            // btnLogout
            // 
            this.btnLogout.Location = new System.Drawing.Point(26, 216);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(125, 42);
            this.btnLogout.TabIndex = 4;
            this.btnLogout.Text = "Logout";
            this.btnLogout.UseSelectable = true;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // btnProfile
            // 
            this.btnProfile.Location = new System.Drawing.Point(26, 135);
            this.btnProfile.Name = "btnProfile";
            this.btnProfile.Size = new System.Drawing.Size(125, 46);
            this.btnProfile.TabIndex = 2;
            this.btnProfile.Text = "Profile";
            this.btnProfile.UseSelectable = true;
            this.btnProfile.Click += new System.EventHandler(this.btnProfile_Click);
            // 
            // pnlMain
            // 
            this.pnlMain.Controls.Add(this.tab);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.HorizontalScrollbarBarColor = true;
            this.pnlMain.HorizontalScrollbarHighlightOnWheel = false;
            this.pnlMain.HorizontalScrollbarSize = 10;
            this.pnlMain.Location = new System.Drawing.Point(220, 60);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(960, 720);
            this.pnlMain.TabIndex = 2;
            this.pnlMain.VerticalScrollbarBarColor = true;
            this.pnlMain.VerticalScrollbarHighlightOnWheel = false;
            this.pnlMain.VerticalScrollbarSize = 10;
            // 
            // tab
            // 
            this.tab.Controls.Add(this.tabHome);
            this.tab.Controls.Add(this.tabDepartment);
            this.tab.Controls.Add(this.tabTransaction);
            this.tab.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tab.Location = new System.Drawing.Point(0, 0);
            this.tab.Name = "tab";
            this.tab.SelectedIndex = 0;
            this.tab.Size = new System.Drawing.Size(960, 720);
            this.tab.TabIndex = 3;
            this.tab.UseSelectable = true;
            this.tab.SelectedIndexChanged += new System.EventHandler(this.tab_SelectedIndexChanged);
            // 
            // tabHome
            // 
            this.tabHome.Location = new System.Drawing.Point(4, 38);
            this.tabHome.Name = "tabHome";
            this.tabHome.Size = new System.Drawing.Size(952, 678);
            this.tabHome.TabIndex = 0;
            this.tabHome.Text = "Home";
            // 
            // tabDepartment
            // 
            this.tabDepartment.Location = new System.Drawing.Point(4, 38);
            this.tabDepartment.Name = "tabDepartment";
            this.tabDepartment.Size = new System.Drawing.Size(952, 678);
            this.tabDepartment.TabIndex = 4;
            this.tabDepartment.Text = "Department";
            // 
            // tabTransaction
            // 
            this.tabTransaction.Location = new System.Drawing.Point(4, 38);
            this.tabTransaction.Name = "tabTransaction";
            this.tabTransaction.Size = new System.Drawing.Size(952, 678);
            this.tabTransaction.TabIndex = 5;
            this.tabTransaction.Text = "Transaction";
            // 
            // lblDashboard
            // 
            this.lblDashboard.AutoSize = true;
            this.lblDashboard.Location = new System.Drawing.Point(26, 38);
            this.lblDashboard.Name = "lblDashboard";
            this.lblDashboard.Size = new System.Drawing.Size(130, 19);
            this.lblDashboard.TabIndex = 5;
            this.lblDashboard.Text = "Manager Dashboard";
            // 
            // FormManager
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 800);
            this.Controls.Add(this.pnlMain);
            this.Controls.Add(this.pnlSide);
            this.Name = "FormManager";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.FormManager_FormClosed);
            this.pnlSide.ResumeLayout(false);
            this.pnlSide.PerformLayout();
            this.pnlMain.ResumeLayout(false);
            this.tab.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private MetroFramework.Controls.MetroPanel pnlSide;
        private MetroFramework.Controls.MetroButton btnLogout;
        private MetroFramework.Controls.MetroButton btnProfile;
        private MetroFramework.Controls.MetroPanel pnlMain;
        private MetroFramework.Controls.MetroTabControl tab;
        private System.Windows.Forms.TabPage tabHome;
        private System.Windows.Forms.TabPage tabDepartment;
        private System.Windows.Forms.TabPage tabTransaction;
        private MetroFramework.Controls.MetroLabel lblDashboard;
    }
}