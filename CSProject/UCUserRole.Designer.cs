namespace CSProject
{
    partial class UCUserRole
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnHireEmp = new MetroFramework.Controls.MetroButton();
            this.btnHireHR = new MetroFramework.Controls.MetroButton();
            this.btnReplaceCEO = new MetroFramework.Controls.MetroButton();
            this.btnReplaceManager = new MetroFramework.Controls.MetroButton();
            this.btnClose = new MetroFramework.Controls.MetroButton();
            this.SuspendLayout();
            // 
            // btnHireEmp
            // 
            this.btnHireEmp.Location = new System.Drawing.Point(316, 359);
            this.btnHireEmp.Name = "btnHireEmp";
            this.btnHireEmp.Size = new System.Drawing.Size(419, 84);
            this.btnHireEmp.TabIndex = 0;
            this.btnHireEmp.Text = "Hire\r\nas\r\nEmp";
            this.btnHireEmp.UseSelectable = true;
            this.btnHireEmp.Click += new System.EventHandler(this.btnHireEmp_Click);
            // 
            // btnHireHR
            // 
            this.btnHireHR.Location = new System.Drawing.Point(316, 254);
            this.btnHireHR.Name = "btnHireHR";
            this.btnHireHR.Size = new System.Drawing.Size(419, 84);
            this.btnHireHR.TabIndex = 1;
            this.btnHireHR.Text = "Hire\r\nas\r\nHR";
            this.btnHireHR.UseSelectable = true;
            this.btnHireHR.Click += new System.EventHandler(this.btnHireHR_Click);
            // 
            // btnReplaceCEO
            // 
            this.btnReplaceCEO.Location = new System.Drawing.Point(316, 148);
            this.btnReplaceCEO.Name = "btnReplaceCEO";
            this.btnReplaceCEO.Size = new System.Drawing.Size(419, 84);
            this.btnReplaceCEO.TabIndex = 2;
            this.btnReplaceCEO.Text = "Replace\r\nCEO";
            this.btnReplaceCEO.UseSelectable = true;
            this.btnReplaceCEO.Click += new System.EventHandler(this.btnReplaceCEO_Click);
            // 
            // btnReplaceManager
            // 
            this.btnReplaceManager.Location = new System.Drawing.Point(316, 43);
            this.btnReplaceManager.Name = "btnReplaceManager";
            this.btnReplaceManager.Size = new System.Drawing.Size(423, 84);
            this.btnReplaceManager.TabIndex = 3;
            this.btnReplaceManager.Text = "Replace\r\nManager";
            this.btnReplaceManager.UseSelectable = true;
            this.btnReplaceManager.Click += new System.EventHandler(this.btnReplaceManager_Click);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(877, 13);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(60, 31);
            this.btnClose.TabIndex = 4;
            this.btnClose.Text = "X";
            this.btnClose.UseSelectable = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // UCUserRole
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnReplaceManager);
            this.Controls.Add(this.btnReplaceCEO);
            this.Controls.Add(this.btnHireHR);
            this.Controls.Add(this.btnHireEmp);
            this.Name = "UCUserRole";
            this.Size = new System.Drawing.Size(952, 562);
            this.Load += new System.EventHandler(this.UCUserRole_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private MetroFramework.Controls.MetroButton btnHireEmp;
        private MetroFramework.Controls.MetroButton btnHireHR;
        private MetroFramework.Controls.MetroButton btnReplaceCEO;
        private MetroFramework.Controls.MetroButton btnReplaceManager;
        private MetroFramework.Controls.MetroButton btnClose;
    }
}
