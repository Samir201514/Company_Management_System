namespace CSProject
{
    partial class UCTransactionDetails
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
            this.cmbTypeName = new MetroFramework.Controls.MetroComboBox();
            this.dtpTransactionDate = new MetroFramework.Controls.MetroDateTime();
            this.txtTransactionAmount = new MetroFramework.Controls.MetroTextBox();
            this.txtTransactionId = new MetroFramework.Controls.MetroTextBox();
            this.btnEdit = new MetroFramework.Controls.MetroButton();
            this.btnClose = new MetroFramework.Controls.MetroButton();
            this.btnSave = new MetroFramework.Controls.MetroButton();
            this.lblApprovedBy = new MetroFramework.Controls.MetroLabel();
            this.lblTransactionAmount = new MetroFramework.Controls.MetroLabel();
            this.lblTransactionDate = new MetroFramework.Controls.MetroLabel();
            this.lblTransactionType = new MetroFramework.Controls.MetroLabel();
            this.lblTransactionId = new MetroFramework.Controls.MetroLabel();
            this.lblTitle = new MetroFramework.Controls.MetroLabel();
            this.cmbApprovedBy = new MetroFramework.Controls.MetroComboBox();
            this.SuspendLayout();
            // 
            // cmbTypeName
            // 
            this.cmbTypeName.FormattingEnabled = true;
            this.cmbTypeName.ItemHeight = 23;
            this.cmbTypeName.Items.AddRange(new object[] {
            "Software Expense",
            "Hardware Expense",
            "Salary Payment",
            "Client Payment",
            "Office Rent"});
            this.cmbTypeName.Location = new System.Drawing.Point(400, 161);
            this.cmbTypeName.Name = "cmbTypeName";
            this.cmbTypeName.Size = new System.Drawing.Size(318, 29);
            this.cmbTypeName.TabIndex = 46;
            this.cmbTypeName.UseSelectable = true;
            // 
            // dtpTransactionDate
            // 
            this.dtpTransactionDate.Location = new System.Drawing.Point(400, 228);
            this.dtpTransactionDate.MinimumSize = new System.Drawing.Size(0, 29);
            this.dtpTransactionDate.Name = "dtpTransactionDate";
            this.dtpTransactionDate.Size = new System.Drawing.Size(318, 29);
            this.dtpTransactionDate.TabIndex = 45;
            // 
            // txtTransactionAmount
            // 
            // 
            // 
            // 
            this.txtTransactionAmount.CustomButton.Image = null;
            this.txtTransactionAmount.CustomButton.Location = new System.Drawing.Point(296, 1);
            this.txtTransactionAmount.CustomButton.Name = "";
            this.txtTransactionAmount.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.txtTransactionAmount.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtTransactionAmount.CustomButton.TabIndex = 1;
            this.txtTransactionAmount.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtTransactionAmount.CustomButton.UseSelectable = true;
            this.txtTransactionAmount.CustomButton.Visible = false;
            this.txtTransactionAmount.Lines = new string[0];
            this.txtTransactionAmount.Location = new System.Drawing.Point(400, 298);
            this.txtTransactionAmount.MaxLength = 32767;
            this.txtTransactionAmount.Name = "txtTransactionAmount";
            this.txtTransactionAmount.PasswordChar = '\0';
            this.txtTransactionAmount.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtTransactionAmount.SelectedText = "";
            this.txtTransactionAmount.SelectionLength = 0;
            this.txtTransactionAmount.SelectionStart = 0;
            this.txtTransactionAmount.ShortcutsEnabled = true;
            this.txtTransactionAmount.Size = new System.Drawing.Size(318, 23);
            this.txtTransactionAmount.TabIndex = 44;
            this.txtTransactionAmount.UseSelectable = true;
            this.txtTransactionAmount.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtTransactionAmount.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // txtTransactionId
            // 
            // 
            // 
            // 
            this.txtTransactionId.CustomButton.Image = null;
            this.txtTransactionId.CustomButton.Location = new System.Drawing.Point(296, 1);
            this.txtTransactionId.CustomButton.Name = "";
            this.txtTransactionId.CustomButton.Size = new System.Drawing.Size(21, 21);
            this.txtTransactionId.CustomButton.Style = MetroFramework.MetroColorStyle.Blue;
            this.txtTransactionId.CustomButton.TabIndex = 1;
            this.txtTransactionId.CustomButton.Theme = MetroFramework.MetroThemeStyle.Light;
            this.txtTransactionId.CustomButton.UseSelectable = true;
            this.txtTransactionId.CustomButton.Visible = false;
            this.txtTransactionId.Lines = new string[0];
            this.txtTransactionId.Location = new System.Drawing.Point(400, 100);
            this.txtTransactionId.MaxLength = 32767;
            this.txtTransactionId.Name = "txtTransactionId";
            this.txtTransactionId.PasswordChar = '\0';
            this.txtTransactionId.ReadOnly = true;
            this.txtTransactionId.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.txtTransactionId.SelectedText = "";
            this.txtTransactionId.SelectionLength = 0;
            this.txtTransactionId.SelectionStart = 0;
            this.txtTransactionId.ShortcutsEnabled = true;
            this.txtTransactionId.Size = new System.Drawing.Size(318, 23);
            this.txtTransactionId.TabIndex = 42;
            this.txtTransactionId.UseSelectable = true;
            this.txtTransactionId.WaterMarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(109)))), ((int)(((byte)(109)))));
            this.txtTransactionId.WaterMarkFont = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Pixel);
            // 
            // btnEdit
            // 
            this.btnEdit.Location = new System.Drawing.Point(685, 529);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(108, 53);
            this.btnEdit.TabIndex = 41;
            this.btnEdit.Text = "Edit";
            this.btnEdit.UseSelectable = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(898, 10);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(41, 30);
            this.btnClose.TabIndex = 40;
            this.btnClose.Text = "X";
            this.btnClose.UseSelectable = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(820, 529);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(108, 53);
            this.btnSave.TabIndex = 38;
            this.btnSave.Text = "Save";
            this.btnSave.UseSelectable = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // lblApprovedBy
            // 
            this.lblApprovedBy.AutoSize = true;
            this.lblApprovedBy.Location = new System.Drawing.Point(205, 368);
            this.lblApprovedBy.Name = "lblApprovedBy";
            this.lblApprovedBy.Size = new System.Drawing.Size(86, 19);
            this.lblApprovedBy.TabIndex = 37;
            this.lblApprovedBy.Text = "Approved By";
            // 
            // lblTransactionAmount
            // 
            this.lblTransactionAmount.AutoSize = true;
            this.lblTransactionAmount.Location = new System.Drawing.Point(235, 298);
            this.lblTransactionAmount.Name = "lblTransactionAmount";
            this.lblTransactionAmount.Size = new System.Drawing.Size(56, 19);
            this.lblTransactionAmount.TabIndex = 36;
            this.lblTransactionAmount.Text = "Amount";
            // 
            // lblTransactionDate
            // 
            this.lblTransactionDate.AutoSize = true;
            this.lblTransactionDate.Location = new System.Drawing.Point(255, 228);
            this.lblTransactionDate.Name = "lblTransactionDate";
            this.lblTransactionDate.Size = new System.Drawing.Size(36, 19);
            this.lblTransactionDate.TabIndex = 35;
            this.lblTransactionDate.Text = "Date";
            // 
            // lblTransactionType
            // 
            this.lblTransactionType.AutoSize = true;
            this.lblTransactionType.Location = new System.Drawing.Point(255, 161);
            this.lblTransactionType.Name = "lblTransactionType";
            this.lblTransactionType.Size = new System.Drawing.Size(36, 19);
            this.lblTransactionType.TabIndex = 34;
            this.lblTransactionType.Text = "Type";
            // 
            // lblTransactionId
            // 
            this.lblTransactionId.AutoSize = true;
            this.lblTransactionId.Location = new System.Drawing.Point(270, 100);
            this.lblTransactionId.Name = "lblTransactionId";
            this.lblTransactionId.Size = new System.Drawing.Size(21, 19);
            this.lblTransactionId.TabIndex = 33;
            this.lblTransactionId.Text = "ID";
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Location = new System.Drawing.Point(360, 21);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(115, 19);
            this.lblTitle.TabIndex = 32;
            this.lblTitle.Text = "Transaction Details";
            // 
            // cmbApprovedBy
            // 
            this.cmbApprovedBy.FormattingEnabled = true;
            this.cmbApprovedBy.ItemHeight = 23;
            this.cmbApprovedBy.Items.AddRange(new object[] {
            "Owner-01",
            "Manager-01"});
            this.cmbApprovedBy.Location = new System.Drawing.Point(400, 368);
            this.cmbApprovedBy.Name = "cmbApprovedBy";
            this.cmbApprovedBy.Size = new System.Drawing.Size(318, 29);
            this.cmbApprovedBy.TabIndex = 47;
            this.cmbApprovedBy.UseSelectable = true;
            // 
            // UCTransactionDetails
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.cmbApprovedBy);
            this.Controls.Add(this.cmbTypeName);
            this.Controls.Add(this.dtpTransactionDate);
            this.Controls.Add(this.txtTransactionAmount);
            this.Controls.Add(this.txtTransactionId);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.lblApprovedBy);
            this.Controls.Add(this.lblTransactionAmount);
            this.Controls.Add(this.lblTransactionDate);
            this.Controls.Add(this.lblTransactionType);
            this.Controls.Add(this.lblTransactionId);
            this.Controls.Add(this.lblTitle);
            this.Name = "UCTransactionDetails";
            this.Size = new System.Drawing.Size(952, 678);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private MetroFramework.Controls.MetroComboBox cmbTypeName;
        private MetroFramework.Controls.MetroDateTime dtpTransactionDate;
        private MetroFramework.Controls.MetroTextBox txtTransactionAmount;
        private MetroFramework.Controls.MetroTextBox txtTransactionId;
        private MetroFramework.Controls.MetroButton btnEdit;
        private MetroFramework.Controls.MetroButton btnClose;
        private MetroFramework.Controls.MetroButton btnSave;
        private MetroFramework.Controls.MetroLabel lblApprovedBy;
        private MetroFramework.Controls.MetroLabel lblTransactionAmount;
        private MetroFramework.Controls.MetroLabel lblTransactionDate;
        private MetroFramework.Controls.MetroLabel lblTransactionType;
        private MetroFramework.Controls.MetroLabel lblTransactionId;
        private MetroFramework.Controls.MetroLabel lblTitle;
        private MetroFramework.Controls.MetroComboBox cmbApprovedBy;
    }
}
