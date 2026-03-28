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
    public partial class LicenseHistory : Form
    {
        int _LDLAPPID;
        public LicenseHistory(int LDLAPPID)
        {
           

            InitializeComponent();
            _LDLAPPID = LDLAPPID;
        }


        private void _FillLocalDrivingLicenseObject(int LDLAppID)
        {
            GlobalVariable._LocalDrivingLicense = clsLocalDrivingLicenseAppsBussiness.Find(_LDLAPPID);
        }

        private void _FillApplicationObject(int ApplicationID)
        {
            GlobalVariable._Application = clsApplicationsBussiness.Find(ApplicationID);

        }

        private void _FillLicenseObjectByApplicationID(int ApplicationID)
        {
            GlobalVariable._License = clsLicenseBussiness.FindByApplicationID(ApplicationID);
        }

        private void _FillDriverObejctByPersonID(int PersonID)
        {
            GlobalVariable._Driver = clsDriverBussiness.FindByPersonID(PersonID);
        }

        private void _FillPersonObect(int PersonID)
        {
            GlobalVariable._Person = clsPeopleBussiness.Find(PersonID);
        }

        private void _FillLocalLicensesHistory(int DriverID)
        {
            DGVLocalLicenseHistory.DataSource = clsLicenseBussiness.GetAllLocalDrivingLicenseByDriverID(DriverID);
            lblRecordLocal.Text = DGVLocalLicenseHistory.Rows.Count.ToString();
        }

        private void _FillInternayionLicenses(int DriverID)
        {
            DGVInternationalHistory.DataSource = clsInternatioinalLicenseBussiness.GetAllInternationalLicensesByDriverID(DriverID);
            lblRecordIntenational.Text = DGVInternationalHistory.Rows.Count.ToString();
        }

        private void _FillPersonInformation()
        {
            ctrlPersonInformation1.PersonID = GlobalVariable._Person.PersonID.ToString();
            ctrlPersonInformation1.Name = GlobalVariable._Person.FirstName +
                " " + GlobalVariable._Person.SecondName + " " +
                GlobalVariable._Person.ThirdName + " " +
                GlobalVariable._Person.LastName;

            ctrlPersonInformation1.NationalNo = GlobalVariable._Person.NationlaNo;
            if (GlobalVariable._Person.Gendor == 0)
            {
                ctrlPersonInformation1.Gendor = "Male";
            }
            else
            {
                ctrlPersonInformation1.Gendor = "Female";

            }

            ctrlPersonInformation1.Email = GlobalVariable._Person.Email;
            ctrlPersonInformation1.Address = GlobalVariable._Person.Address;
            ctrlPersonInformation1.DateOfBirth = GlobalVariable._Person.DateOfBirth.ToShortDateString();
            ctrlPersonInformation1.Phone = GlobalVariable._Person.Phone;
            //ctrlPersonInformation1.Country=GlobalVariable._Person.

            if (GlobalVariable._Person.ImagePath != "")
            {
                ctrlPersonInformation1.ImagePath = GlobalVariable._Person.ImagePath;
            }
            else
            {
                if (GlobalVariable._Person.Gendor == 0)
                {
                    ctrlPersonInformation1.ImagePath = GlobalVariable._MalePath;
                }
                else
                {
                    ctrlPersonInformation1.ImagePath = GlobalVariable._FemalePath;
                }
            }



            ctrlPersonInformation1.Country = GlobalVariable.Countries[GlobalVariable._Person.NationalityCountryID - 1];
            
        }

        private void _FillDataOnTheScreen(int DriverID)
        {
            
            _FillLocalLicensesHistory(DriverID) ;
        }

        

        private void _load()
        {

            lblRecordIntenational.Text = "0";
            lblRecordLocal.Text = "0";

            _FillLocalDrivingLicenseObject(_LDLAPPID);
            _FillApplicationObject(GlobalVariable._LocalDrivingLicense.ApplicationID);
            _FillPersonObect(GlobalVariable._Application.ApplicantPersonID);
            _FillDriverObejctByPersonID(GlobalVariable._Person.PersonID);


            _FillPersonInformation();
            if(GlobalVariable._Driver!=null)
            {
                _FillDataOnTheScreen(GlobalVariable._Driver.DriverID); ;
                _FillInternayionLicenses(GlobalVariable._Driver.DriverID);
            }



        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void LicenseHistory_Load(object sender, EventArgs e)
        {
            _load();
        }
    }
}
