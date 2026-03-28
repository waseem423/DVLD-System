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
    public partial class frmManageTestTypes : Form
    {

       
        public frmManageTestTypes()
        {
            InitializeComponent();
           
        }

        private void button1_Click(object sender, EventArgs e)
        {
            GlobalVariable._TestTypes = null;
            this.Close();
        }

       

        private void LoadDataToForm()
        {
            DGVTests.DataSource = clsManageTestTypeBussiness.GetAllTestTypes();
            lblRecord.Text = clsManageTestTypeBussiness.GetNumberOfTestTypes().ToString();
            DGVTests.Columns["Title"].FillWeight = 100;
            DGVTests.Columns["Description"].FillWeight = 250;
            DGVTests.Columns["ID"].FillWeight = 50;
            DGVTests.Columns["Fees"].FillWeight = 50;

        }

        private void frmManageTestTypes_Load(object sender, EventArgs e)
        {
                LoadDataToForm();
        }

        private void editTestTypeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UpdateTestType UpTestType = new UpdateTestType((int)DGVTests.CurrentRow.Cells[0].Value);
            UpTestType.ShowDialog();
            LoadDataToForm();
        }
    }
}
