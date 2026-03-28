namespace DVLD
{
    partial class Release_Detained_License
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnSearchLLD = new System.Windows.Forms.Button();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btnRelease = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.ctrlDriverLicenseInfo1 = new DVLD.ctrlDriverLicenseInfo();
            this.lblMode = new System.Windows.Forms.Label();
            this.ctrlDetainInfo1 = new DVLD.ctrlDetainInfo();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnSearchLLD);
            this.groupBox1.Controls.Add(this.textBox1);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Location = new System.Drawing.Point(12, 39);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(764, 68);
            this.groupBox1.TabIndex = 34;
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
            // btnRelease
            // 
            this.btnRelease.BackColor = System.Drawing.Color.White;
            this.btnRelease.Enabled = false;
            this.btnRelease.Image = global::DVLD.Properties.Resources.Release_Detained_License_32;
            this.btnRelease.Location = new System.Drawing.Point(881, 731);
            this.btnRelease.Name = "btnRelease";
            this.btnRelease.Size = new System.Drawing.Size(143, 44);
            this.btnRelease.TabIndex = 37;
            this.btnRelease.Text = "Release";
            this.btnRelease.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnRelease.UseVisualStyleBackColor = false;
            this.btnRelease.Click += new System.EventHandler(this.btnRelease_Click);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.White;
            this.btnClose.Image = global::DVLD.Properties.Resources.Close_32;
            this.btnClose.Location = new System.Drawing.Point(758, 731);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(117, 44);
            this.btnClose.TabIndex = 36;
            this.btnClose.Text = "Close";
            this.btnClose.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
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
            this.ctrlDriverLicenseInfo1.Location = new System.Drawing.Point(12, 106);
            this.ctrlDriverLicenseInfo1.Name = "ctrlDriverLicenseInfo1";
            this.ctrlDriverLicenseInfo1.NationalNo = "[???]";
            this.ctrlDriverLicenseInfo1.Notes = "[???]";
            this.ctrlDriverLicenseInfo1.Size = new System.Drawing.Size(1022, 420);
            this.ctrlDriverLicenseInfo1.TabIndex = 35;
            // 
            // lblMode
            // 
            this.lblMode.AutoSize = true;
            this.lblMode.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMode.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblMode.Location = new System.Drawing.Point(333, 4);
            this.lblMode.Name = "lblMode";
            this.lblMode.Size = new System.Drawing.Size(354, 32);
            this.lblMode.TabIndex = 33;
            this.lblMode.Text = "Release Detined License";
            // 
            // ctrlDetainInfo1
            // 
            this.ctrlDetainInfo1.ApplicationFees = "[???]";
            this.ctrlDetainInfo1.ApplicationID = "[???]";
            this.ctrlDetainInfo1.CreatedBy = "[???]";
            this.ctrlDetainInfo1.DetainDate = "[???]";
            this.ctrlDetainInfo1.DetainID = "[???]";
            this.ctrlDetainInfo1.FineFees = "[???]";
            this.ctrlDetainInfo1.LicenseID = "[???]";
            this.ctrlDetainInfo1.Location = new System.Drawing.Point(12, 517);
            this.ctrlDetainInfo1.Name = "ctrlDetainInfo1";
            this.ctrlDetainInfo1.Size = new System.Drawing.Size(1022, 208);
            this.ctrlDetainInfo1.TabIndex = 38;
            this.ctrlDetainInfo1.TotalFees = "[???]";
            // 
            // Release_Detained_License
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1036, 800);
            this.Controls.Add(this.ctrlDetainInfo1);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btnRelease);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.ctrlDriverLicenseInfo1);
            this.Controls.Add(this.lblMode);
            this.Name = "Release_Detained_License";
            this.Text = "Release_Detained_License";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnSearchLLD;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnRelease;
        private System.Windows.Forms.Button btnClose;
        private ctrlDriverLicenseInfo ctrlDriverLicenseInfo1;
        private System.Windows.Forms.Label lblMode;
        private ctrlDetainInfo ctrlDetainInfo1;
    }
}