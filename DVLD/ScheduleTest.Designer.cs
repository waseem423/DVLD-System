namespace DVLD
{
    partial class ScheduleTest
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
            this.btnSave = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.ctrlRetakeApplicationInfo1 = new DVLD.ctrlRetakeApplicationInfo();
            this.ctrlSchedulTest1 = new DVLD.ctrlSchedulTest();
            this.pictureBoxMode = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxMode)).BeginInit();
            this.SuspendLayout();
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.White;
            this.btnSave.Image = global::DVLD.Properties.Resources.Save_32;
            this.btnSave.Location = new System.Drawing.Point(409, 560);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(122, 52);
            this.btnSave.TabIndex = 13;
            this.btnSave.Text = "Save";
            this.btnSave.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.White;
            this.btnClose.Image = global::DVLD.Properties.Resources.Close_32;
            this.btnClose.Location = new System.Drawing.Point(211, 631);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(122, 52);
            this.btnClose.TabIndex = 12;
            this.btnClose.Text = "Close";
            this.btnClose.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // ctrlRetakeApplicationInfo1
            // 
            this.ctrlRetakeApplicationInfo1.Location = new System.Drawing.Point(17, 444);
            this.ctrlRetakeApplicationInfo1.Name = "ctrlRetakeApplicationInfo1";
            this.ctrlRetakeApplicationInfo1.RAppFees = "5";
            this.ctrlRetakeApplicationInfo1.RTestAppID = "N/A";
            this.ctrlRetakeApplicationInfo1.Size = new System.Drawing.Size(524, 110);
            this.ctrlRetakeApplicationInfo1.TabIndex = 14;
            this.ctrlRetakeApplicationInfo1.TotalFees = "10";
            // 
            // ctrlSchedulTest1
            // 
            this.ctrlSchedulTest1.AppointmentDate = new System.DateTime(2025, 10, 20, 17, 58, 48, 451);
            this.ctrlSchedulTest1.AppointmentDateEnabled = true;
            this.ctrlSchedulTest1.AppointmentDateVisible = true;
            this.ctrlSchedulTest1.Date = "label3";
            this.ctrlSchedulTest1.DateVisible = true;
            this.ctrlSchedulTest1.DClass = "label3";
            this.ctrlSchedulTest1.DLAppID = "label3";
            this.ctrlSchedulTest1.DriverName = "label3";
            this.ctrlSchedulTest1.Fees = "Fees : ";
            this.ctrlSchedulTest1.Location = new System.Drawing.Point(12, 12);
            this.ctrlSchedulTest1.Mode = "Schedule Test";
            this.ctrlSchedulTest1.Name = "ctrlSchedulTest1";
            this.ctrlSchedulTest1.Size = new System.Drawing.Size(529, 613);
            this.ctrlSchedulTest1.Statementlocked = false;
            this.ctrlSchedulTest1.TabIndex = 0;
            this.ctrlSchedulTest1.TestID = "Not Taken Yet";
            this.ctrlSchedulTest1.TestIDVisible = true;
            this.ctrlSchedulTest1.Trail = "label3";
            // 
            // pictureBoxMode
            // 
            this.pictureBoxMode.Image = global::DVLD.Properties.Resources.Vision_512;
            this.pictureBoxMode.Location = new System.Drawing.Point(17, 28);
            this.pictureBoxMode.Name = "pictureBoxMode";
            this.pictureBoxMode.Size = new System.Drawing.Size(514, 101);
            this.pictureBoxMode.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxMode.TabIndex = 15;
            this.pictureBoxMode.TabStop = false;
            // 
            // ScheduleTest
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(543, 695);
            this.Controls.Add(this.pictureBoxMode);
            this.Controls.Add(this.ctrlRetakeApplicationInfo1);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.ctrlSchedulTest1);
            this.Name = "ScheduleTest";
            this.Text = "ScheduleTest";
            this.Load += new System.EventHandler(this.ScheduleTest_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxMode)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private ctrlSchedulTest ctrlSchedulTest1;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnClose;
        private ctrlRetakeApplicationInfo ctrlRetakeApplicationInfo1;
        private System.Windows.Forms.PictureBox pictureBoxMode;
    }
}