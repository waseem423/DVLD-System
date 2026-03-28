namespace DVLD
{
    partial class Test_Appoinments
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
            this.components = new System.ComponentModel.Container();
            this.lblMode = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.DGVAppoinments = new System.Windows.Forms.DataGridView();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.editToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.takeTestToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.label3 = new System.Windows.Forms.Label();
            this.lblRecord = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnAddNewAppoinment = new System.Windows.Forms.Button();
            this.pictureBoxMode = new System.Windows.Forms.PictureBox();
            this.ctrlAppBasicInfo1 = new DVLD.ctrlAppBasicInfo();
            this.ctrlDeivingLicenseApplicationInfo1 = new DVLD.ctrlDeivingLicenseApplicationInfo();
            ((System.ComponentModel.ISupportInitialize)(this.DGVAppoinments)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxMode)).BeginInit();
            this.SuspendLayout();
            // 
            // lblMode
            // 
            this.lblMode.AutoSize = true;
            this.lblMode.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMode.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lblMode.Location = new System.Drawing.Point(329, 147);
            this.lblMode.Name = "lblMode";
            this.lblMode.Size = new System.Drawing.Size(411, 38);
            this.lblMode.TabIndex = 1;
            this.lblMode.Text = "Vision Test Appointments";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(10, 555);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(157, 25);
            this.label2.TabIndex = 5;
            this.label2.Text = "Appoinments : ";
            // 
            // DGVAppoinments
            // 
            this.DGVAppoinments.AllowUserToAddRows = false;
            this.DGVAppoinments.AllowUserToDeleteRows = false;
            this.DGVAppoinments.BackgroundColor = System.Drawing.Color.White;
            this.DGVAppoinments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGVAppoinments.ContextMenuStrip = this.contextMenuStrip1;
            this.DGVAppoinments.Location = new System.Drawing.Point(12, 593);
            this.DGVAppoinments.Name = "DGVAppoinments";
            this.DGVAppoinments.ReadOnly = true;
            this.DGVAppoinments.RowHeadersWidth = 51;
            this.DGVAppoinments.RowTemplate.Height = 24;
            this.DGVAppoinments.Size = new System.Drawing.Size(1060, 136);
            this.DGVAppoinments.TabIndex = 6;
            this.DGVAppoinments.CellMouseDown += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.DGVAppoinments_CellMouseDown);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.editToolStripMenuItem,
            this.takeTestToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(154, 80);
            // 
            // editToolStripMenuItem
            // 
            this.editToolStripMenuItem.Image = global::DVLD.Properties.Resources.edit_32;
            this.editToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.editToolStripMenuItem.Name = "editToolStripMenuItem";
            this.editToolStripMenuItem.Size = new System.Drawing.Size(153, 38);
            this.editToolStripMenuItem.Text = "Edit";
            this.editToolStripMenuItem.Click += new System.EventHandler(this.editToolStripMenuItem_Click);
            // 
            // takeTestToolStripMenuItem
            // 
            this.takeTestToolStripMenuItem.Image = global::DVLD.Properties.Resources.PassedTests_321;
            this.takeTestToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.takeTestToolStripMenuItem.Name = "takeTestToolStripMenuItem";
            this.takeTestToolStripMenuItem.Size = new System.Drawing.Size(153, 38);
            this.takeTestToolStripMenuItem.Text = "Take Test";
            this.takeTestToolStripMenuItem.Click += new System.EventHandler(this.takeTestToolStripMenuItem_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(10, 745);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(117, 25);
            this.label3.TabIndex = 7;
            this.label3.Text = "# Record : ";
            // 
            // lblRecord
            // 
            this.lblRecord.AutoSize = true;
            this.lblRecord.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRecord.ForeColor = System.Drawing.Color.Green;
            this.lblRecord.Location = new System.Drawing.Point(133, 745);
            this.lblRecord.Name = "lblRecord";
            this.lblRecord.Size = new System.Drawing.Size(24, 25);
            this.lblRecord.TabIndex = 8;
            this.lblRecord.Text = "9";
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.White;
            this.btnClose.Image = global::DVLD.Properties.Resources.Close_32;
            this.btnClose.Location = new System.Drawing.Point(954, 735);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(118, 50);
            this.btnClose.TabIndex = 11;
            this.btnClose.Text = "Close";
            this.btnClose.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnAddNewAppoinment
            // 
            this.btnAddNewAppoinment.BackColor = System.Drawing.Color.White;
            this.btnAddNewAppoinment.Image = global::DVLD.Properties.Resources.AddAppointment_32;
            this.btnAddNewAppoinment.Location = new System.Drawing.Point(1006, 535);
            this.btnAddNewAppoinment.Name = "btnAddNewAppoinment";
            this.btnAddNewAppoinment.Size = new System.Drawing.Size(66, 45);
            this.btnAddNewAppoinment.TabIndex = 4;
            this.btnAddNewAppoinment.UseVisualStyleBackColor = false;
            this.btnAddNewAppoinment.Click += new System.EventHandler(this.btnAddNewAppoinment_Click);
            // 
            // pictureBoxMode
            // 
            this.pictureBoxMode.Dock = System.Windows.Forms.DockStyle.Top;
            this.pictureBoxMode.Image = global::DVLD.Properties.Resources.driving_test_512;
            this.pictureBoxMode.Location = new System.Drawing.Point(0, 0);
            this.pictureBoxMode.Name = "pictureBoxMode";
            this.pictureBoxMode.Size = new System.Drawing.Size(1087, 134);
            this.pictureBoxMode.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxMode.TabIndex = 0;
            this.pictureBoxMode.TabStop = false;
            // 
            // ctrlAppBasicInfo1
            // 
            this.ctrlAppBasicInfo1.Applicant = "ID : ";
            this.ctrlAppBasicInfo1.CreatedByUser = "ID : ";
            this.ctrlAppBasicInfo1.Date = "ID : ";
            this.ctrlAppBasicInfo1.Fees = "ID : ";
            this.ctrlAppBasicInfo1.ID = "ID : ";
            this.ctrlAppBasicInfo1.Location = new System.Drawing.Point(12, 301);
            this.ctrlAppBasicInfo1.Name = "ctrlAppBasicInfo1";
            this.ctrlAppBasicInfo1.Size = new System.Drawing.Size(1060, 228);
            this.ctrlAppBasicInfo1.Status = "ID : ";
            this.ctrlAppBasicInfo1.StatusDate = "ID : ";
            this.ctrlAppBasicInfo1.TabIndex = 3;
            this.ctrlAppBasicInfo1.Type = "ID : ";
            // 
            // ctrlDeivingLicenseApplicationInfo1
            // 
            this.ctrlDeivingLicenseApplicationInfo1.ClassName = "D.App ID : ";
            this.ctrlDeivingLicenseApplicationInfo1.DLAppID = "D.App ID : ";
            this.ctrlDeivingLicenseApplicationInfo1.Location = new System.Drawing.Point(12, 188);
            this.ctrlDeivingLicenseApplicationInfo1.Name = "ctrlDeivingLicenseApplicationInfo1";
            this.ctrlDeivingLicenseApplicationInfo1.PassedTest = "0/3";
            this.ctrlDeivingLicenseApplicationInfo1.Size = new System.Drawing.Size(1063, 107);
            this.ctrlDeivingLicenseApplicationInfo1.TabIndex = 2;
            // 
            // Test_Appoinments
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1087, 817);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.lblRecord);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.DGVAppoinments);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnAddNewAppoinment);
            this.Controls.Add(this.ctrlAppBasicInfo1);
            this.Controls.Add(this.ctrlDeivingLicenseApplicationInfo1);
            this.Controls.Add(this.lblMode);
            this.Controls.Add(this.pictureBoxMode);
            this.Name = "Test_Appoinments";
            this.Text = "Test_Appoinments";
            this.Load += new System.EventHandler(this.Vision_Test_Appoinments_Load);
            ((System.ComponentModel.ISupportInitialize)(this.DGVAppoinments)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxMode)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBoxMode;
        private System.Windows.Forms.Label lblMode;
        private ctrlDeivingLicenseApplicationInfo ctrlDeivingLicenseApplicationInfo1;
        private ctrlAppBasicInfo ctrlAppBasicInfo1;
        private System.Windows.Forms.Button btnAddNewAppoinment;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView DGVAppoinments;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblRecord;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem editToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem takeTestToolStripMenuItem;
    }
}