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
    public partial class internationalLicesnes : Form
    {

        public internationalLicesnes()
        {
            InitializeComponent();

            GlobalVariable._ApplicationType = clsManageApplictionTypeBussiness.Find((int)GlobalVariable.EnApplicationsType.NewInternationalLicense);
        }

        private void _LoadDataBeforeSearchOnLicense()
        {
            ctrlApplicationInfo1.ApplicationDate = DateTime.Now.ToShortDateString();
            ctrlApplicationInfo1.IssueDate = DateTime.Now.ToShortDateString();
            ctrlApplicationInfo1.ExpirationDate = DateTime.Now.AddYears(1).ToShortDateString();
            ctrlApplicationInfo1.Fees = GlobalVariable._ApplicationType.Fees.ToString();
            ctrlApplicationInfo1.CreatedBy = GlobalVariable._CurrentUser.Username;
        }

        private void internationalLicesnes_Load(object sender, EventArgs e)
        {
            _LoadDataBeforeSearchOnLicense();
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            // السماح فقط بالأرقام + Backspace
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // يمنع إدخال الحرف
            }
        }

        private void _FillLicenseClassObject(int ClassID)
        {
            GlobalVariable._LicenseClass = clsLicenseClassesBussiness.Find(ClassID);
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
            if (GlobalVariable._Person.Gendor == 0)
            {
                ctrlDriverLicenseInfo1.Gendor = "Male";
            }
            else
            {
                ctrlDriverLicenseInfo1.Gendor = "FeMale";
            }

            ctrlDriverLicenseInfo1.IssueDate = GlobalVariable._License.IssueDate.ToShortDateString();
            ctrlDriverLicenseInfo1.IssueReason = GlobalVariable._License.IssueReason.ToString();
            if(GlobalVariable._License.Notes=="")
            {
                ctrlDriverLicenseInfo1.Notes = "No Notes.";
            }
            else
                ctrlDriverLicenseInfo1.Notes = GlobalVariable._License.Notes;

            if (GlobalVariable._License.IsActive)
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


        private void _FillDriverLicenseInfo()
        {
            _FillLicenseClassObject(GlobalVariable._License.LicenseClass);
            _FillDriverObejct(GlobalVariable._License.DriverID);
            _FillPersonObect(GlobalVariable._Driver.PersonID);
            _FillDataOnTheScreen();
            ctrlApplicationInfo1.LocalLicenseID = GlobalVariable._License.LicenseID.ToString();

            if(GlobalVariable._License.IsActive)
                btnIssue.Enabled = true;
            linkLabelShowLicenseHistory.Enabled = true;
            
        }

        private void btnSearchLLD_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrEmpty(textBox1.Text))
            {
                MessageBox.Show("Please Enter License ID", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else
            {
                
                GlobalVariable._License = clsLicenseBussiness.Find(int.Parse(textBox1.Text));

                if(GlobalVariable._License!=null&&GlobalVariable._License.LicenseClass==(int)GlobalVariable.enLicensesClasses.Ordinarydrivinglicense)
                {
                    _FillDriverLicenseInfo();
                }
                else
                {
                    MessageBox.Show("Not Found License With ID = " + textBox1.Text, "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    ctrlDriverLicenseInfo1 = null;
                    return;
                }
               
            }
        }

        private void linkLabelShowLicenseHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            GlobalVariable._LocalDrivingLicense = clsLocalDrivingLicenseAppsBussiness.FindByAppID(GlobalVariable._License.ApplicationID);

            LicenseHistory Lhistory = new LicenseHistory(GlobalVariable._LocalDrivingLicense.LDLAPPID);
            Lhistory.ShowDialog();
        }

        private void _FillApplicationObject()
        {
            GlobalVariable._Application = new clsApplicationsBussiness();

            GlobalVariable._ApplicationType = clsManageApplictionTypeBussiness.Find((int)GlobalVariable.EnApplicationsType.NewInternationalLicense);

            GlobalVariable._Application.ApplicantPersonID = GlobalVariable._Person.PersonID;
            GlobalVariable._Application.ApplicationDate = DateTime.Now;
            GlobalVariable._Application.ApplicationTypeID = GlobalVariable._ApplicationType.ApplicationTypeID;
            GlobalVariable._Application.ApplicationStatus = (int)GlobalVariable.EnStatus.Completed;
            GlobalVariable._Application.LastStatusDate = DateTime.Now;
            GlobalVariable._Application.PaidFees = GlobalVariable._ApplicationType.Fees;
            GlobalVariable._Application.CreatedUserID = GlobalVariable._CurrentUser.UserID;
        }

        private void _FillInternationalLicenseObject()
        {
            GlobalVariable._InternationalLicense = new clsInternatioinalLicenseBussiness();

            GlobalVariable._InternationalLicense.ApplicationID = GlobalVariable._Application.ApplicationID;
            GlobalVariable._InternationalLicense.DriverID = GlobalVariable._Driver.DriverID;
            GlobalVariable._InternationalLicense.IssuedUsingLocalLicenseID = GlobalVariable._License.LicenseID;
            GlobalVariable._InternationalLicense.IssueDate = DateTime.Now;
            GlobalVariable._InternationalLicense.ExpirationDate = GlobalVariable._InternationalLicense.IssueDate.AddYears(1);
            GlobalVariable._InternationalLicense.IsActive = true;
            GlobalVariable._InternationalLicense.CreatedByUserID = GlobalVariable._CurrentUser.UserID;
        }

        private void btnIssue_Click(object sender, EventArgs e)
        {
            GlobalVariable._InternationalLicense = clsInternatioinalLicenseBussiness.FindByLDLID(GlobalVariable._License.LicenseID);
            if(GlobalVariable._InternationalLicense!=null)
            {
                linkLabelShowLicensesInfo.Enabled = true;
                if(GlobalVariable._InternationalLicense.IsActive)
                {
                    MessageBox.Show("You Have Active InternationalLicense With ID = "+GlobalVariable._InternationalLicense.InternationalLicenseID, "warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    MessageBox.Show("You Have UnActive InternationalLicenseWith ID = " + GlobalVariable._InternationalLicense.InternationalLicenseID, "warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                }
            }
            else
            {
                if(MessageBox.Show("Are You Sure You Want To Do This Action ? ","Sure",MessageBoxButtons.YesNo,MessageBoxIcon.Question)==DialogResult.Yes)
                {
                    _FillApplicationObject();

                    if(GlobalVariable._Application.Save())
                    {
                        ctrlApplicationInfo1.ILApplicationID = GlobalVariable._Application.ApplicationID.ToString();
                        _FillInternationalLicenseObject();
                        if(GlobalVariable._InternationalLicense.Save())
                        {
                            MessageBox.Show("New Internaitonal License With ID = " + GlobalVariable._InternationalLicense.InternationalLicenseID, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            btnIssue.Enabled = false;
                            linkLabelShowLicensesInfo.Enabled = true;
                            ctrlApplicationInfo1.ILLicenseID = GlobalVariable._InternationalLicense.InternationalLicenseID.ToString();
                        }
                        else
                        {
                            MessageBox.Show("Error in save International");
                        }
                    }
                    else
                    {
                        MessageBox.Show("Error in save Application");

                    }
                }
            }


        }

        private void linkLabelShowLicensesInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            InternationalDriverInfo InterDriverInfo = new InternationalDriverInfo(GlobalVariable._InternationalLicense.InternationalLicenseID);
            InterDriverInfo.ShowDialog();
        }
    }
}
