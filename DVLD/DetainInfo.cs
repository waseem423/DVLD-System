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
    public partial class DetainInfo : UserControl
    {
        public DetainInfo()
        {
            InitializeComponent();
        }
        public string DetainID
        {
            set { lblDetainID.Text = value; }
            get { return lblDetainID.Text; }
        }

        public string DetainDate
        {
            set { lblDetainDate.Text = value; }
            get { return lblDetainDate.Text; }
        }


        public string LicenseID
        {
            set { lblLicenseID.Text = value; }
            get { return lblLicenseID.Text; }
        }

        public string CreatedBy
        {
            set { lblCreatedBy.Text = value; }
            get { return lblCreatedBy.Text; }
        }

        private void lblRenewLLicenseID_Click(object sender, EventArgs e)
        {

        }

        public decimal FineFees
        {
            set { numericUpDown1.Value = value; }
            get { return numericUpDown1.Value; }
        }
    }
}
