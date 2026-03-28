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
    public partial class ReplaceForDamagedOrLost : Form
    {
        public ReplaceForDamagedOrLost()
        {
            InitializeComponent();

            GlobalVariable._ApplicationType = clsManageApplictionTypeBussiness.Find((int)GlobalVariable.EnApplicationsType.ReplacementforaDamagedDrivingLicense);
        }

        private void _FillDataBeforeSearchOnLicense()
        {
            ctrlApplicationInfoForLicenseReplacement1.ApplicationDate = DateTime.Now.ToShortDateString();
            ctrlApplicationInfoForLicenseReplacement1.CreatedBy = GlobalVariable._CurrentUser.Username;
        }

        private void ReplaceForDamagedOrLost_Load(object sender, EventArgs e)
        {
            _FillDataBeforeSearchOnLicense();
        }

        private void _DriverLicenseInfoEMPTY()
        {
            ctrlDriverLicenseInfo1.Class = "[???]";
            ctrlDriverLicenseInfo1.DriverName = "[???]";
            ctrlDriverLicenseInfo1.LicenseID = "[???]";
            ctrlDriverLicenseInfo1.NationalNo = "[???]";
            ctrlDriverLicenseInfo1.Gendor = "[???]";
            ctrlDriverLicenseInfo1.IssueDate = "[???]";
            ctrlDriverLicenseInfo1.IssueReason = "[???]";
            ctrlDriverLicenseInfo1.Notes = "[???]";
            ctrlDriverLicenseInfo1.IsActive = "[???]";
            ctrlDriverLicenseInfo1.DateOfBirth = "[???]";
            ctrlDriverLicenseInfo1.DriverID = "[???]";
            ctrlDriverLicenseInfo1.ExpirationDate = "[???]";
            ctrlDriverLicenseInfo1.IsDetained = "[???]";
            ctrlDriverLicenseInfo1.ImagePath = null;
        }

        private void _ApplicationInfoForLicenseReplacementEMPTY()
        {
            ctrlApplicationInfoForLicenseReplacement1.LRApplicationID = "[???]";
            ctrlApplicationInfoForLicenseReplacement1.ReplacedLicenseID = "[???]";
            ctrlApplicationInfoForLicenseReplacement1.OldLicenseID = "[???]";

        }

        private void _MakeGlobalIsNull()
        {
            GlobalVariable._License = null;
            GlobalVariable._LicenseClass = null;
            GlobalVariable._Driver = null;
            GlobalVariable._Person = null;
            GlobalVariable._Application = null;
        }

        private void radioButtonDamagedLicense_CheckedChanged(object sender, EventArgs e)
        {
            GlobalVariable._ApplicationType = clsManageApplictionTypeBussiness.Find((int)GlobalVariable.EnApplicationsType.ReplacementforaDamagedDrivingLicense);

            _MakeGlobalIsNull();
            lblMode.Text = "Replacement for Damaged License";
            _ApplicationInfoForLicenseReplacementEMPTY();
            _DriverLicenseInfoEMPTY();
            btnRenew.Enabled = false;

        }

        private void radioButtonLostLicense_CheckedChanged(object sender, EventArgs e)
        {
            GlobalVariable._ApplicationType = clsManageApplictionTypeBussiness.Find((int)GlobalVariable.EnApplicationsType.ReplacementforaLostDrivingLicense);

            _MakeGlobalIsNull();
            lblMode.Text = "Replacement for Lost License";
            _ApplicationInfoForLicenseReplacementEMPTY();
            _DriverLicenseInfoEMPTY();
            btnRenew.Enabled = false;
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

            switch(GlobalVariable._License.IssueReason)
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

        private void _FillApplicationNewLicenseInfo()
        {  
            ctrlApplicationInfoForLicenseReplacement1.OldLicenseID = GlobalVariable._License.LicenseID.ToString();
            ctrlApplicationInfoForLicenseReplacement1.ApplicationFees = GlobalVariable._ApplicationType.Fees.ToString();
        }

        private void _FillDataOnTheScreen()
        {
            GlobalVariable._LicenseClass = clsLicenseClassesBussiness.Find(GlobalVariable._License.LicenseClass);

            GlobalVariable._Driver = clsDriverBussiness.Find(GlobalVariable._License.DriverID);

            GlobalVariable._Person = clsPeopleBussiness.Find(GlobalVariable._Driver.PersonID);

            _FillDataDriverLicenseInfo();
            _FillApplicationNewLicenseInfo();
        }


        private void btnSearchLLD_Click(object sender, EventArgs e)
        {
            GlobalVariable._License = clsLicenseBussiness.Find(int.Parse(textBox1.Text));

            if(GlobalVariable._License!=null)
            {
                _FillDataOnTheScreen();

                if(GlobalVariable._License.IsActive)
                {
                    btnRenew.Enabled = true;
                }
                else
                {
                    btnRenew.Enabled = false ;
                    MessageBox.Show("Selected License is not active,choose an active License", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }

            }
            else
            {
                MessageBox.Show("License With ID = " + textBox1.Text + "Is Not Found.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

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

        private void _FillLicenseObject()
        {
            GlobalVariable._License = null;

            GlobalVariable._License = new clsLicenseBussiness();

            GlobalVariable._License.ApplicationID = GlobalVariable._Application.ApplicationID;
            GlobalVariable._License.DriverID = GlobalVariable._Driver.DriverID;
            GlobalVariable._License.LicenseClass = GlobalVariable._LicenseClass.ClassID;
            GlobalVariable._License.IssueDate = DateTime.Now;
            GlobalVariable._License.ExpirationDate = GlobalVariable._License.IssueDate.AddYears(GlobalVariable._LicenseClass.DefaultValidityLength);
            GlobalVariable._License.Notes = "";
            GlobalVariable._License.PaidFees = (GlobalVariable._ApplicationType.Fees + GlobalVariable._LicenseClass.ClassFees);
            GlobalVariable._License.IsActive = true;
            if (radioButtonDamagedLicense.Checked)
            {
                GlobalVariable._License.IssueReason = (int)GlobalVariable.enIssueReason.ReplaceForDamaged;
            }
            else
            {
                GlobalVariable._License.IssueReason = (int)GlobalVariable.enIssueReason.ReplaceForLost;

            }
            GlobalVariable._License.CreatedByUserID = GlobalVariable._CurrentUser.UserID;

        }

        private bool DisableOldLicense()
        {

            GlobalVariable._License.IsActive = false;

            return GlobalVariable._License.Save();
        }

        private void btnRenew_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are You Sure You Want To Renew License ? ", "Sure", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _FillApplicationObject();
                if (GlobalVariable._Application.Save())
                {
                    ctrlApplicationInfoForLicenseReplacement1.LRApplicationID = GlobalVariable._Application.ApplicationID.ToString();

                    if (DisableOldLicense())
                    {
                        _FillLicenseObject();

                        if (GlobalVariable._License.Save())
                        {
                            MessageBox.Show("Licensed Renewed Successfully With ID = " + GlobalVariable._License.LicenseID.ToString(), "License Issued", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ctrlApplicationInfoForLicenseReplacement1.ReplacedLicenseID = GlobalVariable._License.LicenseID.ToString();
                        }
                        else
                        {
                            MessageBox.Show("An Error In New License Save", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                        }
                    }
                    else
                    {
                        MessageBox.Show("An Error In Disable Old License Save", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    }

                }
                else
                {
                    MessageBox.Show("An Error In Application Save", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            _MakeGlobalIsNull();
            GlobalVariable._ApplicationType = null;
            this.Close();
        }
    }
}
