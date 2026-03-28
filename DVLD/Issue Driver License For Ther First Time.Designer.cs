namespace DVLD
{
    partial class Issue_Driver_License_For_Ther_First_Time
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
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.btnIssue = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.ctrlAppBasicInfo1 = new DVLD.ctrlAppBasicInfo();
            this.ctrlDeivingLicenseApplicationInfo1 = new DVLD.ctrlDeivingLicenseApplicationInfo();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(56, 372);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(76, 20);
            this.label1.TabIndex = 2;
            this.label1.Text = "Notes : ";
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(206, 372);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(865, 86);
            this.textBox1.TabIndex = 4;
            // 
            // btnIssue
            // 
            this.btnIssue.BackColor = System.Drawing.Color.White;
            this.btnIssue.Image = global::DVLD.Properties.Resources.IssueDrivingLicense_321;
            this.btnIssue.Location = new System.Drawing.Point(954, 464);
            this.btnIssue.Name = "btnIssue";
            this.btnIssue.Size = new System.Drawing.Size(117, 44);
            this.btnIssue.TabIndex = 13;
            this.btnIssue.Text = "Issue";
            this.btnIssue.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnIssue.UseVisualStyleBackColor = false;
            this.btnIssue.Click += new System.EventHandler(this.btnIssue_Click);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.White;
            this.btnClose.Image = global::DVLD.Properties.Resources.Close_32;
            this.btnClose.Location = new System.Drawing.Point(831, 464);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(117, 44);
            this.btnClose.TabIndex = 12;
            this.btnClose.Text = "Close";
            this.btnClose.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::DVLD.Properties.Resources.Notes_32;
            this.pictureBox1.Location = new System.Drawing.Point(152, 372);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(34, 29);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 3;
            this.pictureBox1.TabStop = false;
            // 
            // ctrlAppBasicInfo1
            // 
            this.ctrlAppBasicInfo1.Applicant = "ID : ";
            this.ctrlAppBasicInfo1.CreatedByUser = "ID : ";
            this.ctrlAppBasicInfo1.Date = "ID : ";
            this.ctrlAppBasicInfo1.Fees = "ID : ";
            this.ctrlAppBasicInfo1.ID = "ID : ";
            this.ctrlAppBasicInfo1.Location = new System.Drawing.Point(12, 123);
            this.ctrlAppBasicInfo1.Name = "ctrlAppBasicInfo1";
            this.ctrlAppBasicInfo1.Size = new System.Drawing.Size(1059, 228);
            this.ctrlAppBasicInfo1.Status = "ID : ";
            this.ctrlAppBasicInfo1.StatusDate = "ID : ";
            this.ctrlAppBasicInfo1.TabIndex = 1;
            this.ctrlAppBasicInfo1.Type = "ID : ";
            // 
            // ctrlDeivingLicenseApplicationInfo1
            // 
            this.ctrlDeivingLicenseApplicationInfo1.ClassName = "D.App ID : ";
            this.ctrlDeivingLicenseApplicationInfo1.DLAppID = "D.App ID : ";
            this.ctrlDeivingLicenseApplicationInfo1.Location = new System.Drawing.Point(12, 12);
            this.ctrlDeivingLicenseApplicationInfo1.Name = "ctrlDeivingLicenseApplicationInfo1";
            this.ctrlDeivingLicenseApplicationInfo1.PassedTest = "0/3";
            this.ctrlDeivingLicenseApplicationInfo1.Size = new System.Drawing.Size(1059, 104);
            this.ctrlDeivingLicenseApplicationInfo1.TabIndex = 0;
            // 
            // Issue_Driver_License_For_Ther_First_Time
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1083, 524);
            this.Controls.Add(this.btnIssue);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.ctrlAppBasicInfo1);
            this.Controls.Add(this.ctrlDeivingLicenseApplicationInfo1);
            this.Name = "Issue_Driver_License_For_Ther_First_Time";
            this.Text = "Issue_Driver_License_For_Ther_First_Time";
            this.Load += new System.EventHandler(this.Issue_Driver_License_For_Ther_First_Time_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ctrlDeivingLicenseApplicationInfo ctrlDeivingLicenseApplicationInfo1;
        private ctrlAppBasicInfo ctrlAppBasicInfo1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button btnIssue;
        private System.Windows.Forms.Button btnClose;
    }
}