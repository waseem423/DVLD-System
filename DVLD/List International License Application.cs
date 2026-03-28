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
    public partial class List_International_License_Application : Form
    {
        public List_International_License_Application()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void _FillDataOnDGV()
        {
            DGVInternationalLicenses.DataSource = clsInternatioinalLicenseBussiness.GetAllInternationalLicense();
            lblRecord.Text = DGVInternationalLicenses.Rows.Count.ToString();
        }

        private void List_International_License_Application_Load(object sender, EventArgs e)
        {
            _FillDataOnDGV();
        }

        private void showPersonDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GlobalVariable._Driver = clsDriverBussiness.Find((int)DGVInternationalLicenses.CurrentRow.Cells[2].Value);
            Person_Details Persondetails = new Person_Details(GlobalVariable._Driver.PersonID);
            Persondetails.ShowDialog();
        }

        private void showLicenseDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            InternationalDriverInfo intDriverInfo = new InternationalDriverInfo((int)DGVInternationalLicenses.CurrentRow.Cells[0].Value);
            intDriverInfo.ShowDialog();
        }

        private void showPersonLicensesHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GlobalVariable._License = clsLicenseBussiness.Find((int)DGVInternationalLicenses.CurrentRow.Cells[3].Value);

            GlobalVariable._LocalDrivingLicense = clsLocalDrivingLicenseAppsBussiness.FindByAppID(GlobalVariable._License.ApplicationID);

            LicenseHistory Lhistory = new LicenseHistory(GlobalVariable._LocalDrivingLicense.LDLAPPID);
            Lhistory.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            internationalLicesnes interlicense = new internationalLicesnes();
            interlicense.ShowDialog();
        }
    }
}
