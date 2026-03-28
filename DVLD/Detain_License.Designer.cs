namespace DVLD
{
    partial class Detain_License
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
            this.lblMode = new System.Windows.Forms.Label();
            this.btnDetain = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.detainInfo1 = new DVLD.DetainInfo();
            this.ctrlDriverLicenseInfo1 = new DVLD.ctrlDriverLicenseInfo();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnSearchLLD);
            this.groupBox1.Controls.Add(this.textBox1);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Location = new System.Drawing.Point(12, 47);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(764, 68);
            this.groupBox1.TabIndex = 27;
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
            this.lblMode.Location = new System.Drawing.Point(437, 12);
            this.lblMode.Name = "lblMode";
            this.lblMode.Size = new System.Drawing.Size(217, 32);
            this.lblMode.TabIndex = 26;
            this.lblMode.Text = "Detain License";
            // 
            // btnDetain
            // 
            this.btnDetain.BackColor = System.Drawing.Color.White;
            this.btnDetain.Enabled = false;
            this.btnDetain.Image = global::DVLD.Properties.Resources.International_32;
            this.btnDetain.Location = new System.Drawing.Point(907, 705);
            this.btnDetain.Name = "btnDetain";
            this.btnDetain.Size = new System.Drawing.Size(117, 44);
            this.btnDetain.TabIndex = 31;
            this.btnDetain.Text = "Detain";
            this.btnDetain.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnDetain.UseVisualStyleBackColor = false;
            this.btnDetain.Click += new System.EventHandler(this.btnDetain_Click);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.White;
            this.btnClose.Image = global::DVLD.Properties.Resources.Close_32;
            this.btnClose.Location = new System.Drawing.Point(779, 705);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(117, 44);
            this.btnClose.TabIndex = 30;
            this.btnClose.Text = "Close";
            this.btnClose.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // detainInfo1
            // 
            this.detainInfo1.CreatedBy = "[???]";
            this.detainInfo1.DetainDate = "[???]";
            this.detainInfo1.DetainID = "[???]";
            this.detainInfo1.FineFees = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.detainInfo1.LicenseID = "[???]";
            this.detainInfo1.Location = new System.Drawing.Point(13, 541);
            this.detainInfo1.Name = "detainInfo1";
            this.detainInfo1.Size = new System.Drawing.Size(1021, 158);
            this.detainInfo1.TabIndex = 32;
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
            this.ctrlDriverLicenseInfo1.Location = new System.Drawing.Point(12, 114);
            this.ctrlDriverLicenseInfo1.Name = "ctrlDriverLicenseInfo1";
            this.ctrlDriverLicenseInfo1.NationalNo = "[???]";
            this.ctrlDriverLicenseInfo1.Notes = "[???]";
            this.ctrlDriverLicenseInfo1.Size = new System.Drawing.Size(1022, 420);
            this.ctrlDriverLicenseInfo1.TabIndex = 28;
            // 
            // Detain_License
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1036, 784);
            this.Controls.Add(this.detainInfo1);
            this.Controls.Add(this.btnDetain);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.ctrlDriverLicenseInfo1);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.lblMode);
            this.Name = "Detain_License";
            this.Text = "Detain_License";
            this.Load += new System.EventHandler(this.Detain_License_Load);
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
        private System.Windows.Forms.Label lblMode;
        private System.Windows.Forms.Button btnDetain;
        private System.Windows.Forms.Button btnClose;
        private DetainInfo detainInfo1;
    }
}