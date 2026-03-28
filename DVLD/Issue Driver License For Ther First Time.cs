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
    public partial class Issue_Driver_License_For_Ther_First_Time : Form
    {
        int _LDLAPPID;
        public Issue_Driver_License_For_Ther_First_Time(int LDLAPPID)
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
        private void _FillApplicationTypeObject(int ApplicationTypeID)
        {
            GlobalVariable._ApplicationType = clsManageApplictionTypeBussiness.Find(ApplicationTypeID);
        }
        private void _FillPersonObject(int PersonID)
        {
            GlobalVariable._Person = clsPeopleBussiness.Find(PersonID);
        }

        private void _FillUserObject(int UserID)
        {
            GlobalVariable._User = clsUsersBussiness.FindUsersByUserID(UserID);
        }

        private void _FillDrivingLicenseApplicationInfo()
        {
            ctrlDeivingLicenseApplicationInfo1.DLAppID = GlobalVariable._LocalDrivingLicense.LDLAPPID.ToString();
            ctrlDeivingLicenseApplicationInfo1.ClassName = GlobalVariable._LicenseClass.ClassName.ToString();

            //Here I Will Write Code Of Number Of Passed Test;

            ctrlDeivingLicenseApplicationInfo1.PassedTest = clsTestBussiness.GetNumberOfPassedTest(_LDLAPPID, (int)GlobalVariable.enTestResult.Success).ToString() +
            "/" + clsManageTestTypeBussiness.GetNumberOfTestTypes().ToString();
        }

        private void _FillApplicationBasicInfo()
        {
            ctrlAppBasicInfo1.ID = GlobalVariable._Application.ApplicationID.ToString();
            switch (GlobalVariable._Application.ApplicationStatus)
            {
                case (int)GlobalVariable.EnStatus.New:
                    {
                        ctrlAppBasicInfo1.Status = GlobalVariable.EnStatus.New.ToString();
                        break;
                    }

                case (int)GlobalVariable.EnStatus.Cancelled:
                    {
                        ctrlAppBasicInfo1.Status = GlobalVariable.EnStatus.Cancelled.ToString();
                        break;
                    }

                case (int)GlobalVariable.EnStatus.Completed:
                    {
                        ctrlAppBasicInfo1.Status = GlobalVariable.EnStatus.Completed.ToString();
                        break;
                    }
            }

            ctrlAppBasicInfo1.Fees = GlobalVariable._ApplicationType.Fees.ToString();
            ctrlAppBasicInfo1.Type = GlobalVariable._ApplicationType.Title.ToString();
            ctrlAppBasicInfo1.Applicant = GlobalVariable._Person.FirstName + " " +
                GlobalVariable._Person.SecondName + " " +
                GlobalVariable._Person.ThirdName + " " +
                GlobalVariable._Person.LastName;

            ctrlAppBasicInfo1.Date = GlobalVariable._Application.ApplicationDate.ToShortDateString();
            ctrlAppBasicInfo1.StatusDate = GlobalVariable._Application.LastStatusDate.ToShortDateString();

            ctrlAppBasicInfo1.CreatedByUser = GlobalVariable._User.Username;


        }

        private void _Load()
        {
            _FillLocalDrivingLicenseObject(_LDLAPPID);
            _FillLicenseClassObject(GlobalVariable._LocalDrivingLicense.LicenseClassID);
            _FillApplicationObject(GlobalVariable._LocalDrivingLicense.ApplicationID);
            _FillApplicationTypeObject(GlobalVariable._Application.ApplicationTypeID);
            _FillPersonObject(GlobalVariable._Application.ApplicantPersonID);
            _FillUserObject(GlobalVariable._Application.CreatedUserID);

            _FillDrivingLicenseApplicationInfo();
            _FillApplicationBasicInfo();
        }

        private void Issue_Driver_License_For_Ther_First_Time_Load(object sender, EventArgs e)
        {
            _Load();
        }

        private void _FillDriverObject()
        {
            GlobalVariable._Driver = clsDriverBussiness.FindByPersonID(GlobalVariable._Person.PersonID);
            if(GlobalVariable._Driver==null)
            {
                GlobalVariable._Driver = new clsDriverBussiness();

                GlobalVariable._Driver.PersonID = GlobalVariable._Person.PersonID;
                GlobalVariable._Driver.CreatedByUserID = GlobalVariable._CurrentUser.UserID;
                GlobalVariable._Driver.CreatedDate = DateTime.Now;

                GlobalVariable._Driver.Save();
            }
            else
            {
                return;
            }
        }

        private void _FillLicenseObject()
        {
            GlobalVariable._License = new clsLicenseBussiness();

            GlobalVariable._License.ApplicationID = GlobalVariable._Application.ApplicationID;
            GlobalVariable._License.DriverID = GlobalVariable._Driver.DriverID;
            GlobalVariable._License.LicenseClass = GlobalVariable._LicenseClass.ClassID;
            GlobalVariable._License.IssueDate = DateTime.Now;
            
            GlobalVariable._License.ExpirationDate=GlobalVariable._License.IssueDate.AddYears(GlobalVariable._LicenseClass.DefaultValidityLength);
            GlobalVariable._License.Notes = textBox1.Text;
            GlobalVariable._License.PaidFees = GlobalVariable._LicenseClass.ClassFees;
            GlobalVariable._License.IsActive = true;
            GlobalVariable._License.IssueReason = 1;
            GlobalVariable._License.CreatedByUserID = GlobalVariable._CurrentUser.UserID;
        }

        private void btnIssue_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Are you sure you want to issue this driving license?","Sure",MessageBoxButtons.YesNo,MessageBoxIcon.Question)==DialogResult.Yes)
            {
                _FillDriverObject();
                _FillLicenseObject();
                if(GlobalVariable._License.Save())
                {
                    GlobalVariable._Application.ApplicationStatus = (int)GlobalVariable.EnStatus.Completed;
                    GlobalVariable._Application.Save();
                    MessageBox.Show("License Issued Successfully With LicenseID = " + GlobalVariable._License.LicenseID, "Succeded", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    btnIssue.Enabled = false;
                }
                else
                {
                    MessageBox.Show("License Issued Successfully With LicenseID = " + GlobalVariable._License.LicenseID, "Succeded", MessageBoxButtons.OK, MessageBoxIcon.Information);

                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            GlobalVariable._LocalDrivingLicense = null;
            GlobalVariable._LicenseClass = null;
            GlobalVariable._Application = null;
            GlobalVariable._ApplicationType = null;
            GlobalVariable._Person = null;
            GlobalVariable._User = null;
            GlobalVariable._License = null;
            this.Close();
        }
    }
}
