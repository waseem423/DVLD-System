using DVLD_BussinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace DVLD
{
    public partial class frmAddEditUser : Form
    {
        enum enMode { AddNew,Update};
        enMode _mode;


        int _UserID = 0;

        public frmAddEditUser(int UserID)
        {
            InitializeComponent();

            _UserID = UserID;

            if(_UserID==-1)
            {
                _mode = enMode.AddNew;
            }
            else
            {
                _mode = enMode.Update;
            }

        }



        enum enFind { NationalNo=0,PerosnID=1};

        enFind Find;

        bool IsNumberOnly = false;

        private void btnAddPerson_Click(object sender, EventArgs e)
        {
            AddEditPerson NewPerson = new AddEditPerson(-1);
            NewPerson.ShowDialog();
        }

        private void _LoadDefaultValue()
        {
            comboBoxToFindPerson.SelectedIndex = 0;
            Find = enFind.NationalNo;
            _MakePersonInfoEmpty();
        }

        private void frmAddNewUser_Load(object sender, EventArgs e)
        {

            if (_mode == enMode.AddNew)
            {
                lblMode.Text = "Add New User";

                GlobalVariable._User = new clsUsersBussiness();

                _LoadDefaultValue();

                btnSearch.Visible = true ;
                btnAddPerson.Visible = true ;

            }
            else
            {
                lblMode.Text = "Update User";
                GlobalVariable._User = clsUsersBussiness.FindUsersByUserID(_UserID);
                if(GlobalVariable._User!=null)
                {
                    LoadDataFromUserObjectToForm();
                }
                btnSearch.Visible = false;
                btnAddPerson.Visible = false;
                Find = enFind.NationalNo;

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

            

            ctrlPersonInformation1.Country = GlobalVariable.Countries[GlobalVariable._Person.NationalityCountryID-1];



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


        private void comboBoxToFindPerson_TextChanged(object sender, EventArgs e)
        {
            if (_mode == enMode.AddNew)
            {

                switch (comboBoxToFindPerson.SelectedIndex)
                {
                    case 0:
                        Find = enFind.NationalNo;
                        IsNumberOnly = false;
                        textBoxToNationalNoOrPersonID.Clear();
                        break;

                    case 1:

                        Find = enFind.PerosnID;
                        IsNumberOnly = true;
                        textBoxToNationalNoOrPersonID.Clear();
                        break;
                }
            }
            else
            {
                switch (comboBoxToFindPerson.SelectedIndex)
                {
                    case 0:
                        Find = enFind.NationalNo;
                        textBoxToNationalNoOrPersonID.Text = GlobalVariable._User.NationlaNo;
                        break;

                    case 1:
                        Find = enFind.PerosnID;
                        textBoxToNationalNoOrPersonID.Text = GlobalVariable._User.PersonID.ToString();
                        break;
                }
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            switch(Find)
            {
                case enFind.NationalNo:
                    FindPersonByNationalNo();
                    break;

                case enFind.PerosnID:
                    FindPersonByPersonID();
                    break;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            GlobalVariable._Person = null;
            GlobalVariable._User = null;
            this.Close();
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

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (_mode == enMode.AddNew)
            {
                if (GlobalVariable._Person != null)
                {
                    if (!clsUsersBussiness.IsPersonFoundInUsersTable(GlobalVariable._Person.PersonID))
                    {
                        tabControl1.SelectedTab = tabPage2;
                    }
                    else
                    {
                        MessageBox.Show("Selected Person Already Has A User,Choose Another One.", "Selected Another Person",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Select Person Or Add New Person And Go To Next.", "Empty",
                                           MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                tabControl1.SelectedTab = tabPage2;

            }
        }

        private void textBox1_Validating(object sender, CancelEventArgs e)
        {
            if(string.IsNullOrEmpty(textBoxUsername.Text))
            {

                btnSave.Enabled = false;
                e.Cancel = true;
                errorProvider1.SetError(textBoxUsername, "Username Cannot be blank!");
                textBoxUsername.Focus();
            }
            else
            {
                btnSave.Enabled = true;
                e.Cancel = false;
                errorProvider1.SetError(textBoxUsername, "");
            }

           


        }

        private void _LoadDataFromFormToUserObject()
        {
            if (_mode == enMode.AddNew)
            {
                if (!clsUsersBussiness.IsPersonFoundInUsersTable(GlobalVariable._Person.PersonID))
                {
                    GlobalVariable._User.PersonID = GlobalVariable._Person.PersonID;

                }
                else
                {
                    MessageBox.Show("Selected Person Already Has A User,Choose Another One.", "Selected Another Person",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            GlobalVariable._User.Username = textBoxUsername.Text;
            GlobalVariable._User.Password = textBoxPassword.Text;
            GlobalVariable._User.IsActive = checkBoxIsActive.Checked;
        }

        private void _UpdateDataFromUserObjectToForm()
        {
            lblMode.Text = "Update User";

            lblUserID.Text = GlobalVariable._User.UserID.ToString();
            textBoxUsername.Text = GlobalVariable._User.Username;
            textBoxPassword.Text = GlobalVariable._User.Password;
            checkBoxIsActive.Checked = GlobalVariable._User.IsActive;
        }

        private void LoadDataFromUserObjectToForm()
        {
            ctrlPersonInformation1.PersonID = GlobalVariable._User.PersonID.ToString();
            ctrlPersonInformation1.Name = GlobalVariable._User.FirstName +
                " " + GlobalVariable._User.SecondName + " " +
                GlobalVariable._User.ThirdName + " " +
                GlobalVariable._User.LastName;

            ctrlPersonInformation1.NationalNo = GlobalVariable._User.NationlaNo;
            if (GlobalVariable._User.Gendor == 0)
            {
                ctrlPersonInformation1.Gendor = "Male";
            }
            else
            {
                ctrlPersonInformation1.Gendor = "Female";

            }

            ctrlPersonInformation1.Email = GlobalVariable._User.Email;
            ctrlPersonInformation1.Address = GlobalVariable._User.Address;
            ctrlPersonInformation1.DateOfBirth = GlobalVariable._User.DateOfBirth.ToShortDateString();
            ctrlPersonInformation1.Phone = GlobalVariable._User.Phone;
            //ctrlPersonInformation1.Country=GlobalVariable._Person.

            if (GlobalVariable._User.ImagePath != "")
            {
                ctrlPersonInformation1.ImagePath = GlobalVariable._User.ImagePath;
            }
            else
            {
                if (GlobalVariable._User.Gendor == 0)
                {
                    ctrlPersonInformation1.ImagePath = GlobalVariable._MalePath;
                }
                else
                {
                    ctrlPersonInformation1.ImagePath = GlobalVariable._FemalePath;
                }
            }



            ctrlPersonInformation1.Country = GlobalVariable.Countries[GlobalVariable._User.NationalityCountryID - 1];

            lblUserID.Text = GlobalVariable._User.UserID.ToString();
            textBoxUsername.Text = GlobalVariable._User.Username;
            textBoxPassword.Text = GlobalVariable._User.Password;
            checkBoxIsActive.Checked = GlobalVariable._User.IsActive;

            switch(Find)
            {
                case enFind.NationalNo:
                    comboBoxToFindPerson.SelectedIndex = 0;
                    textBoxToNationalNoOrPersonID.Text = GlobalVariable._User.NationlaNo;
                    break;

                case enFind.PerosnID:
                    comboBoxToFindPerson.SelectedIndex = 1;
                    textBoxToNationalNoOrPersonID.Text = GlobalVariable._User.PersonID.ToString();
                    break;
            }

            textBoxUsername.Enabled = false;

        }


        private void btnSave_Click(object sender, EventArgs e)
        {
            _LoadDataFromFormToUserObject();

            if(MessageBox.Show("Are You Sure You Want To Save This Information?","Sure",MessageBoxButtons.YesNoCancel,MessageBoxIcon.Question)==DialogResult.Yes)
            {
                if(GlobalVariable._User.SaveUser())
                {
                    _mode = enMode.Update;
                    MessageBox.Show("Data Saved Successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _UpdateDataFromUserObjectToForm();
                    textBoxUsername.Enabled = false;
                    btnAddPerson.Visible = false;
                    btnSearch.Visible = false;
                }
                else
                {
                    MessageBox.Show("Data Saved UnSuccessfully", "Faild", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                }
            }

        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }

        private void textBoxPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(textBoxPassword.Text))
            {
                btnSave.Enabled = false;
                e.Cancel = true;
                errorProvider1.SetError(textBoxPassword, "Password Cannot be blank!");
                textBoxPassword.Focus();
            }
            else
            {
                btnSave.Enabled = true;
                e.Cancel = false;
                errorProvider1.SetError(textBoxPassword, "");
            }
        }

        private void textBoxConfirm_Validating(object sender, CancelEventArgs e)
        {
            if(textBoxConfirm.Text!=textBoxPassword.Text)
            {
                btnSave.Enabled = false;
                e.Cancel = true;
                errorProvider1.SetError(textBoxConfirm, "Password Confirmation Does Not Match Password!");
            }
            else
            {
                btnSave.Enabled = true;
                e.Cancel = false;
                errorProvider1.SetError(textBoxConfirm, "");
            }
        }

        private void textBoxUsername_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void textBoxUsername_Validated(object sender, EventArgs e)
        {
            if (clsUsersBussiness.IsUserNameExist(textBoxUsername.Text))
            {
                btnSave.Enabled = false;
                //e.Cancel = true;
                errorProvider1.SetError(textBoxUsername, "This Username Is Already Exist,Choose Another One.");
                textBoxUsername.Focus();
            }
            else
            {
                btnSave.Enabled = true;
                // e.Cancel = false;
                errorProvider1.SetError(textBoxUsername, "");
            }
        }

        
    }
}
