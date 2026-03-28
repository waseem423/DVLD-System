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
    public partial class LicenseInfo : Form
    {
        int _LDLAPPID;
        public LicenseInfo(int LDLAPPID)
        {
            InitializeComponent();

            _LDLAPPID = LDLAPPID;
        }

        private void _FillLocalDrivingLicenseObject(int LDLAppID)
        {
            GlobalVariable._LocalDrivingLicense = clsLocalDrivingLicenseAppsBussiness.Find(_LDLAPPID);
        }

        private void _FillLicenseClassObject(int ClassID)
        {
            GlobalVariable._LicenseClass = clsLicenseClassesBussiness.Find(ClassID);
        }

        private void _FillApplicationObject(int ApplicationID)
        {
            GlobalVariable._Application = clsApplicationsBussiness.Find(ApplicationID);

        }

        private void _FillLicenseObjectByApplicationID(int ApplicationID)
        {
            GlobalVariable._License = clsLicenseBussiness.FindByApplicationID(ApplicationID);
        }

        private void _FillDriverObejct(int DriverID)
        {
            GlobalVariable._Driver = clsDriverBussiness.Find(DriverID);
        }

        private void _FillPersonObect(int PersonID)
        {
            GlobalVariable._Person = clsPeopleBussiness.Find(PersonID);
        }

        private void _FillDataOnTheScreen()
        {
            ctrlDriverLicenseInfo1.Class = GlobalVariable._LicenseClass.ClassName;
            ctrlDriverLicenseInfo1.DriverName = GlobalVariable._Person.FirstName + " " + GlobalVariable._Person.SecondName + " " +
                GlobalVariable._Person.ThirdName + " " + GlobalVariable._Person.LastName;
            ctrlDriverLicenseInfo1.LicenseID = GlobalVariable._License.LicenseID.ToString();
            ctrlDriverLicenseInfo1.NationalNo = GlobalVariable._Person.NationlaNo;
            if(GlobalVariable._Person.Gendor==0)
            {
                ctrlDriverLicenseInfo1.Gendor = "Male";
            }
            else
            {
                ctrlDriverLicenseInfo1.Gendor = "FeMale";
            }

            ctrlDriverLicenseInfo1.IssueDate = GlobalVariable._License.IssueDate.ToShortDateString();
            ctrlDriverLicenseInfo1.IssueReason = GlobalVariable._License.IssueReason.ToString();
            
            ctrlDriverLicenseInfo1.Notes = GlobalVariable._License.Notes;

            if(GlobalVariable._License.IsActive)
            {
                ctrlDriverLicenseInfo1.IsActive = "Yes";
            }
            else
            {
                ctrlDriverLicenseInfo1.IsActive = "No";
            }

            ctrlDriverLicenseInfo1.DateOfBirth = GlobalVariable._Person.DateOfBirth.ToShortDateString();
            ctrlDriverLicenseInfo1.DriverID = GlobalVariable._Driver.DriverID.ToString();
            ctrlDriverLicenseInfo1.ExpirationDate = GlobalVariable._License.ExpirationDate.ToShortDateString();

            ctrlDriverLicenseInfo1.IsDetained = "No";

            if (GlobalVariable._Person.ImagePath != "")
            {
                ctrlDriverLicenseInfo1.ImagePath = GlobalVariable._Person.ImagePath;
            }
            else
            {
                if (GlobalVariable._Person.Gendor == 0)
                {
                    ctrlDriverLicenseInfo1.ImagePath = GlobalVariable._MalePath;
                }
                else
                {
                    ctrlDriverLicenseInfo1.ImagePath = GlobalVariable._FemalePath;
                }
            }
        }

        private void _Load()
        {
            _FillLocalDrivingLicenseObject(_LDLAPPID);
            //            _FillApplicationObject(GlobalVariable._LocalDrivingLicense.ApplicationID);
            _FillLicenseClassObject(GlobalVariable._LocalDrivingLicense.LicenseClassID);
            _FillLicenseObjectByApplicationID(GlobalVariable._LocalDrivingLicense.ApplicationID);
            _FillDriverObejct(GlobalVariable._License.DriverID);
            _FillPersonObect(GlobalVariable._Driver.PersonID);

            _FillDataOnTheScreen();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            GlobalVariable._LocalDrivingLicense = null;
            GlobalVariable._LicenseClass = null;
            GlobalVariable._License = null;
            GlobalVariable._Driver = null;
            GlobalVariable._Person = null;
            this.Close();
        }

        private void LicenseInfo_Load(object sender, EventArgs e)
        {
            _Load();
        }
    }
}
