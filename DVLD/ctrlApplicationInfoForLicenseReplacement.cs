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
    public partial class ctrlApplicationInfoForLicenseReplacement : UserControl
    {
        public ctrlApplicationInfoForLicenseReplacement()
        {
            InitializeComponent();
        }

        public string LRApplicationID
        {
            set { lblLRApplicationID.Text = value; }
            get { return lblLRApplicationID.Text; }
        }

        public string ApplicationDate
        {
            set { lblApplicationDate.Text = value; }
            get { return lblApplicationDate.Text; }
        }

        public string ApplicationFees
        {
            set { lblApplicationFees.Text = value; }
            get { return lblApplicationFees.Text; }
        }

        public string ReplacedLicenseID
        {
            set { lblReplacedLicenseID.Text = value; }
            get { return lblReplacedLicenseID.Text; }
        }

        public string OldLicenseID
        {
            set { lblOldLicenseID.Text = value; }
            get { return lblOldLicenseID.Text; }
        }

        public string CreatedBy
        {
            set { lblCreatedBy.Text = value; }
            get { return lblCreatedBy.Text; }
        }
    }
}
