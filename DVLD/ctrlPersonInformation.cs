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
    public partial class ctrlPersonInformation : UserControl
    {
        public ctrlPersonInformation()
        {
            InitializeComponent();
        }

        // داخل UserControl
        //public string LabelText
        //{
        //    get { return label1.Text; }
        //    set { label1.Text = value; }
        //}

        public string PersonID
        {
            set { lblPersonID.Text = value; }
            get { return lblPersonID.Text; }
        }

        public string Name
        {
            set { lblName.Text = value; }
            get { return lblName.Text; }
        }

        public string NationalNo
        {
            set { lblNationalNo.Text = value; }
            get { return lblNationalNo.Text; }
        }

        public string Gendor
        {
            set { lblGendor.Text = value; }
            get { return lblGendor.Text; }
        }

        public string Email
        {
            set { lblEmail.Text = value; }
            get { return lblEmail.Text; }
        }

        public string Address
        {
            set { lblAddress.Text = value; }
            get { return lblAddress.Text; }
        }

        public string DateOfBirth
        {
            set { lblDateOfBirth.Text = value; }
            get { return lblDateOfBirth.Text; }
        }

        public string Phone
        {
            set { lblPhone.Text = value; }
            get { return lblPhone.Text; }
        }

        public string Country
        {
            set { lblCountry.Text = value; }
            get { return lblCountry.Text; }
        }


        public string ImagePath
        {
            get { return pictureBoxPerson.ImageLocation; }
            set { pictureBoxPerson.ImageLocation = value; }
        }


        private void ctrlPersonInformation_Load(object sender, EventArgs e)
        {

        }

        private void linkLabelEditPersonInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (GlobalVariable._Person != null)
            {
                AddEditPerson Form = new AddEditPerson(GlobalVariable._Person.PersonID);
                Form.ShowDialog();
            }
            else
            {
                MessageBox.Show("Choose A Person.","Error",MessageBoxButtons.OK,MessageBoxIcon.Error);
            }
        }
    }
}
