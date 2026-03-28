using DVLD.Properties;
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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.IO;

namespace DVLD
{
    public partial class ctrlPerson : UserControl
    {
        public ctrlPerson()
        {
            InitializeComponent();
        }

        enum enGendor { Male=0,Female};

        enGendor _Gendor;

        string _SourcePath = "";
        string _destpath = "";
        string destFolder = "";
        string _PathToDelete = "";


        //try
        //{
        //    string sourcePath = openFileDialog.FileName;         // المسار الأصلي للصورة
        //    string destFolder = @"C:\DVLD_Images";                      // المجلد الهدف (ثابت)

        //    // اسم الملف فقط (مثلاً photo1.png أو test.jpg)
        //    string fileName = Path.GetFileName(sourcePath);

        //    // المسار النهائي للنسخة
        //    string destPath = Path.Combine(destFolder, fileName);



        //    File.Copy(sourcePath,destPath , true);
        //}


        public string FirstName
        {
            set { textBoxFirstName.Text = value; }
            get { return textBoxFirstName.Text; }
        }

        public string SecondName
        {
            set { textBoxSecondName.Text = value; }
            get { return textBoxSecondName.Text; }
        }

        public string ThirdName
        {
            set { textBoxThirdName.Text = value; }
            get { return textBoxThirdName.Text; }
        }

        public string LastName
        {
            set { textBoxLastName.Text = value; }
            get { return textBoxLastName.Text; }
        }

        public string NationalNo
        {
            set { textBoxNationalNo.Text = value; }
            get { return textBoxNationalNo.Text; }
        }

        public DateTime DateOfBirth
        {
            set { dateTimePickerDateOfBirth.Value = value; }
            get { return dateTimePickerDateOfBirth.Value; }
        }
        public string Phone
        {
            set { textBoxPhone.Text = value; }
            get { return textBoxPhone.Text; }
        }

        public string Email
        {
            set { textBoxEmail.Text = value; }
            get { return textBoxEmail.Text; }
        }

        public string Address
        {
            set { textBoxAddress.Text = value; }
            get { return textBoxAddress.Text; }
        }

        public string Country
        {
            get { return comboBoxCountry.SelectedItem?.ToString(); }
            set { comboBoxCountry.SelectedItem = value; }
        }

        private string _imagePath;

        private void LoadImage()
        {
            if(!string.IsNullOrEmpty(_imagePath)&&File.Exists(_imagePath))
            {
                pictureBoxOfPerson.ImageLocation = _imagePath;
            }
        }

        public string ImagePath
        {
            set {
                _imagePath = value;
                LoadImage();
                }

            get { return _imagePath; }
        }

        public int SelectedIndex
        {
            set { comboBoxCountry.SelectedIndex = value; }
            get { return comboBoxCountry.SelectedIndex; }
        }
        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Form ParentFrom = this.FindForm();

            if(ParentFrom!=null)
            {
                ParentFrom.Close();
            }
        }

        private void _FillCountriesInComboBox()
        {
            DataTable dt = new DataTable();

            dt = clsCountriesBussiness.GetAllCountriesInTheSystem();

            foreach (DataRow row in dt.Rows)
            {
                comboBoxCountry.Items.Add(row["CountryName"]);
            }
        }

        private void _LoadDataPersonToForm()
        {
            FirstName = GlobalVariable._Person.FirstName;
            SecondName = GlobalVariable._Person.SecondName;
            ThirdName = GlobalVariable._Person.ThirdName;
            LastName = GlobalVariable._Person.LastName;

            NationalNo = GlobalVariable._Person.NationlaNo;
            DateOfBirth = GlobalVariable._Person.DateOfBirth;
            
            if(GlobalVariable._Person.Gendor==(int)enGendor.Male)
            {
                radioButtonMale.Checked=true;
            }
            else
            {
                radioButtonFemale.Checked = true;
            }

            Phone = GlobalVariable._Person.Phone;
            Email = GlobalVariable._Person.Email;
            SelectedIndex = GlobalVariable._Person.NationalityCountryID - 1;
            Address = GlobalVariable._Person.Address;

            ImagePath = GlobalVariable._Person.ImagePath;

            if(ImagePath!="")
            {
                _destpath = ImagePath;

                pictureBoxOfPerson.ImageLocation = _destpath;
                linkLabelRemove.Visible = true;
            }

            else
            {
                _destpath = "";
            }

        }

       private void _Load()
       {
            dateTimePickerDateOfBirth.MaxDate = DateTime.Today.AddYears(-18);
            _FillCountriesInComboBox();

            if(GlobalVariable._Person.PersonID!=-1)
            {
                _LoadDataPersonToForm();
            }

       }

        private void ctrlPerson_Load(object sender, EventArgs e)
        {
            _Load();
        }

        private void radioButtonMale_CheckedChanged(object sender, EventArgs e)
        {
            pictureBoxOfPerson.Image = Resources.Male_512;

            _Gendor = enGendor.Male;

            linkLabelRemove.Visible = false;
        }

        private void radioButtonFemale_CheckedChanged(object sender, EventArgs e)
        {
           pictureBoxOfPerson.Image = Resources.Female_512;

            _Gendor = enGendor.Female;

            linkLabelRemove.Visible = false;

        }

        private void textBoxFirstName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(textBoxFirstName.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(textBoxFirstName, "Please Enter First Name!");
                textBoxFirstName.Focus();
            }
            else
            {
                errorProvider1.SetError(textBoxFirstName, "");
                e.Cancel = false;
            }
        }

        private void textBoxSecondName_Validating(object sender, CancelEventArgs e)
        {
            if(string.IsNullOrEmpty(textBoxSecondName.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(textBoxSecondName, "Please Enter Second Name!");
                textBoxSecondName.Focus();
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(textBoxSecondName, "");
            }
        }

        private void textBoxThirdName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(textBoxThirdName.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(textBoxThirdName, "Please Enter Third Name!");
                textBoxThirdName.Focus();
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(textBoxThirdName, "");
            }
        }

        private void textBoxLastName_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(textBoxLastName.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(textBoxLastName, "Please Enter Last Name!");
                textBoxLastName.Focus();
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(textBoxLastName, "");
            }
        }

        private void textBoxNationalNo_Validating(object sender, CancelEventArgs e)
        {

            if(string.IsNullOrEmpty(textBoxNationalNo.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(textBoxNationalNo, "Please Enter National Number!");
                textBoxNationalNo.Focus();
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(textBoxNationalNo, "");
            }

            if (clsPeopleBussiness.IsNationalNumberExist(textBoxNationalNo.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(textBoxNationalNo, "This National Number Is Already Exist!");
                textBoxNationalNo.Focus();
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(textBoxNationalNo, "");

            }
        }

        private void textBoxPhone_Validating(object sender, CancelEventArgs e)
        {
            if(string.IsNullOrEmpty(textBoxPhone.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(textBoxPhone, "Please Enter The Phone Number!");
                textBoxPhone.Focus();
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(textBoxPhone, "");
            }
        }

        private void textBoxAddress_Validating(object sender, CancelEventArgs e)
        {
            if(string.IsNullOrEmpty(textBoxAddress.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(textBoxAddress, "Please Enter The Address!");
                textBoxAddress.Focus();
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(textBoxAddress, "");
            }
        }

        private void textBoxEmail_Validating(object sender, CancelEventArgs e)
        {
            if(!string.IsNullOrEmpty(textBoxEmail.Text))
            {
                if(!textBoxEmail.Text.Contains("@gamil.com"))
                {
                    e.Cancel = true;
                    errorProvider1.SetError(textBoxEmail, "This Fild Should Have '@gamil.com'");
                    textBoxEmail.Focus();
                }
                else
                {
                    e.Cancel = false;
                    errorProvider1.SetError(textBoxEmail, "");
                }
            }
        }

        private void linkLabelSetImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "Choose Picture";
            openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";

            if(openFileDialog.ShowDialog()==DialogResult.OK)
            {
                pictureBoxOfPerson.Image = Image.FromFile(openFileDialog.FileName);

                _SourcePath = openFileDialog.FileName;

                destFolder = @"C:\DVLD_Images";

                string fileName = Path.GetFileName(_SourcePath);

                _destpath = Path.Combine(destFolder, fileName);


                linkLabelRemove.Visible = true;
            }
        }

        private void linkLabelRemove_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

            _PathToDelete = pictureBoxOfPerson.ImageLocation;
            

            if(radioButtonMale.Checked)
            {
                pictureBoxOfPerson.Image = Resources.Male_512;
            }
            else
            {
                pictureBoxOfPerson.Image = Resources.Female_512;
            }

            linkLabelRemove.Visible = false;

            _SourcePath = "";
            _destpath = "";
            destFolder = "";
        }

        private void LoadInfoToGlobalVariable()
        {
            GlobalVariable._Person.FirstName = FirstName;
            GlobalVariable._Person.SecondName = SecondName;
            GlobalVariable._Person.ThirdName = ThirdName;
            GlobalVariable._Person.LastName = LastName;
            GlobalVariable._Person.NationlaNo = NationalNo;
            GlobalVariable._Person.DateOfBirth = DateOfBirth;
            GlobalVariable._Person.Gendor = (int)_Gendor;
            GlobalVariable._Person.Phone = Phone;
            GlobalVariable._Person.Email = Email;
            GlobalVariable._Person.NationalityCountryID = SelectedIndex + 1;
            GlobalVariable._Person.Address = Address;

                                  // المجلد الهدف (ثابت)

            

            GlobalVariable._Person.ImagePath = _destpath;



        }

        private void Save()
        {
            if(MessageBox.Show("Are You Sure You Want To Save This Information ?","Save",MessageBoxButtons.YesNoCancel)==DialogResult.Yes)
            {
                LoadInfoToGlobalVariable();
                if(GlobalVariable._Person.Save())
                {
                    if (_SourcePath == "" || _destpath == "")
                    {

                    }
                    else
                    {
                        File.Copy(_SourcePath, _destpath, true);
                    }

                    //if(!linkLabelRemove.Visible)
                    //{
                    //    if (File.Exists(_PathToDelete))
                    //    {
                    //        File.Delete(_PathToDelete);
                    //    }
                    //}

                    MessageBox.Show("Data Saved Succeefully.", "Information", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Data UnSaved", "Wrong", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);
                }
            }

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            Save();
            clsPeopleBussiness.DeletePictureIsNotFoundInDataBase();
        }

        private void textBoxFirstName_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
