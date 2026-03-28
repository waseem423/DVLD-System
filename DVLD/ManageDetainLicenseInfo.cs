using DVLD_BussinessLayer;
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
    public partial class ManageDetainLicenseInfo : Form
    {
        public ManageDetainLicenseInfo()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void _Load()
        {
            DGVdetainLicense.DataSource = clsDetainedLicensesBussiness.GetAllDetainLicenses();
            lblRecord.Text = DGVdetainLicense.Rows.Count.ToString();
        }

        private void ManageDetainLicenseInfo_Load(object sender, EventArgs e)
        {
            _Load();
        }

        private void btnDetain_Click(object sender, EventArgs e)
        {
            Detain_License DL = new Detain_License();
            DL.ShowDialog();
            _Load();
        }

        private void btnLicense_Click(object sender, EventArgs e)
        {
            Release_Detained_License RDL = new Release_Detained_License();
            RDL.ShowDialog();
            _Load();
        }
    }
}
