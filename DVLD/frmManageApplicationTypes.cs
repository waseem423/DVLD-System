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
    public partial class frmManageApplicationTypes : Form
    {
        public frmManageApplicationTypes()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void _Load()
        {
            DGVApplicatiolnTypes.DataSource = clsManageApplictionTypeBussiness.GetApplicationTypes();
            lblRecord.Text = clsManageApplictionTypeBussiness.GetNumberOfApplicationTypes().ToString();
            DGVApplicatiolnTypes.Columns["Title"].FillWeight = 200;
            DGVApplicatiolnTypes.Columns["ID"].FillWeight = 50;
            DGVApplicatiolnTypes.Columns["Fees"].FillWeight = 70;
        }

        private void frmManageApplicationTypes_Load(object sender, EventArgs e)
        {
            _Load();
        }

        private void editApplicationTypeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UpdateApplicationsTypes Update = new UpdateApplicationsTypes((int)DGVApplicatiolnTypes.CurrentRow.Cells[0].Value);
            Update.ShowDialog();
            _Load();
        }
    }
}
