namespace DVLD
{
    partial class internationalLicesnes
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
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnSearchLLD = new System.Windows.Forms.Button();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btnIssue = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.linkLabelShowLicenseHistory = new System.Windows.Forms.LinkLabel();
            this.linkLabelShowLicensesInfo = new System.Windows.Forms.LinkLabel();
            this.ctrlApplicationInfo1 = new DVLD.ctrlApplicationInfo();
            this.ctrlDriverLicenseInfo1 = new DVLD.ctrlDriverLicenseInfo();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label1.Location = new System.Drawing.Point(331, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(290, 32);
            this.label1.TabIndex = 1;
            this.label1.Text = "Internationl LIcense ";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnSearchLLD);
            this.groupBox1.Controls.Add(this.textBox1);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Location = new System.Drawing.Point(12, 44);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(764, 68);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Filter";
            // 
            // btnSearchLLD
            // 
            this.btnSearchLLD.BackColor = System.Drawing.Color.White;
            this.btnSearchLLD.Image = global::DVLD.Properties.Resources.License_View_321;
            this.btnSearchLLD.Location = new System.Drawing.Point(604, 20);
            this.btnSearchLLD.Name = "btnSearchLLD";
            this.btnSearchLLD.Size = new System.Drawing.Size(71, 41);
            this.btnSearchLLD.TabIndex = 2;
            this.btnSearchLLD.UseVisualStyleBackColor = false;
            this.btnSearchLLD.Click += new System.EventHandler(this.btnSearchLLD_Click);
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(224, 29);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(344, 22);
            this.textBox1.TabIndex = 1;
            this.textBox1.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBox1_KeyPress);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(35, 27);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(133, 25);
            this.label2.TabIndex = 0;
            this.label2.Text = "License ID : ";
            // 
            // btnIssue
            // 
            this.btnIssue.BackColor = System.Drawing.Color.White;
            this.btnIssue.Enabled = false;
            this.btnIssue.Image = global::DVLD.Properties.Resources.International_32;
            this.btnIssue.Location = new System.Drawing.Point(918, 812);
            this.btnIssue.Name = "btnIssue";
            this.btnIssue.Size = new System.Drawing.Size(117, 44);
            this.btnIssue.TabIndex = 15;
            this.btnIssue.Text = "Issue";
            this.btnIssue.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnIssue.UseVisualStyleBackColor = false;
            this.btnIssue.Click += new System.EventHandler(this.btnIssue_Click);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.White;
            this.btnClose.Image = global::DVLD.Properties.Resources.Close_32;
            this.btnClose.Location = new System.Drawing.Point(795, 812);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(117, 44);
            this.btnClose.TabIndex = 14;
            this.btnClose.Text = "Close";
            this.btnClose.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnClose.UseVisualStyleBackColor = false;
            // 
            // linkLabelShowLicenseHistory
            // 
            this.linkLabelShowLicenseHistory.AutoSize = true;
            this.linkLabelShowLicenseHistory.Enabled = false;
            this.linkLabelShowLicenseHistory.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.linkLabelShowLicenseHistory.Location = new System.Drawing.Point(5, 826);
            this.linkLabelShowLicenseHistory.Name = "linkLabelShowLicenseHistory";
            this.linkLabelShowLicenseHistory.Size = new System.Drawing.Size(192, 22);
            this.linkLabelShowLicenseHistory.TabIndex = 17;
            this.linkLabelShowLicenseHistory.TabStop = true;
            this.linkLabelShowLicenseHistory.Text = "Show Licenses History";
            this.linkLabelShowLicenseHistory.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabelShowLicenseHistory_LinkClicked);
            // 
            // linkLabelShowLicensesInfo
            // 
            this.linkLabelShowLicensesInfo.AutoSize = true;
            this.linkLabelShowLicensesInfo.Enabled = false;
            this.linkLabelShowLicensesInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.linkLabelShowLicensesInfo.Location = new System.Drawing.Point(280, 826);
            this.linkLabelShowLicensesInfo.Name = "linkLabelShowLicensesInfo";
            this.linkLabelShowLicensesInfo.Size = new System.Drawing.Size(165, 22);
            this.linkLabelShowLicensesInfo.TabIndex = 18;
            this.linkLabelShowLicensesInfo.TabStop = true;
            this.linkLabelShowLicensesInfo.Text = "Show Licenses Info";
            this.linkLabelShowLicensesInfo.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabelShowLicensesInfo_LinkClicked);
            // 
            // ctrlApplicationInfo1
            // 
            this.ctrlApplicationInfo1.ApplicationDate = "[???]";
            this.ctrlApplicationInfo1.CreatedBy = "[???]";
            this.ctrlApplicationInfo1.ExpirationDate = "[???]";
            this.ctrlApplicationInfo1.Fees = "[???]";
            this.ctrlApplicationInfo1.ILApplicationID = "[???]";
            this.ctrlApplicationInfo1.ILLicenseID = "[???]";
            this.ctrlApplicationInfo1.IssueDate = "[???]";
            this.ctrlApplicationInfo1.LocalLicenseID = "[???]";
            this.ctrlApplicationInfo1.Location = new System.Drawing.Point(8, 556);
            this.ctrlApplicationInfo1.Name = "ctrlApplicationInfo1";
            this.ctrlApplicationInfo1.Size = new System.Drawing.Size(1027, 250);
            this.ctrlApplicationInfo1.TabIndex = 16;
            // 
            // ctrlDriverLicenseInfo1
            // 
            this.ctrlDriverLicenseInfo1.Class = "[???]";
            this.ctrlDriverLicenseInfo1.DateOfBirth = "[???]";
            this.ctrlDriverLicenseInfo1.DriverID = "[???]";
            this.ctrlDriverLicenseInfo1.DriverName = "[???]";
            this.ctrlDriverLicenseInfo1.ExpirationDate = "[???]";
            this.ctrlDriverLicenseInfo1.Gendor = "[???]";
            this.ctrlDriverLicenseInfo1.ImagePath = null;
            this.ctrlDriverLicenseInfo1.IsActive = "[???]";
            this.ctrlDriverLicenseInfo1.IsDetained = "[???]";
            this.ctrlDriverLicenseInfo1.IssueDate = "00/Oct/2025";
            this.ctrlDriverLicenseInfo1.IssueReason = "[???]";
            this.ctrlDriverLicenseInfo1.LicenseID = "[???]";
            this.ctrlDriverLicenseInfo1.Location = new System.Drawing.Point(13, 119);
            this.ctrlDriverLicenseInfo1.Name = "ctrlDriverLicenseInfo1";
            this.ctrlDriverLicenseInfo1.NationalNo = "[???]";
            this.ctrlDriverLicenseInfo1.Notes = "[???]";
            this.ctrlDriverLicenseInfo1.Size = new System.Drawing.Size(1022, 431);
            this.ctrlDriverLicenseInfo1.TabIndex = 19;
            // 
            // internationalLicesnes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1057, 925);
            this.Controls.Add(this.ctrlDriverLicenseInfo1);
            this.Controls.Add(this.linkLabelShowLicensesInfo);
            this.Controls.Add(this.linkLabelShowLicenseHistory);
            this.Controls.Add(this.ctrlApplicationInfo1);
            this.Controls.Add(this.btnIssue);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label1);
            this.Name = "internationalLicesnes";
            this.Text = "internationalLicesnes";
            this.Load += new System.EventHandler(this.internationalLicesnes_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnSearchLLD;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnIssue;
        private System.Windows.Forms.Button btnClose;
        private ctrlApplicationInfo ctrlApplicationInfo1;
        private System.Windows.Forms.LinkLabel linkLabelShowLicenseHistory;
        private System.Windows.Forms.LinkLabel linkLabelShowLicensesInfo;
        private ctrlDriverLicenseInfo ctrlDriverLicenseInfo1;
    }
}