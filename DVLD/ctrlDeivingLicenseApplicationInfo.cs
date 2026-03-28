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
    public partial class ctrlDeivingLicenseApplicationInfo : UserControl
    {
        public ctrlDeivingLicenseApplicationInfo()
        {
            InitializeComponent();
        }


        //public string Country
        //{
        //    set { lblCountry.Text = value; }
        //    get { return lblCountry.Text; }
        //}

        public string DLAppID
        {
            set { lblDLAppID.Text = value; }
            get { return lblDLAppID.Text; }
        }

        public string ClassName
        {
            set { lblClassName.Text = value; }
            get { return lblClassName.Text; }
        }

        public string PassedTest
        {
            set { lblPassedTest.Text = value; }
            get { return lblPassedTest.Text; }
        }
      
    }
}
