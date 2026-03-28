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
    public partial class InternationalDriverInfo : Form
    {
        int _InternationaLicenseID;

        public InternationalDriverInfo(int InternationaLicenseID)
        {
            InitializeComponent();
            _InternationaLicenseID = InternationaLicenseID;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void _FillDataOnTheScreen()
        {
            
            ctrlInternationalDriverInfo1.DriverName = GlobalVariable._Person.FirstName + " " + GlobalVariable._Person.SecondName + " " +
                GlobalVariable._Person.ThirdName + " " + GlobalVariable._Person.LastName;
            ctrlInternationalDriverInfo1.intLicseneID = GlobalVariable._InternationalLicense.InternationalLicenseID.ToString();
            ctrlInternationalDriverInfo1.LicenseID = GlobalVariable._License.LicenseID.ToString();
            ctrlInternationalDriverInfo1.NationalNo = GlobalVariable._Person.NationlaNo;
            if (GlobalVariable._Person.Gendor == 0)
            {
                ctrlInternationalDriverInfo1.Gendor = "Male";
            }
            else
            {
                ctrlInternationalDriverInfo1.Gendor = "FeMale";
            }

            ctrlInternationalDriverInfo1.IssueDate = GlobalVariable._InternationalLicense.IssueDate.ToShortDateString();
            // ctrlInternationalDriverInfo1.IssueReason = GlobalVariable._License.IssueReason.ToString();

            //   ctrlDriverLicenseInfo1.Notes = GlobalVariable._License.Notes;
            ctrlInternationalDriverInfo1.ApplicationID = GlobalVariable._Application.ApplicationID.ToString();
            if (GlobalVariable._License.IsActive)
            {
                ctrlInternationalDriverInfo1.IsActive = "Yes";
            }
            else
            {
                ctrlInternationalDriverInfo1.IsActive = "No";
            }

            ctrlInternationalDriverInfo1.DateOfBirth = GlobalVariable._Person.DateOfBirth.ToShortDateString();
            ctrlInternationalDriverInfo1.DriverID = GlobalVariable._Driver.DriverID.ToString();
            ctrlInternationalDriverInfo1.ExpirationDate = GlobalVariable._InternationalLicense.ExpirationDate.ToShortDateString();

          //  ctrlInternationalDriverInfo1.IsDetained = "No";

            if (GlobalVariable._Person.ImagePath != "")
            {
                ctrlInternationalDriverInfo1.ImagePath = GlobalVariable._Person.ImagePath;
            }
            else
            {
                if (GlobalVariable._Person.Gendor == 0)
                {
                    ctrlInternationalDriverInfo1.ImagePath = GlobalVariable._MalePath;
                }
                else
                {
                    ctrlInternationalDriverInfo1.ImagePath = GlobalVariable._FemalePath;
                }
            }
        }

        private void _Load()
        {
            GlobalVariable._InternationalLicense = clsInternatioinalLicenseBussiness.Find(_InternationaLicenseID);
            GlobalVariable._Application = clsApplicationsBussiness.Find(GlobalVariable._InternationalLicense.ApplicationID);
            GlobalVariable._Driver = clsDriverBussiness.Find(GlobalVariable._InternationalLicense.DriverID);
            GlobalVariable._License = clsLicenseBussiness.Find(GlobalVariable._InternationalLicense.IssuedUsingLocalLicenseID);
            _FillDataOnTheScreen();
        }

        private void InternationalDriverInfo_Load(object sender, EventArgs e)
        {
            _Load();
        }
    }
}
