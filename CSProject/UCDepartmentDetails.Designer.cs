namespace CSProject
{
    partial class UCDepartmentDetails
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
            this.cmbHOD = new MetroFramework.Controls.MetroComboBox();
            this.txtDeptName = new MetroFramework.Controls.MetroTextBox();
            this.txtDeptId = new MetroFramework.Controls.MetroTextBox();
            this.btnEdit = new MetroFramework.Controls.MetroButton();
            this.btnClose = new MetroFramework.Controls.MetroButton();
            this.btnSave = new MetroFramework.Controls.MetroButton();
            this.lblHOD = new MetroFramework.Controls.MetroLabel();
            this.lblName = new MetroFramework.Controls.MetroLabel();
            this.lblTransactionId = new MetroFramework.Controls.MetroLabel();
            this.lblTitle = new MetroFramework.Controls.MetroLabel();
            this.SuspendLayout();
            // 
            // cmbHOD
            // 
            this.cmbHOD.FormattingEnabled = true;
            this.cmbHOD.ItemHeight = 23;
            this.cmbHOD.Items.AddRange(new object[] {
            "Owner-01",
            "Manager-01"});
            this.cmbHOD.Location = new System.Drawing.Point(433, 306);
            this.cmbHOD.Name = "cmbHOD";
            this.cmbHOD.Size = new System.Drawing.Size(312, 29);
            this.cmbHOD.TabIndex = 61;
            this.cmbHOD.UseSelectable = true;
            // 
            // txtDeptName
            // 
            // 
            // 
            // 
            this.txtDeptName.CustomButton.Image = null;
            this.txtDeptName.CustomButton.Location = new System.Drawing.Point(290, 1);
            this.txtDeptName.CustomButton.Name = "";
            this.txtDeptName.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.txtDeptName.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtDeptName.CustomButton.TabIndex = 1;
            this.txtDeptName.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtDeptName.CustomButton.UseSelectable = true;
            this.txtDeptName.CustomButton.Visible = false;
            this.txtDeptName.Lines = new string[0];
            this.txtDeptName.Location = new System.Drawing.Point(433, 199);
            this.txtDeptName.MaxLength = 32767;
            this.txtDeptName.Name = "txtDeptName";
            this.txtDeptName.PasswordChar = '\0';
            this.txtDeptName.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtDeptName.SelectedText = "";
            this.txtDeptName.SelectionLength = 0;
            this.txtDeptName.SelectionStart = 0;
            this.txtDeptName.ShortcutsEnabled = true;
            this.txtDeptName.Size = new System.Drawing.Size(312, 23);
            this.txtDeptName.TabIndex = 58;
            this.txtDeptName.UseSelectable = true;
            this.txtDeptName.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtDeptName.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // txtDeptId
            // 
            // 
            // 
            // 
            this.txtDeptId.CustomButton.Image = null;
            this.txtDeptId.CustomButton.Location = new System.Drawing.Point(290, 1);
            this.txtDeptId.CustomButton.Name = "";
            this.txtDeptId.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.txtDeptId.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtDeptId.CustomButton.TabIndex = 1;
            this.txtDeptId.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtDeptId.CustomButton.UseSelectable = true;
            this.txtDeptId.CustomButton.Visible = false;
            this.txtDeptId.Lines = new string[0];
            this.txtDeptId.Location = new System.Drawing.Point(433, 102);
            this.txtDeptId.MaxLength = 32767;
            this.txtDeptId.Name = "txtDeptId";
            this.txtDeptId.PasswordChar = '\0';
            this.txtDeptId.ReadOnly = true;
            this.txtDeptId.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtDeptId.SelectedText = "";
            this.txtDeptId.SelectionLength = 0;
            this.txtDeptId.SelectionStart = 0;
            this.txtDeptId.ShortcutsEnabled = true;
            this.txtDeptId.Size = new System.Drawing.Size(312, 23);
            this.txtDeptId.TabIndex = 57;
            this.txtDeptId.UseSelectable = true;
            this.txtDeptId.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtDeptId.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // btnEdit
            // 
            this.btnEdit.Location = new System.Drawing.Point(679, 501);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(108, 53);
            this.btnEdit.TabIndex = 56;
            this.btnEdit.Text = "Edit";
            this.btnEdit.UseSelectable = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(885, 28);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(41, 30);
            this.btnClose.TabIndex = 55;
            this.btnClose.Text = "X";
            this.btnClose.UseSelectable = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(818, 501);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(108, 53);
            this.btnSave.TabIndex = 54;
            this.btnSave.Text = "Save";
            this.btnSave.UseSelectable = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // lblHOD
            // 
            this.lblHOD.AutoSize = true;
            this.lblHOD.Location = new System.Drawing.Point(181, 306);
            this.lblHOD.Name = "lblHOD";
            this.lblHOD.Size = new System.Drawing.Size(131, 19);
            this.lblHOD.TabIndex = 53;
            this.lblHOD.Text = "Head of Department";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(267, 199);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(45, 19);
            this.lblName.TabIndex = 50;
            this.lblName.Text = "Name";
            // 
            // lblTransactionId
            // 
            this.lblTransactionId.AutoSize = true;
            this.lblTransactionId.Location = new System.Drawing.Point(291, 102);
            this.lblTransactionId.Name = "lblTransactionId";
            this.lblTransactionId.Size = new System.Drawing.Size(21, 19);
            this.lblTransactionId.TabIndex = 49;
            this.lblTransactionId.Text = "ID";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(387, 28);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(122, 19);
            this.lblTitle.TabIndex = 48;
            this.lblTitle.Text = "Department Details";
            // 
            // UCDepartmentDetails
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.cmbHOD);
            this.Controls.Add(this.txtDeptName);
            this.Controls.Add(this.txtDeptId);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.lblHOD);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.lblTransactionId);
            this.Controls.Add(this.lblTitle);
            this.Name = "UCDepartmentDetails";
            this.Size = new System.Drawing.Size(952, 678);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private MetroFramework.Controls.MetroComboBox cmbHOD;
        private MetroFramework.Controls.MetroTextBox txtDeptName;
        private MetroFramework.Controls.MetroTextBox txtDeptId;
        private MetroFramework.Controls.MetroButton btnEdit;
        private MetroFramework.Controls.MetroButton btnClose;
        private MetroFramework.Controls.MetroButton btnSave;
        private MetroFramework.Controls.MetroLabel lblHOD;
        private MetroFramework.Controls.MetroLabel lblName;
        private MetroFramework.Controls.MetroLabel lblTransactionId;
        private MetroFramework.Controls.MetroLabel lblTitle;
    }
}
