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
    public partial class ctrlAppBasicInfo : UserControl
    {
        public ctrlAppBasicInfo()
        {
            InitializeComponent();
        }

        public string ID
        {
            set { lblID.Text = value; }
            get { return lblID.Text; }
        }

        public string Status
        {
            set { lblStatus.Text = value; }
            get { return lblStatus.Text; }
        }

        public string Fees
        {
            set { lblFees.Text = value; }
            get { return lblFees.Text; }
        }

        public string Type
        {
            set { lblType.Text = value; }
            get { return lblType.Text; }
        } 

        public string Applicant
        {
            set { lblApplicant.Text = value; }
            get { return lblApplicant.Text; }
        }

        public string Date
        {
            set { lblDate.Text = value; }
            get { return lblDate.Text; }
        }

        public string StatusDate
        {
            set { lblStatusDate.Text = value; }
            get { return lblStatusDate.Text; }
        }

        public string CreatedByUser
        {
            set { lblUser.Text = value; }
            get { return lblUser.Text; }
        }

        private void linkLabelViewPersonInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (GlobalVariable._Person != null)
            {
                Person_Details PerDetails = new Person_Details(GlobalVariable._Person.PersonID);
                PerDetails.ShowDialog();
            }
            else
            {
                MessageBox.Show("Choose A Person.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}
