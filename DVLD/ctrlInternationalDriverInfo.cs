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
    public partial class ctrlInternationalDriverInfo : UserControl
    {
        public ctrlInternationalDriverInfo()
        {
            InitializeComponent();
        }

        public string DriverName
        {
            set { lblName.Text = value; }
            get { return lblName.Text; }
        }

        public string intLicseneID
        {
            set { lblIntLicenseID.Text = value; }
            get { return lblIntLicenseID.Text; }
        }

        public string ApplicationID
        {
            set { lblApplicationID.Text = value; }
            get { return lblApplicationID.Text; }
        }

        public string LicenseID
        {
            set { lblLicenseID.Text = value; }
            get { return lblLicenseID.Text; }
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

        public string IssueDate
        {
            set { lblIssueDate.Text = value; }
            get { return lblIssueDate.Text; }
        }

       

       

        public string IsActive
        {
            set { lblIsActive.Text = value; }
            get { return lblIsActive.Text; }
        }

        public string DateOfBirth
        {
            set { lblDateOfBirth.Text = value; }
            get { return lblDateOfBirth.Text; }
        }

        public string DriverID
        {
            set { lblDriverID.Text = value; }
            get { return lblDriverID.Text; }
        }

        public string ExpirationDate
        {
            set { lblExpirationDate.Text = value; }
            get { return lblExpirationDate.Text; }
        }

       

        public string ImagePath
        {
            get { return pictureBoxOfPerson.ImageLocation; }
            set { pictureBoxOfPerson.ImageLocation = value; }
        }
    }
}
