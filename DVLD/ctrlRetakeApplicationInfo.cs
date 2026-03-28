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
    public partial class ctrlRetakeApplicationInfo : UserControl
    {
        public ctrlRetakeApplicationInfo()
        {
            InitializeComponent();
        }

        public string RAppFees
        {
            set { lblRAppFess.Text = value; }
            get { return lblRAppFess.Text; }
        }

        public string TotalFees
        {
            set { lblTotalFess.Text = value; }
            get { return lblTotalFess.Text; }
        }

        public string RTestAppID
        {
            set { lblRTestAppID.Text = value; }
            get { return lblRTestAppID.Text; }
        }
    }
}
