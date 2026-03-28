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
    public partial class Detain_License : Form
    {
        public Detain_License()
        {
            InitializeComponent();
        }

        //"Selected Licnese Is Already detainded,choose another one.","Warning",MessageBoxButtons.Ok,MessageBoxIcon,Error
        private void _FillDataBeforeSearch()
        {
            detainInfo1.DetainDate = DateTime.Now.ToShortDateString();
            detainInfo1.CreatedBy = GlobalVariable._CurrentUser.Username;
        }

        private void Detain_License_Load(object sender, EventArgs e)
        {
            _FillDataBeforeSearch();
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
            detainInfo1.LicenseID = GlobalVariable._License.LicenseID.ToString();
        }

        private void _FillDataOnTheScreen()
        {
            GlobalVariable._LicenseClass = clsLicenseClassesBussiness.Find(GlobalVariable._License.LicenseClass);

            GlobalVariable._Driver = clsDriverBussiness.Find(GlobalVariable._License.DriverID);

            GlobalVariable._Person = clsPeopleBussiness.Find(GlobalVariable._Driver.PersonID);

            _FillDataDriverLicenseInfo();
            _FillDetainInfo();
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
                    MessageBox.Show("Selected Licnese Is Already detainded,choose another one.", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    btnDetain.Enabled = false;
                }
                else
                {
                    _FillDataOnTheScreen();
                    btnDetain.Enabled = true;
                }
            }
            else
            {
                MessageBox.Show("License With ID = "+textBox1.Text+" Is Not Found.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            
        }

        private void _FillDetainLicenseObject()
        {
            GlobalVariable._DetainedLicnese = new clsDetainedLicensesBussiness();

            GlobalVariable._DetainedLicnese.LicenseID = GlobalVariable._License.LicenseID;
            GlobalVariable._DetainedLicnese.DetainDate = DateTime.Now;
            GlobalVariable._DetainedLicnese.FineFees = detainInfo1.FineFees;
            GlobalVariable._DetainedLicnese.CreatedByUSerID = GlobalVariable._CurrentUser.UserID;
            GlobalVariable._DetainedLicnese.IsReleased = false;
            GlobalVariable._DetainedLicnese.ReleaseDate = null;
            GlobalVariable._DetainedLicnese.ReleasedByUserID = 0;
            GlobalVariable._DetainedLicnese.ReleaseApplicationID = 0;

        }

        private void btnDetain_Click(object sender, EventArgs e)
        {
            _FillDetainLicenseObject();

            if(GlobalVariable._DetainedLicnese.Save())
            {
                detainInfo1.DetainID = GlobalVariable._DetainedLicnese.DetainID.ToString();
                ctrlDriverLicenseInfo1.IsDetained = "Yes";
                btnDetain.Enabled = false;
            }
            else
            {
                MessageBox.Show("Error In Save.");
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
