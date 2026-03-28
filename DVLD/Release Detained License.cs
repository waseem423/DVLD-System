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
    public partial class Release_Detained_License : Form
    {
        public Release_Detained_License()
        {
            InitializeComponent();
            GlobalVariable._ApplicationType = clsManageApplictionTypeBussiness.Find((int)GlobalVariable.EnApplicationsType.ReleaseDetainedDrivingLicsense);
        }


        private void _FillDataDriverLicenseInfo()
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

            switch (GlobalVariable._License.IssueReason)
            {
                case (int)GlobalVariable.enIssueReason.FirstTime:
                    {
                        ctrlDriverLicenseInfo1.IssueReason = "First Time";
                        break;
                    }
                case (int)GlobalVariable.enIssueReason.Renew:
                    {
                        ctrlDriverLicenseInfo1.IssueReason = "Renew";
                        break;
                    }
                case (int)GlobalVariable.enIssueReason.ReplaceForDamaged:
                    {
                        ctrlDriverLicenseInfo1.IssueReason = "Replace For Damaged";
                        break;
                    }
                case (int)GlobalVariable.enIssueReason.ReplaceForLost:
                    {
                        ctrlDriverLicenseInfo1.IssueReason = "Replace For Lost";
                        break;
                    }
            }

            if (GlobalVariable._License.Notes == "")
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

            if (GlobalVariable._DetainedLicnese != null)
            {
                ctrlDriverLicenseInfo1.IsDetained = "Yes";
            }
            else
            {
                ctrlDriverLicenseInfo1.IsDetained = "No";

            }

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

        private void _FillDetainInfo()
        {
            ctrlDetainInfo1.DetainID = GlobalVariable._DetainedLicnese.DetainID.ToString();
            ctrlDetainInfo1.DetainDate = GlobalVariable._DetainedLicnese.DetainDate.ToShortDateString();
            ctrlDetainInfo1.ApplicationFees = GlobalVariable._ApplicationType.Fees.ToString();
            ctrlDetainInfo1.TotalFees = (GlobalVariable._ApplicationType.Fees + GlobalVariable._DetainedLicnese.FineFees).ToString();
            ctrlDetainInfo1.LicenseID = GlobalVariable._License.LicenseID.ToString();
            ctrlDetainInfo1.CreatedBy = GlobalVariable._CurrentUser.Username;
            ctrlDetainInfo1.FineFees = GlobalVariable._DetainedLicnese.FineFees.ToString();
            

        }

        private void _FillDataOnTheScreen()
        {
            GlobalVariable._LicenseClass = clsLicenseClassesBussiness.Find(GlobalVariable._License.LicenseClass);

            GlobalVariable._Driver = clsDriverBussiness.Find(GlobalVariable._License.DriverID);

            GlobalVariable._Person = clsPeopleBussiness.Find(GlobalVariable._Driver.PersonID);

            _FillDataDriverLicenseInfo();
            _FillDetainInfo();
        }

        private void _FillDataWhenLicenseIsnotDetained()
        {
            GlobalVariable._LicenseClass = clsLicenseClassesBussiness.Find(GlobalVariable._License.LicenseClass);

            GlobalVariable._Driver = clsDriverBussiness.Find(GlobalVariable._License.DriverID);

            GlobalVariable._Person = clsPeopleBussiness.Find(GlobalVariable._Driver.PersonID);

            _FillDataDriverLicenseInfo();
        }

        private void btnSearchLLD_Click(object sender, EventArgs e)
        {

            GlobalVariable._License = clsLicenseBussiness.Find(int.Parse(textBox1.Text));

            if(GlobalVariable._License!=null)
            {
                GlobalVariable._DetainedLicnese = clsDetainedLicensesBussiness.FindByLicneseID(int.Parse(textBox1.Text), false);

                if (GlobalVariable._DetainedLicnese != null)
                {
                    _FillDataOnTheScreen();
                    btnRelease.Enabled = true;
                }
                else
                {
                    MessageBox.Show("Selected License Is Not Detained,choose another one.", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    btnRelease.Enabled = false;
                    _FillDataWhenLicenseIsnotDetained();
                    return;
                }
            }
            else
            {
                MessageBox.Show("License With ID = " + textBox1.Text + " Is Not Found.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                btnRelease.Enabled = false;
                return;
            }


        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void _FillApplicationObject()
        {
            GlobalVariable._Application = new clsApplicationsBussiness();

            //GlobalVariable._ApplicationType = clsManageApplictionTypeBussiness.Find((int)GlobalVariable.EnApplicationsType.NewInternationalLicense);

            GlobalVariable._Application.ApplicantPersonID = GlobalVariable._Person.PersonID;
            GlobalVariable._Application.ApplicationDate = DateTime.Now;
            GlobalVariable._Application.ApplicationTypeID = GlobalVariable._ApplicationType.ApplicationTypeID;
            GlobalVariable._Application.ApplicationStatus = (int)GlobalVariable.EnStatus.Completed;
            GlobalVariable._Application.LastStatusDate = DateTime.Now;
            GlobalVariable._Application.PaidFees = GlobalVariable._ApplicationType.Fees;
            GlobalVariable._Application.CreatedUserID = GlobalVariable._CurrentUser.UserID;
        }

        private void _FillDetainLicenseUpdatedObject()
        {
            GlobalVariable._DetainedLicnese.IsReleased = true;
            GlobalVariable._DetainedLicnese.ReleaseDate = DateTime.Now;
            GlobalVariable._DetainedLicnese.ReleasedByUserID = GlobalVariable._CurrentUser.UserID;
            GlobalVariable._DetainedLicnese.ReleaseApplicationID = GlobalVariable._Application.ApplicationID;
        }

        private void btnRelease_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are You Sure you want to release to this License?", "Sure", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _FillApplicationObject();

                if (GlobalVariable._Application.Save())
                {
                    ctrlDetainInfo1.ApplicationID = GlobalVariable._Application.ApplicationID.ToString();
                    _FillDetainLicenseUpdatedObject();
                    if (GlobalVariable._DetainedLicnese.Save())
                    {
                        MessageBox.Show("Release License Was Successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Release License Was Faild.", "Faild", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    }
                }
                else
                {
                    MessageBox.Show("Application Was Faild.", "Faild", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
            }
        }
    }
}
