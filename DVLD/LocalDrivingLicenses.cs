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
    public partial class LocalDrivingLicenses : Form
    {

        private enum enFilter { None=0,LDLAppID=1,NationalNo=2,FullName=3,Status=4};

        enFilter _Filter;

        private enum enStatus { All=0,New=1,Cancelled=2, Completed = 3 };

        enStatus _Status;

        enum enTest { ScheduleVisionTest=0,ScheduleWrittenTest=1,ScheduleStreetTest=2,AllTest=3};

        bool IsNumber = false;

        public LocalDrivingLicenses()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void _Load()
        {
            _Filter = enFilter.None;
            _Status = enStatus.All;

            DGVLocalApp.DataSource = clsLocalDrivingLicenseAppsBussiness.GetAllLocalDrivingLicenseApplications();
            lblRecord.Text = DGVLocalApp.Rows.Count.ToString();

            comboBoxForFilter.SelectedIndex = (int)_Filter;
            comboBoxStatus.SelectedIndex = (int)_Status;
            
            
        }

        private void LocalDrivingLicenses_Load(object sender, EventArgs e)
        {
            _Load();
        }

        private void FilterByLDLAPPID()
        {
            DGVLocalApp.DataSource = clsLocalDrivingLicenseAppsBussiness.FilterByLDLAPPID(textBoxForFilter.Text);
            lblRecord.Text = DGVLocalApp.Rows.Count.ToString();
        }

        private void FilterByNationalNo()
        {
            DGVLocalApp.DataSource = clsLocalDrivingLicenseAppsBussiness.FilterByNationalNo(textBoxForFilter.Text);
            lblRecord.Text = DGVLocalApp.Rows.Count.ToString();

        }

        private void FilterByFullName()
        {
            DGVLocalApp.DataSource = clsLocalDrivingLicenseAppsBussiness.FilterByFullName(textBoxForFilter.Text);
            lblRecord.Text = DGVLocalApp.Rows.Count.ToString();
        }

        private void FilterByStatus(string Status)
        {
            DGVLocalApp.DataSource = clsLocalDrivingLicenseAppsBussiness.FilterByStatus(_Status.ToString());
            lblRecord.Text = DGVLocalApp.Rows.Count.ToString();
        }

        private void comboBoxForFilter_TextChanged(object sender, EventArgs e)
        {
            switch(comboBoxForFilter.SelectedIndex)
            {
                case 0:
                    _Filter = enFilter.None;
                    _Status = enStatus.All;
                    comboBoxStatus.SelectedIndex = (int)(_Status);
                    
                    textBoxForFilter.Visible = false;
                    comboBoxStatus.Visible = false;
                    break;

                case 1:
                    _Filter = enFilter.LDLAppID;
                    _Status = enStatus.All;

                    textBoxForFilter.Visible = true;
                    comboBoxStatus.Visible = false;

                    break;

                case 2:
                    _Filter = enFilter.NationalNo;
                    _Status = enStatus.All;

                    textBoxForFilter.Visible = true;
                    comboBoxStatus.Visible = false;

                    break;

                case 3:
                    _Filter = enFilter.FullName;
                    _Status = enStatus.All;

                    textBoxForFilter.Visible = true;
                    comboBoxStatus.Visible = false;

                    break;
                case 4:
                    _Filter = enFilter.Status;
                    _Status = enStatus.All;

                    textBoxForFilter.Visible = false;
                    comboBoxStatus.Visible = true;

                    break;

                default:
                    _Filter = enFilter.None;
                    _Status = enStatus.All;

                    textBoxForFilter.Visible = false;
                    comboBoxStatus.Visible = false;

                    break;

            }
        }

        private void comboBoxStatus_TextChanged(object sender, EventArgs e)
        {
            switch(comboBoxStatus.SelectedIndex)
            {
                case 0:
                    _Status = enStatus.All;
                    _Load();
                    break;

                case 1:
                    _Status = enStatus.New;
                    FilterByStatus(_Status.ToString());
                    break;

                case 2:
                    _Status = enStatus.Completed;
                    FilterByStatus(_Status.ToString());
                    break;

                case 3:
                    _Status = enStatus.Cancelled;
                    FilterByStatus(_Status.ToString());
                    break;

                default:
                    _Load();
                    break;
            }
        }

        private void textBoxForFilter_TextChanged(object sender, EventArgs e)
        {
            switch(_Filter)
            {
                case enFilter.LDLAppID:
                    FilterByLDLAPPID();
                    break;

                case enFilter.NationalNo:
                    FilterByNationalNo();
                    break;

                case enFilter.FullName:
                    FilterByFullName();
                    break;

                case enFilter.Status:
                    FilterByStatus(_Status.ToString());
                    break;

                default:
                    _Load();
                    break;
            }
        }

        private void btnAddNewLocalApp_Click(object sender, EventArgs e)
        {
            frmNewLocalDrivingLicenseApplications AddNew = new frmNewLocalDrivingLicenseApplications();
            AddNew.ShowDialog();
            _Load();
        }

        private void _CancelApplication()
        {
            GlobalVariable._Application = clsApplicationsBussiness.Find(GlobalVariable._LocalDrivingLicense.ApplicationID);
            if (GlobalVariable._Application.ApplicationStatus != (int)enStatus.Cancelled)
            {
                GlobalVariable._Application.ApplicationStatus = (int)enStatus.Cancelled;

                if (GlobalVariable._Application.Save())
                {
                    MessageBox.Show("Application Cancelled Successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Application Cancelled Faild.", "Faild", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
            }
            else
            {
                MessageBox.Show("This application already Cancelled.", "Notes", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void cancelApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            GlobalVariable._LocalDrivingLicense = clsLocalDrivingLicenseAppsBussiness.Find((int)DGVLocalApp.CurrentRow.Cells[0].Value);
            if(GlobalVariable._LocalDrivingLicense!=null)
            {
                if(MessageBox.Show("Are You Sure You Want To Cancel this Application ?","Sure",MessageBoxButtons.YesNo,MessageBoxIcon.Question)==DialogResult.Yes)
                {
                    _CancelApplication();
                    _Load();
                }
            }
        }

        private void DGVLocalApp_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
            {
                // حدد السطر الحالي
                DGVLocalApp.ClearSelection();
                DGVLocalApp.Rows[e.RowIndex].Selected = true;

                string Status = (string)DGVLocalApp.Rows[e.RowIndex].Cells["Status"].Value;

                if(Status==enStatus.Cancelled.ToString())
                {
                    contextMenuStrip1.Items["editApplicationToolStripMenuItem"].Enabled = false;
                    contextMenuStrip1.Items["deleteApplicationToolStripMenuItem"].Enabled = false;
                    contextMenuStrip1.Items["cancelApplicationToolStripMenuItem"].Enabled = false;
                    contextMenuStrip1.Items["sechduleTestsToolStripMenuItem"].Enabled = false;
                    contextMenuStrip1.Items["issueDrivingLicenseFirstToolStripMenuItem"].Enabled = false;

                    contextMenuStrip1.Items["tToolStripMenuItem"].Enabled = false;

                }
                else
                {
                    contextMenuStrip1.Items["editApplicationToolStripMenuItem"].Enabled = true;
                    contextMenuStrip1.Items["deleteApplicationToolStripMenuItem"].Enabled = true;
                    contextMenuStrip1.Items["cancelApplicationToolStripMenuItem"].Enabled = true;
                    contextMenuStrip1.Items["sechduleTestsToolStripMenuItem"].Enabled = true;
                    contextMenuStrip1.Items["issueDrivingLicenseFirstToolStripMenuItem"].Enabled = true;

                    contextMenuStrip1.Items["tToolStripMenuItem"].Enabled = true;
                }
                int testValue = (int)DGVLocalApp.Rows[e.RowIndex].Cells["PassedTestCount"].Value;

                switch(testValue)
                {
                    case (int)enTest.ScheduleVisionTest:
                        {
                            //contextMenuStrip1.Items["sechduleTestsToolStripMenuItem"].Enabled = true ;
                            contextMenuStrip1.Items["issueDrivingLicenseFirstToolStripMenuItem"].Enabled = false;

                            //optionsToolStripMenuItem.DropDownItems["copyToolStripMenuItem"].Enabled = false;

                            sechduleTestsToolStripMenuItem.DropDownItems["scheduleVisionTestToolStripMenuItem"].Enabled = true;
                            sechduleTestsToolStripMenuItem.DropDownItems["scheduleWrittenTestToolStripMenuItem"].Enabled = false;
                            sechduleTestsToolStripMenuItem.DropDownItems["scheduleStreetTestToolStripMenuItem"].Enabled = false;

                            break;
                        }

                    case (int)enTest.ScheduleWrittenTest:
                        {
                            //contextMenuStrip1.Items["sechduleTestsToolStripMenuItem"].Enabled = true;
                            contextMenuStrip1.Items["issueDrivingLicenseFirstToolStripMenuItem"].Enabled = false;


                            sechduleTestsToolStripMenuItem.DropDownItems["scheduleVisionTestToolStripMenuItem"].Enabled = false ;
                            sechduleTestsToolStripMenuItem.DropDownItems["scheduleWrittenTestToolStripMenuItem"].Enabled = true ;
                            sechduleTestsToolStripMenuItem.DropDownItems["scheduleStreetTestToolStripMenuItem"].Enabled = false;
                            break;
                        }

                    case (int)enTest.ScheduleStreetTest:
                        {
                            //contextMenuStrip1.Items["sechduleTestsToolStripMenuItem"].Enabled = true;
                            contextMenuStrip1.Items["issueDrivingLicenseFirstToolStripMenuItem"].Enabled = false;

                            sechduleTestsToolStripMenuItem.DropDownItems["scheduleVisionTestToolStripMenuItem"].Enabled = false ;
                            sechduleTestsToolStripMenuItem.DropDownItems["scheduleWrittenTestToolStripMenuItem"].Enabled = false;
                            sechduleTestsToolStripMenuItem.DropDownItems["scheduleStreetTestToolStripMenuItem"].Enabled = true ;
                            break;
                        }

                    case (int)enTest.AllTest:
                        {
                            contextMenuStrip1.Items["sechduleTestsToolStripMenuItem"].Enabled = false;
                            if(Status!=enStatus.Cancelled.ToString())
                                contextMenuStrip1.Items["issueDrivingLicenseFirstToolStripMenuItem"].Enabled = true;
                            break;
                        }

                    default:
                        {
                            contextMenuStrip1.Items["sechduleTestsToolStripMenuItem"].Enabled = false;
                            break;
                        }
                }

                
                if(Status==enStatus.Completed.ToString())
                {
                    //editApplicationToolStripMenuItem
                    //deleteApplicationToolStripMenuItem
                    //cancelApplicationToolStripMenuItem
                    //sechduleTestsToolStripMenuItem
                    //issueDrivingLicenseFirstToolStripMenuItem

                    contextMenuStrip1.Items["editApplicationToolStripMenuItem"].Enabled = false;
                    contextMenuStrip1.Items["deleteApplicationToolStripMenuItem"].Enabled = false;
                    contextMenuStrip1.Items["cancelApplicationToolStripMenuItem"].Enabled = false;
                    contextMenuStrip1.Items["sechduleTestsToolStripMenuItem"].Enabled = false;
                    contextMenuStrip1.Items["issueDrivingLicenseFirstToolStripMenuItem"].Enabled = false;

                    contextMenuStrip1.Items["tToolStripMenuItem"].Enabled = true;
                }
                else
                {

                    //contextMenuStrip1.Items["editApplicationToolStripMenuItem"].Enabled = true;
                    //contextMenuStrip1.Items["deleteApplicationToolStripMenuItem"].Enabled = true;
                    //contextMenuStrip1.Items["cancelApplicationToolStripMenuItem"].Enabled = true;
                    //contextMenuStrip1.Items["sechduleTestsToolStripMenuItem"].Enabled = true;
                    //contextMenuStrip1.Items["issueDrivingLicenseFirstToolStripMenuItem"].Enabled = true;

                    contextMenuStrip1.Items["tToolStripMenuItem"].Enabled = false;

                }

                var position = DGVLocalApp.PointToClient(Cursor.Position);
                contextMenuStrip1.Show(DGVLocalApp, position);
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void scheduleVisionTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Test_Appoinments VisonTest = new Test_Appoinments((int)DGVLocalApp.CurrentRow.Cells[0].Value,(int)GlobalVariable.EnTestType.VisionTest);
            VisonTest.ShowDialog();
            _Load();
        }

        private void DGVLocalApp_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                var hit = DGVLocalApp.HitTest(e.X, e.Y);
                if (hit.RowIndex >= 0)
                {
                    // تحديد السطر الكامل
                    DGVLocalApp.ClearSelection();
                    DGVLocalApp.Rows[hit.RowIndex].Selected = true;

                    // تحديد الخلية حتى تقدر تعرف وين ضغطت
                    DGVLocalApp.CurrentCell = DGVLocalApp.Rows[hit.RowIndex].Cells[hit.ColumnIndex];
                }
            }
        }

        private void scheduleWrittenTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Test_Appoinments VisonTest = new Test_Appoinments((int)DGVLocalApp.CurrentRow.Cells[0].Value, (int)GlobalVariable.EnTestType.Written_TheoryTest);
            VisonTest.ShowDialog();
            _Load();
        }

        private void scheduleStreetTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Test_Appoinments VisonTest = new Test_Appoinments((int)DGVLocalApp.CurrentRow.Cells[0].Value, (int)GlobalVariable.EnTestType.Practical_StreetTest);
            VisonTest.ShowDialog();
            _Load();
        }

        private void issueDrivingLicenseFirstToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Issue_Driver_License_For_Ther_First_Time Issue = new Issue_Driver_License_For_Ther_First_Time((int)DGVLocalApp.CurrentRow.Cells[0].Value);
            Issue.ShowDialog();
            _Load();
        }

        private void tToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LicenseInfo LInfo = new LicenseInfo((int)DGVLocalApp.CurrentRow.Cells[0].Value);
            LInfo.ShowDialog();
        }

        private void showPersonLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LicenseHistory LHistory = new LicenseHistory((int)DGVLocalApp.CurrentRow.Cells[0].Value);
            LHistory.ShowDialog();
        }
    }
}
