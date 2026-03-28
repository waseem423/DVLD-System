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
    public partial class ctrlApplicationInfo : UserControl
    {
        public ctrlApplicationInfo()
        {
            InitializeComponent();
        }

        public string ILApplicationID
        {
            set { lblILApplicationID.Text = value; }
            get { return lblILApplicationID.Text; }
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

        public string Fees
        {
            set { lblFees.Text = value; }
            get { return lblFees.Text; }
        }

        public string ILLicenseID
        {
            set { lblILLicenseID.Text = value; }
            get { return lblILLicenseID.Text; }
        }

        public string LocalLicenseID
        {
            set { lblLocalLicenseID.Text = value; }
            get { return lblLocalLicenseID.Text; }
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
    }
}
