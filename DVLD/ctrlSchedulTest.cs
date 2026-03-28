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
    public partial class ctrlSchedulTest : UserControl
    {
        public ctrlSchedulTest()
        {
            InitializeComponent();
        }

        private void ctrlSchedulTest_Load(object sender, EventArgs e)
        {
            //dateTimePicker1.MinDate = DateTime.Now;
        }

        public string Date
        {
            set { lblDate.Text = value; }
            get { return lblDate.Text; }
        }

        public bool DateVisible
        {
            set { lblDate.Visible = value; }
            get { return lblDate.Visible; }
        }

      

        public string DLAppID
        {
            set { lblDLAPPID.Text = value; }
            get { return lblDLAPPID.Text; }
        }

        public string DClass
        {
            set { lblDClass.Text = value; }
            get { return lblDClass.Text; }
        }

        public string DriverName
        {
            set { lblName.Text = value; }
            get { return lblName.Text; }
        }

        public string Trail
        {
            set { lblTrail.Text = value; }
            get { return lblTrail.Text; }
        }

        public string Fees
        {
            set { lblFees.Text = value; }
            get { return lblFees.Text; }
        }

        public DateTime AppointmentDate
        {
            get { return dateTimePicker1.Value; }
            set { dateTimePicker1.Value = value; }
        }
        public bool AppointmentDateEnabled
        {
            get { return dateTimePicker1.Enabled; }
            set { dateTimePicker1.Enabled = value; }
        }
        public bool AppointmentDateVisible
        {
            get { return dateTimePicker1.Visible; }
            set { dateTimePicker1.Visible = value; }
        }

        public bool Statementlocked
        {
            set { lblTextToLockedAppointment.Visible = value; }
            get { return lblTextToLockedAppointment.Visible; }
        }

        public string Mode
        {
            set { lblMode.Text = value; }
            get { return lblMode.Text; }
        }

        public bool TestIDVisible
        {
            get { return groupBoxTestID.Enabled; }
            set { groupBoxTestID.Enabled = value; }
        }

        public string TestID
        {
            set { lblTestID.Text = value; }
            get { return lblTestID.Text; }
        }

        public string Title
        {
            set { groupBox1.Text = value; }
            get { return groupBox1.Text; }
        }
        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
