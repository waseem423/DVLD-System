namespace DVLD
{
    partial class Renew_Local_Driving_License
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
            this.label1 = new System.Windows.Forms.Label();
            this.application_New_License_Info1 = new DVLD.Application_New_License_Info();
            this.btnRenew = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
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
            this.ctrlDriverLicenseInfo1.Location = new System.Drawing.Point(11, 106);
            this.ctrlDriverLicenseInfo1.Name = "ctrlDriverLicenseInfo1";
            this.ctrlDriverLicenseInfo1.NationalNo = "[???]";
            this.ctrlDriverLicenseInfo1.Notes = "[???]";
            this.ctrlDriverLicenseInfo1.Size = new System.Drawing.Size(1022, 420);
            this.ctrlDriverLicenseInfo1.TabIndex = 22;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnSearchLLD);
            this.groupBox1.Controls.Add(this.textBox1);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Location = new System.Drawing.Point(11, 39);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(764, 68);
            this.groupBox1.TabIndex = 21;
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
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label1.Location = new System.Drawing.Point(330, 4);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(382, 32);
            this.label1.TabIndex = 20;
            this.label1.Text = "Renew License Application";
            // 
            // application_New_License_Info1
            // 
            this.application_New_License_Info1.ApplicationDate = "[???]";
            this.application_New_License_Info1.ApplicationFees = "[???]";
            this.application_New_License_Info1.CreatedBy = "[???]";
            this.application_New_License_Info1.ExpirationDate = "[???]";
            this.application_New_License_Info1.IssueDate = "[???]";
            this.application_New_License_Info1.LicenseFees = "[???]";
            this.application_New_License_Info1.Location = new System.Drawing.Point(13, 533);
            this.application_New_License_Info1.Name = "application_New_License_Info1";
            this.application_New_License_Info1.Notes = "";
            this.application_New_License_Info1.OldLicenseID = "[???]";
            this.application_New_License_Info1.RenewedLicenseID = "[???]";
            this.application_New_License_Info1.RLApplicationID = "[???]";
            this.application_New_License_Info1.Size = new System.Drawing.Size(1020, 345);
            this.application_New_License_Info1.TabIndex = 23;
            this.application_New_License_Info1.TotalFees = "[???]";
            // 
            // btnRenew
            // 
            this.btnRenew.BackColor = System.Drawing.Color.White;
            this.btnRenew.Enabled = false;
            this.btnRenew.Image = global::DVLD.Properties.Resources.Renew_Driving_License_322;
            this.btnRenew.Location = new System.Drawing.Point(884, 884);
            this.btnRenew.Name = "btnRenew";
            this.btnRenew.Size = new System.Drawing.Size(117, 44);
            this.btnRenew.TabIndex = 25;
            this.btnRenew.Text = "Renew";
            this.btnRenew.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnRenew.UseVisualStyleBackColor = false;
            this.btnRenew.Click += new System.EventHandler(this.btnRenew_Click);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.White;
            this.btnClose.Image = global::DVLD.Properties.Resources.Close_32;
            this.btnClose.Location = new System.Drawing.Point(761, 884);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(117, 44);
            this.btnClose.TabIndex = 24;
            this.btnClose.Text = "Close";
            this.btnClose.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // Renew_Local_Driving_License
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1036, 1100);
            this.Controls.Add(this.btnRenew);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.application_New_License_Info1);
            this.Controls.Add(this.ctrlDriverLicenseInfo1);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label1);
            this.Name = "Renew_Local_Driving_License";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "Renew_Local_Driving_License";
            this.Load += new System.EventHandler(this.Renew_Local_Driving_License_Load);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ctrlDriverLicenseInfo ctrlDriverLicenseInfo1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnSearchLLD;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private Application_New_License_Info application_New_License_Info1;
        private System.Windows.Forms.Button btnRenew;
        private System.Windows.Forms.Button btnClose;
    }
}