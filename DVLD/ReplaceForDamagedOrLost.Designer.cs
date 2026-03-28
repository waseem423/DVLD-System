namespace DVLD
{
    partial class ReplaceForDamagedOrLost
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
            this.ctrlDriverLicenseInfo1 = new DVLD.ctrlDriverLicenseInfo();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnSearchLLD = new System.Windows.Forms.Button();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.lblMode = new System.Windows.Forms.Label();
            this.btnRenew = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.ctrlApplicationInfoForLicenseReplacement1 = new DVLD.ctrlApplicationInfoForLicenseReplacement();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.radioButtonLostLicense = new System.Windows.Forms.RadioButton();
            this.radioButtonDamagedLicense = new System.Windows.Forms.RadioButton();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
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
            this.ctrlDriverLicenseInfo1.Location = new System.Drawing.Point(12, 110);
            this.ctrlDriverLicenseInfo1.Name = "ctrlDriverLicenseInfo1";
            this.ctrlDriverLicenseInfo1.NationalNo = "[???]";
            this.ctrlDriverLicenseInfo1.Notes = "[???]";
            this.ctrlDriverLicenseInfo1.Size = new System.Drawing.Size(1022, 420);
            this.ctrlDriverLicenseInfo1.TabIndex = 25;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnSearchLLD);
            this.groupBox1.Controls.Add(this.textBox1);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Location = new System.Drawing.Point(12, 43);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(764, 68);
            this.groupBox1.TabIndex = 24;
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
            // lblMode
            // 
            this.lblMode.AutoSize = true;
            this.lblMode.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMode.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblMode.Location = new System.Drawing.Point(264, 8);
            this.lblMode.Name = "lblMode";
            this.lblMode.Size = new System.Drawing.Size(489, 32);
            this.lblMode.TabIndex = 23;
            this.lblMode.Text = "Replacement for Damaged License";
            // 
            // btnRenew
            // 
            this.btnRenew.BackColor = System.Drawing.Color.White;
            this.btnRenew.Enabled = false;
            this.btnRenew.Image = global::DVLD.Properties.Resources.Renew_Driving_License_322;
            this.btnRenew.Location = new System.Drawing.Point(831, 729);
            this.btnRenew.Name = "btnRenew";
            this.btnRenew.Size = new System.Drawing.Size(195, 44);
            this.btnRenew.TabIndex = 27;
            this.btnRenew.Text = "Issue Replacement";
            this.btnRenew.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnRenew.UseVisualStyleBackColor = false;
            this.btnRenew.Click += new System.EventHandler(this.btnRenew_Click);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.White;
            this.btnClose.Image = global::DVLD.Properties.Resources.Close_32;
            this.btnClose.Location = new System.Drawing.Point(703, 729);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(117, 44);
            this.btnClose.TabIndex = 26;
            this.btnClose.Text = "Close";
            this.btnClose.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // ctrlApplicationInfoForLicenseReplacement1
            // 
            this.ctrlApplicationInfoForLicenseReplacement1.ApplicationDate = "[???]";
            this.ctrlApplicationInfoForLicenseReplacement1.ApplicationFees = "[???]";
            this.ctrlApplicationInfoForLicenseReplacement1.CreatedBy = "[???]";
            this.ctrlApplicationInfoForLicenseReplacement1.Location = new System.Drawing.Point(12, 536);
            this.ctrlApplicationInfoForLicenseReplacement1.LRApplicationID = "[???]";
            this.ctrlApplicationInfoForLicenseReplacement1.Name = "ctrlApplicationInfoForLicenseReplacement1";
            this.ctrlApplicationInfoForLicenseReplacement1.OldLicenseID = "[???]";
            this.ctrlApplicationInfoForLicenseReplacement1.ReplacedLicenseID = "[???]";
            this.ctrlApplicationInfoForLicenseReplacement1.Size = new System.Drawing.Size(1022, 187);
            this.ctrlApplicationInfoForLicenseReplacement1.TabIndex = 28;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.radioButtonLostLicense);
            this.groupBox2.Controls.Add(this.radioButtonDamagedLicense);
            this.groupBox2.Location = new System.Drawing.Point(809, 12);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(217, 100);
            this.groupBox2.TabIndex = 29;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Replacement For:";
            // 
            // radioButtonLostLicense
            // 
            this.radioButtonLostLicense.AutoSize = true;
            this.radioButtonLostLicense.Location = new System.Drawing.Point(7, 60);
            this.radioButtonLostLicense.Name = "radioButtonLostLicense";
            this.radioButtonLostLicense.Size = new System.Drawing.Size(103, 20);
            this.radioButtonLostLicense.TabIndex = 1;
            this.radioButtonLostLicense.Text = "Lost License";
            this.radioButtonLostLicense.UseVisualStyleBackColor = true;
            this.radioButtonLostLicense.CheckedChanged += new System.EventHandler(this.radioButtonLostLicense_CheckedChanged);
            // 
            // radioButtonDamagedLicense
            // 
            this.radioButtonDamagedLicense.AutoSize = true;
            this.radioButtonDamagedLicense.Checked = true;
            this.radioButtonDamagedLicense.Location = new System.Drawing.Point(5, 31);
            this.radioButtonDamagedLicense.Name = "radioButtonDamagedLicense";
            this.radioButtonDamagedLicense.Size = new System.Drawing.Size(139, 20);
            this.radioButtonDamagedLicense.TabIndex = 0;
            this.radioButtonDamagedLicense.TabStop = true;
            this.radioButtonDamagedLicense.Text = "Damaged License";
            this.radioButtonDamagedLicense.UseVisualStyleBackColor = true;
            this.radioButtonDamagedLicense.CheckedChanged += new System.EventHandler(this.radioButtonDamagedLicense_CheckedChanged);
            // 
            // ReplaceForDamagedOrLost
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1038, 927);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.ctrlApplicationInfoForLicenseReplacement1);
            this.Controls.Add(this.btnRenew);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.ctrlDriverLicenseInfo1);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.lblMode);
            this.Name = "ReplaceForDamagedOrLost";
            this.Text = "ReplaceForDamagedOrLost";
            this.Load += new System.EventHandler(this.ReplaceForDamagedOrLost_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ctrlDriverLicenseInfo ctrlDriverLicenseInfo1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnSearchLLD;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblMode;
        private System.Windows.Forms.Button btnRenew;
        private System.Windows.Forms.Button btnClose;
        private ctrlApplicationInfoForLicenseReplacement ctrlApplicationInfoForLicenseReplacement1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.RadioButton radioButtonLostLicense;
        private System.Windows.Forms.RadioButton radioButtonDamagedLicense;
    }
}