using DVLD_BussinessLayer;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD
{
    public partial class frmNewLocalDrivingLicenseApplications : Form
    {
        public frmNewLocalDrivingLicenseApplications()
        {
            InitializeComponent();
        }

        enum enFind { NationalNo=0,PersonID=1};

        bool IsNumberOnly = false;

        enFind Find;

        private void comboBoxToFindPerson_TextChanged(object sender, EventArgs e)
        {
            switch (comboBoxToFindPerson.SelectedIndex)
            {
                case 0:
                    Find = enFind.NationalNo;
                    IsNumberOnly = false;
                    textBoxToNationalNoOrPersonID.Clear();
                    break;

                case 1:

                    Find = enFind.PersonID;
                    IsNumberOnly = true;
                    textBoxToNationalNoOrPersonID.Clear();
                    break;
            }
        }

        private void textBoxToNationalNoOrPersonID_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (IsNumberOnly)
            {
                // إذا لازم يكون أرقام فقط
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                {
                    e.Handled = true;
                }
            }
            else
            {
                // إذا نص، ما تمنع شي
                e.Handled = false;
            }
        }


        private void _MakePersonInfoEmpty()
        {
            ctrlPersonInformation1.PersonID = "[????]";
            ctrlPersonInformation1.Name = "[????]";
            ctrlPersonInformation1.NationalNo = "[????]";
            ctrlPersonInformation1.Gendor = "[????]";
            ctrlPersonInformation1.Email = "[????]";
            ctrlPersonInformation1.Address = "[????]";
            ctrlPersonInformation1.DateOfBirth = "[????]";
            ctrlPersonInformation1.Phone = "[????]";
            ctrlPersonInformation1.ImagePath = "";
            ctrlPersonInformation1.Country = "[????]";

        }

        private void _LoadDataToForm()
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

        private void FindPersonByNationalNo()
        {
            if (!string.IsNullOrEmpty(textBoxToNationalNoOrPersonID.Text))
            {
                GlobalVariable._Person = clsPeopleBussiness.Find(textBoxToNationalNoOrPersonID.Text);

                if (GlobalVariable._Person != null)
                {

                    _LoadDataToForm();
                    // btnNext.Enabled  = true;
                }
                else
                {
                    MessageBox.Show("No Person With National No. = " + textBoxToNationalNoOrPersonID.Text
                        , "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    _MakePersonInfoEmpty();
                    //  btnNext.Enabled  = false ;

                }
            }
        }

        private void FindPersonByPersonID()
        {
            if (!string.IsNullOrEmpty(textBoxToNationalNoOrPersonID.Text))
            {
                GlobalVariable._Person = clsPeopleBussiness.Find(int.Parse(textBoxToNationalNoOrPersonID.Text));
                if (GlobalVariable._Person != null)
                {

                    _LoadDataToForm();
                    //  btnNext.Enabled  = true;
                }
                else
                {
                    MessageBox.Show("No Person With PersonID = " + int.Parse(textBoxToNationalNoOrPersonID.Text),
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    _MakePersonInfoEmpty();
                    //btnNext.Enabled  = false ;

                }
            }
        }

        private void FillLicenseClassesInComboBox()
        {
            DataTable dt = new DataTable();

            dt = clsLicenseClassesBussiness.GetAllLicenseClasses();

            foreach (DataRow row in dt.Rows)
            {
                comboBoxLicenseClasses.Items.Add(row["ClassName"]);
            }
        }

        private void  _FillInfoLocalDrivingLicense()
        {
            GlobalVariable._LocalDrivingLicense.ApplicationID = GlobalVariable._Application.ApplicationID;
            GlobalVariable._LocalDrivingLicense.LicenseClassID = comboBoxLicenseClasses.SelectedIndex + 1;
        }

        private void _Load()
        {
            FillLicenseClassesInComboBox();
            lblAppDate.Text = DateTime.Now.ToShortDateString();
            comboBoxLicenseClasses.SelectedIndex = 2;
            lblAppFees.Text = clsManageApplictionTypeBussiness.GetFeesByAppID((int)GlobalVariable.EnApplicationsType.NewLocalDrivingLicenseService).ToString();
            lblCurrentUser.Text = GlobalVariable._CurrentUser.Username.ToString();
        }

        private void frmNewLocalDrivingLicenseApplications_Load(object sender, EventArgs e)
        {
            _Load();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            switch (Find)
            {
                case enFind.NationalNo:
                    FindPersonByNationalNo();
                    break;

                case enFind.PersonID:
                    FindPersonByPersonID();
                    break;
            }
        }

        private void btnAddPerson_Click(object sender, EventArgs e)
        {
            AddEditPerson NewPerson = new AddEditPerson(-1);
            NewPerson.ShowDialog();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            GlobalVariable._Person = null;
            this.Close();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if(GlobalVariable._Person!=null)
            {
                tabControl1.SelectedTab = tabPage2;
            }
            else
            {
                MessageBox.Show("Select Person Or Add New Person And Go To Next.", "Empty",
                                           MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void _FillObjectApplicationData()
        {
            GlobalVariable._Application.ApplicantPersonID = GlobalVariable._Person.PersonID;
            GlobalVariable._Application.ApplicationDate = DateTime.Now;
            GlobalVariable._Application.ApplicationTypeID = (int)GlobalVariable.EnApplicationsType.NewLocalDrivingLicenseService;
            GlobalVariable._Application.ApplicationStatus = 1;
            GlobalVariable._Application.LastStatusDate = DateTime.Now;
            GlobalVariable._Application.PaidFees = clsManageApplictionTypeBussiness.GetFeesByAppID((int)GlobalVariable.EnApplicationsType.NewLocalDrivingLicenseService);
            GlobalVariable._Application.CreatedUserID = GlobalVariable._CurrentUser.UserID;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            int LDLAPPID = 0;
            int ApplicationID = 0;
            int ApplicationStatus = 0;

            GlobalVariable._LocalDrivingLicense = clsLocalDrivingLicenseAppsBussiness.Find(ref LDLAPPID, ref ApplicationID, GlobalVariable._Person.PersonID, comboBoxLicenseClasses.SelectedIndex + 1, ref ApplicationStatus);

            if (GlobalVariable._LocalDrivingLicense!=null)
            {
                if(ApplicationStatus==1)
                {
                    MessageBox.Show("Choose Another License Class, the selected person already" +
                        "have an active application for the selected class with id = " + ApplicationID,
                        "Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
                }
                else
                {
                    MessageBox.Show("Person already have a License with the same applied driving class,Choose diffrent driving class", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
            }
            else
            {
                if (MessageBox.Show("Are Sure You Want Save This Application?", "Sure", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    GlobalVariable._LocalDrivingLicense = new clsLocalDrivingLicenseAppsBussiness();
                    GlobalVariable._Application = new clsApplicationsBussiness();
                    _FillObjectApplicationData();
                    if (GlobalVariable._Application.Save())
                    {
                        _FillInfoLocalDrivingLicense();

                        if (GlobalVariable._LocalDrivingLicense.Save())
                        {

                            MessageBox.Show("Data Saved Successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            lblDLAPPID.Text = GlobalVariable._Application.ApplicationID.ToString();
                        }
                        else 
                        {
                        MessageBox.Show("Data Saved UnSuccessfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                        }
                    }
                    else
                    {
                        MessageBox.Show("Data Saved UnSuccessfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }

        }
        private void _LOAd()
        {
            CollectionsUtil into = new CollectionsUtil();

            into.GetHashCode();
        }
        
    }
}
