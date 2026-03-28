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
    public partial class ctrlDriverLicenseInfo : UserControl
    {
        public ctrlDriverLicenseInfo()
        {
            InitializeComponent();
        }

        public string Class
        {
            set { lblClass.Text = value; }
            get { return lblClass.Text; }
        }

        public string DriverName
        {
            set { lblName.Text = value;}
            get { return lblName.Text; }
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

        public string IssueReason
        {
            set { lblIssueReason.Text = value; }
            get { return lblIssueReason.Text; }
        }

        public string Notes
        {
            set { lblNotes.Text = value; }
            get { return lblNotes.Text; }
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

        public string IsDetained
        {
            set { lblIsDetained.Text = value; }
            get { return lblIsDetained.Text; }
        }

        public string ImagePath
        {
            get { return pictureBoxOfPerson.ImageLocation; }
            set { pictureBoxOfPerson.ImageLocation = value; }
        }

    }
}
