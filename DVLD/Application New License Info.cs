using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD
{
    public partial class Application_New_License_Info : UserControl
    {
        public Application_New_License_Info()
        {
            InitializeComponent();
        }

        public string RLApplicationID
        {
            set { lblRLApplicationID.Text = value; }
            get { return lblRLApplicationID.Text; }
        }

        public string ApplicationDate
        {
            set { lblApplicationDate.Text = value; }
            get { return lblApplicationDate.Text; }
        }

        public string IssueDate
        {
            set { lblIssueDate.Text = value; }
            get { return lblIssueDate.Text; }
        }

        public string ApplicationFees
        {
            set { lblApplicationFees.Text = value; }
            get { return lblApplicationFees.Text; }
        }

        public string LicenseFees
        {
            set { lblLicenseFees.Text = value; }
            get { return lblLicenseFees.Text; }
        }

        public string RenewedLicenseID
        {
            set { lblRenewLLicenseID.Text = value; }
            get { return lblRenewLLicenseID.Text; }
        }

        public string OldLicenseID
        {
            set { lblOldLicenseID.Text = value; }
            get { return lblOldLicenseID.Text; }
        }

        public string ExpirationDate
        {
            set { lblExpirationDate.Text = value; }
            get { return lblExpirationDate.Text; }
        }

        public string CreatedBy
        {
            set { lblCreatedBy.Text = value; }
            get { return lblCreatedBy.Text; }
        }

        public string TotalFees
        {
            set { lblTotalFees.Text = value; }
            get { return lblTotalFees.Text; }
        }

        public string Notes
        {
            set { textBoxNotes.Text = value; }
            get { return textBoxNotes.Text; }
        }
    }
}
