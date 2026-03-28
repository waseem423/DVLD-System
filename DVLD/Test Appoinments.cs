using DVLD.Properties;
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
    public partial class Test_Appoinments : Form
    {

        int _LDLAppID;

        enum enModeTest { VisionTest=1,WrittenTest=2,StreetTest=3}

        enModeTest _ModeTest;
        
        public Test_Appoinments(int LDLAppID, int NumberOfTest)
        {
            InitializeComponent();
            _LDLAppID = LDLAppID;

            if (NumberOfTest == (int)enModeTest.VisionTest)
            {
                _ModeTest = enModeTest.VisionTest;
                lblMode.Text = "Vision Test Appointment";
                pictureBoxMode.Image = Resources.Vision_512;
                GlobalVariable._TestTypes = clsManageTestTypeBussiness.Find((int)GlobalVariable.EnTestType.VisionTest);
            }
            else if(NumberOfTest==(int)enModeTest.WrittenTest)
            {
                _ModeTest = enModeTest.WrittenTest;
                lblMode.Text = "Written Test Appointment";
                pictureBoxMode.Image = Resources.Written_Test_512;
                GlobalVariable._TestTypes = clsManageTestTypeBussiness.Find((int)GlobalVariable.EnTestType.Written_TheoryTest);
            }
            else
            {
                _ModeTest = enModeTest.StreetTest;
                lblMode.Text = "Street Test Appointment";
                pictureBoxMode.Image = Resources.driving_test_512;
                GlobalVariable._TestTypes = clsManageTestTypeBussiness.Find((int)GlobalVariable.EnTestType.Practical_StreetTest);

            }
        }

        private void _FillLocalDrivingLicenseObject(int LDLAppID)
        {
            GlobalVariable._LocalDrivingLicense = clsLocalDrivingLicenseAppsBussiness.Find(_LDLAppID);
        }

        private void _FillLicenseClassObject(int ClassID)
        {
            GlobalVariable._LicenseClass = clsLicenseClassesBussiness.Find(ClassID);
        }

        private void _FillApplicationObject(int ApplicationID)
        {
            GlobalVariable._Application = clsApplicationsBussiness.Find(ApplicationID);
        }

        private void _FillApplicationTypeObject(int ApplicationTypeID)
        {
            GlobalVariable._ApplicationType = clsManageApplictionTypeBussiness.Find(ApplicationTypeID);
        }

        private void _FillPersonObject(int PersonID)
        {
            GlobalVariable._Person = clsPeopleBussiness.Find(PersonID);
        }

        private void _FillUserObject(int UserID)
        {
            GlobalVariable._User = clsUsersBussiness.FindUsersByUserID(UserID);
        }

        private void _FillDrivingLicenseApplicationInfo()
        {
            ctrlDeivingLicenseApplicationInfo1.DLAppID = GlobalVariable._LocalDrivingLicense.LDLAPPID.ToString();
            ctrlDeivingLicenseApplicationInfo1.ClassName = GlobalVariable._LicenseClass.ClassName.ToString();

            //Here I Will Write Code Of Number Of Passed Test;

            ctrlDeivingLicenseApplicationInfo1.PassedTest = clsTestBussiness.GetNumberOfPassedTest(_LDLAppID, (int)GlobalVariable.enTestResult.Success).ToString() +
            "/" + clsManageTestTypeBussiness.GetNumberOfTestTypes().ToString();
        }

        private void _FillApplicationBasicInfo()
        {
            ctrlAppBasicInfo1.ID = GlobalVariable._Application.ApplicationID.ToString();
            switch (GlobalVariable._Application.ApplicationStatus)
            {
                case (int)GlobalVariable.EnStatus.New:
                    {
                        ctrlAppBasicInfo1.Status = GlobalVariable.EnStatus.New.ToString();
                        break;
                    }

                case (int)GlobalVariable.EnStatus.Cancelled:
                    {
                        ctrlAppBasicInfo1.Status = GlobalVariable.EnStatus.Cancelled.ToString();
                        break;
                    }

                case (int)GlobalVariable.EnStatus.Completed:
                    {
                        ctrlAppBasicInfo1.Status = GlobalVariable.EnStatus.Completed.ToString();
                        break;
                    }
            }

            ctrlAppBasicInfo1.Fees = GlobalVariable._ApplicationType.Fees.ToString();
            ctrlAppBasicInfo1.Type = GlobalVariable._ApplicationType.Title.ToString();
            ctrlAppBasicInfo1.Applicant = GlobalVariable._Person.FirstName + " " +
                GlobalVariable._Person.SecondName + " " +
                GlobalVariable._Person.ThirdName + " " +
                GlobalVariable._Person.LastName;

            ctrlAppBasicInfo1.Date = GlobalVariable._Application.ApplicationDate.ToShortDateString();
            ctrlAppBasicInfo1.StatusDate = GlobalVariable._Application.LastStatusDate.ToShortDateString();

            ctrlAppBasicInfo1.CreatedByUser = GlobalVariable._User.Username;


        }

        private void _FillAppointment()
        {
            
                DGVAppoinments.DataSource = clsTestAppointmentsBussiness.GetAllTestAppointmentsByLocalDrivingLicenseAppID(GlobalVariable._LocalDrivingLicense.LDLAPPID, GlobalVariable._TestTypes.TestID);
                lblRecord.Text = DGVAppoinments.Rows.Count.ToString();

        }

        private void _Load()
        {
            _FillLocalDrivingLicenseObject(_LDLAppID);
            _FillLicenseClassObject(GlobalVariable._LocalDrivingLicense.LicenseClassID);
            _FillApplicationObject(GlobalVariable._LocalDrivingLicense.ApplicationID);
            _FillApplicationTypeObject(GlobalVariable._Application.ApplicationTypeID);
            _FillPersonObject(GlobalVariable._Application.ApplicantPersonID);
            _FillUserObject(GlobalVariable._Application.CreatedUserID);


            _FillDrivingLicenseApplicationInfo();
            _FillApplicationBasicInfo();
            _FillAppointment();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            GlobalVariable._LocalDrivingLicense = null;
            GlobalVariable._LicenseClass = null;
            GlobalVariable._Application = null;
            GlobalVariable._ApplicationType = null;
            GlobalVariable._Person = null;
            GlobalVariable._User = null;
            GlobalVariable._TestTypes = null;
            GlobalVariable._TestAppointment = null;
          

            this.Close();
        }

        private void Vision_Test_Appoinments_Load(object sender, EventArgs e)
        {
            _Load();
        }

        private void btnAddNewAppoinment_Click(object sender, EventArgs e)
        {
            
                bool Result = false;
                bool IsLocked = false;

                if (clsTestAppointmentsBussiness.FirstConditionBeforeAddNewTestAppointment(GlobalVariable._LocalDrivingLicense.LDLAPPID, GlobalVariable._TestTypes.TestID, ref Result) && Result == true)
                {
                    MessageBox.Show("This Person already passed this test before,you can only retake falid test.", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
                else if (clsTestAppointmentsBussiness.SecondConditionBeforeAddNewTestAppointment(GlobalVariable._LocalDrivingLicense.LDLAPPID, GlobalVariable._TestTypes.TestID, ref IsLocked) && IsLocked == false)
                {
                    MessageBox.Show("Person already have an active appointment for this test,you cannot add new appointment.", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error); ;

                }
                else
                {

                    ScheduleTest Test = new ScheduleTest(-1);
                    Test.ShowDialog();
                    _FillAppointment();
                }
            }

        

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ScheduleTest Test = new ScheduleTest((int)DGVAppoinments.CurrentRow.Cells[0].Value);
            Test.ShowDialog();
            _FillAppointment();
        }

        private void takeTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TakeTest Test = new TakeTest((int)DGVAppoinments.CurrentRow.Cells[0].Value, GlobalVariable._TestTypes.TestID);
            Test.ShowDialog();
            _FillAppointment();
            ctrlDeivingLicenseApplicationInfo1.PassedTest = clsTestBussiness.GetNumberOfPassedTest(_LDLAppID, (int)GlobalVariable.enTestResult.Success).ToString() +
            "/" + clsManageTestTypeBussiness.GetNumberOfTestTypes().ToString();
        }

        private void DGVAppoinments_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
            {
                // حدد السطر الحالي
                DGVAppoinments.ClearSelection();
                DGVAppoinments.Rows[e.RowIndex].Selected = true;


                bool testValue = (bool)DGVAppoinments.Rows[e.RowIndex].Cells["IsLocked"].Value;

                if (testValue == true)
                {
                    takeTestToolStripMenuItem.Enabled = false;
                }
                else
                {
                    takeTestToolStripMenuItem.Enabled = true;

                }


                var position = DGVAppoinments.PointToClient(Cursor.Position);
                contextMenuStrip1.Show(DGVAppoinments, position);
            }
        }
    }
}
