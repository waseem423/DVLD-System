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
    public partial class UpdateTestType : Form
    {
        int _TestID;
        public UpdateTestType(int TestID)
        {
            InitializeComponent();
            _TestID = TestID;
        }

        private void GetTestTypeByTestID()
        {
            GlobalVariable._TestTypes = clsManageTestTypeBussiness.Find(_TestID);
        }

        private void LoadDataToForm()
        {
            lblID.Text = GlobalVariable._TestTypes.TestID.ToString();
            textBoxTitle.Text = GlobalVariable._TestTypes.Title.ToString();
            textBoxDescription.Text = GlobalVariable._TestTypes.Description;
            numericUpDown1.Value = GlobalVariable._TestTypes.Fees;

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            GlobalVariable._TestTypes = null;
            this.Close();
        }

        private void UpdateTestType_Load(object sender, EventArgs e)
        {
            GetTestTypeByTestID();

            if(GlobalVariable._TestTypes!=null)
            {
                LoadDataToForm();
            }
        }

        private void LoadDataFromFormToObject()
        {
            GlobalVariable._TestTypes.Title = textBoxTitle.Text;
            GlobalVariable._TestTypes.Description = textBoxDescription.Text;
            GlobalVariable._TestTypes.Fees = numericUpDown1.Value;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrEmpty(textBoxTitle.Text)
                ||
                string.IsNullOrEmpty(textBoxDescription.Text)
                ||
                numericUpDown1.Value==0)
            {
                MessageBox.Show("Fill Title and Description and Fees Before Click Save.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                LoadDataFromFormToObject();
                if (GlobalVariable._TestTypes.UpdateTestType())
                {

                   
                    MessageBox.Show("Data Saved Successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Data Saved UnSuccessfully.", "Faild", MessageBoxButtons.OK, MessageBoxIcon.Warning );

                }
            }
        }
    }
}
