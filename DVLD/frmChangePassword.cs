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
    public partial class frmChangePassword : Form
    {
        int _UserID;

        public frmChangePassword(int UserID)
        {

            
            InitializeComponent();
            _UserID = UserID;
        }


        private void GetUserByUserID()
        {
            GlobalVariable._User = clsUsersBussiness.FindUsersByUserID(_UserID);
        }


        private void _LoadPersonInformation()
        {
            // ctrlUserInformation1.ctrlPersonInformation.PersonID = GlobalVariable._User.PersonID.ToString();

            ctrlUserInformation1.ctrlPersonInformation.PersonID = GlobalVariable._User.PersonID.ToString();
            ctrlUserInformation1.ctrlPersonInformation.Name = GlobalVariable._User.FirstName +
                " " + GlobalVariable._User.SecondName + " " +
                GlobalVariable._User.ThirdName + " " +
                GlobalVariable._User.LastName;

            ctrlUserInformation1.ctrlPersonInformation.NationalNo = GlobalVariable._User.NationlaNo;
            if (GlobalVariable._User.Gendor == 0)
            {
                ctrlUserInformation1.ctrlPersonInformation.Gendor = "Male";
            }
            else
            {
                ctrlUserInformation1.ctrlPersonInformation.Gendor = "Female";

            }

            ctrlUserInformation1.ctrlPersonInformation.Email = GlobalVariable._User.Email;
            ctrlUserInformation1.ctrlPersonInformation.Address = GlobalVariable._User.Address;
            ctrlUserInformation1.ctrlPersonInformation.DateOfBirth = GlobalVariable._User.DateOfBirth.ToShortDateString();
            ctrlUserInformation1.ctrlPersonInformation.Phone = GlobalVariable._User.Phone;
            //ctrlPersonInformation1.Country=GlobalVariable._Person.

            if (GlobalVariable._User.ImagePath != "")
            {
                ctrlUserInformation1.ctrlPersonInformation.ImagePath = GlobalVariable._User.ImagePath;
            }
            else
            {
                if (GlobalVariable._User.Gendor == 0)
                {
                    ctrlUserInformation1.ctrlPersonInformation.ImagePath = GlobalVariable._MalePath;
                }
                else
                {
                    ctrlUserInformation1.ctrlPersonInformation.ImagePath = GlobalVariable._FemalePath;
                }
            }



            ctrlUserInformation1.ctrlPersonInformation.Country = GlobalVariable.Countries[GlobalVariable._User.NationalityCountryID - 1];


        }

        private void _LoadUserInformation()
        {
            ctrlUserInformation1.UserID = GlobalVariable._User.UserID.ToString();
            ctrlUserInformation1.UserName = GlobalVariable._User.Username;

            if (GlobalVariable._User.IsActive)
            {
                ctrlUserInformation1.IsActive = "Yes";
                ctrlUserInformation1.TextColor = Color.Green;
            }
            else
            {
                ctrlUserInformation1.IsActive = "No";
                ctrlUserInformation1.TextColor = Color.Red;
            }
        }


       

        private void frmChangePassword_Load(object sender, EventArgs e)
        {
            GetUserByUserID();
            if (GlobalVariable._User != null)
            {
                _LoadPersonInformation();
                _LoadUserInformation();
            }

            GlobalVariable._Person = clsPeopleBussiness.Find(GlobalVariable._User.PersonID);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            GlobalVariable._Person = null;
            GlobalVariable._User = null;
            this.Close();
        }

        private void textBoxCurrentPassword_TextChanged(object sender, EventArgs e)
        {
            if(string.IsNullOrEmpty(textBoxCurrentPassword.Text)
                ||
                textBoxCurrentPassword.Text!=GlobalVariable._User.Password)
            {
                errorProvider1.SetError(textBoxCurrentPassword, "Enter Current Password");
                textBoxNewPassword.Enabled = false;
                textBoxConfirm.Enabled = false;
                btnSave.Enabled = false;

            }
            else
            {
                errorProvider1.SetError(textBoxCurrentPassword, "");
                textBoxNewPassword.Enabled = true ;
                textBoxConfirm.Enabled = true ;
                btnSave.Enabled = true;

            }
        }

        private void textBoxNewPassword_Validating(object sender, CancelEventArgs e)
        {
            if(string.IsNullOrEmpty(textBoxNewPassword.Text))
            {
                errorProvider1.SetError(textBoxNewPassword, "Enter The New Password");
                e.Cancel = false;
                textBoxNewPassword.Focus();
            }
            else
            {
                errorProvider1.SetError(textBoxNewPassword, "");
                e.Cancel = false;
            }
        }

        private void textBoxConfirm_Validating(object sender, CancelEventArgs e)
        {
            if(textBoxConfirm.Text!=textBoxNewPassword.Text)
            {
                e.Cancel = false;
                errorProvider1.SetError(textBoxConfirm, "Confirmation Does Not Match With The New Password!");
                textBoxConfirm.Focus();
            }
            else
            {
                errorProvider1.SetError(textBoxConfirm , "");
                e.Cancel = false;
            }
        }


        private void btnSave_Click_1(object sender, EventArgs e)
        {
            if (textBoxConfirm.Text != textBoxNewPassword.Text)
            {
                MessageBox.Show("Confirmation Does Not Math With The New Password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                GlobalVariable._User.Password = textBoxNewPassword.Text;
                if (GlobalVariable._User.SaveUser())
                {
                    MessageBox.Show("Data Saved Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Data Saved UnSuccessfully", "Faild", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                }
            }
        }

        private void ctrlUserInformation1_Load(object sender, EventArgs e)
        {

        }
    }
}
