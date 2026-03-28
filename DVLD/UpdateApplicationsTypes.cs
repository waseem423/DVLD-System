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
    public partial class UpdateApplicationsTypes : Form
    {
        int _ApplicationID = 0;

        public UpdateApplicationsTypes(int ApplicationID)
        {
            InitializeComponent();

            _ApplicationID = ApplicationID;
        }

        private void GetApplicationTypeByID()
        {
            GlobalVariable._ApplicationType = clsManageApplictionTypeBussiness.Find(_ApplicationID);
        }

        private void _LoadDataFromObjectToForm()
        {
            lblID.Text = GlobalVariable._ApplicationType.ApplicationTypeID.ToString();
            textBoxTitle.Text = GlobalVariable._ApplicationType.Title;
            numericUpDown1.Value = GlobalVariable._ApplicationType.Fees;
        }

        private void _Load()
        {
            GetApplicationTypeByID();
            if(GlobalVariable._ApplicationType!=null)
            {
                _LoadDataFromObjectToForm();
            }
        }

        private void FillDataToObject()
        {
            GlobalVariable._ApplicationType.Title = textBoxTitle.Text;
            GlobalVariable._ApplicationType.Fees = numericUpDown1.Value;
        }

        

        private void UpdateApplicationsTypes_Load(object sender, EventArgs e)
        {
            _Load();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            GlobalVariable._ApplicationType = null;
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if(numericUpDown1.Value==0||string.IsNullOrEmpty(textBoxTitle.Text))
            {
                MessageBox.Show("Fill Title And Fees Before Click Save.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                FillDataToObject();

                if(GlobalVariable._ApplicationType.Update())
                {
                    MessageBox.Show("Data Saved Successfully.", "Successed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Data Saved UnSuccessfully.", "Faild", MessageBoxButtons.OK, MessageBoxIcon.Warning );

                }
            }
        }
    }
}
