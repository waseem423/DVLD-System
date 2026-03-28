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
    public partial class ScheduleTest : Form
    {

        public enum enMode { AddNew=1,Update=2};

        enMode _Mode;

        int _TestAppointmentID;
        int _Trail;
        clsApplicationsBussiness _Application;

        public ScheduleTest(int TestAppointmentID)
        {
            InitializeComponent();
            _TestAppointmentID = TestAppointmentID;
            
            if (_TestAppointmentID == -1)
            {
                _Mode = enMode.AddNew;
            }
            else
            {
                _Mode = enMode.Update;
            }

            if(GlobalVariable._TestTypes.TestID==(int)GlobalVariable.EnTestType.VisionTest)
            {
                pictureBoxMode.Image = Resources.Vision_512;
                ctrlSchedulTest1.Title = "Vision Test";// here Will Be Write Titile;
            }
            else if(GlobalVariable._TestTypes.TestID==(int)GlobalVariable.EnTestType.Written_TheoryTest)
            {
                pictureBoxMode.Image = Resources.Written_Test_512;
                ctrlSchedulTest1.Title = "Written Test";// here Will Be Write Titile;
            }
            else
            {
                pictureBoxMode.Image = Resources.driving_test_512;
                ctrlSchedulTest1.Title = "Street Test";// here Will Be Write Titile;

            }

            _Trail = clsTestAppointmentsBussiness.GetNumberOfTrailByLDLAPPIDandTestTypeandIsLocked(GlobalVariable._LocalDrivingLicense.LDLAPPID, GlobalVariable._TestTypes.TestID, 1);
            ctrlRetakeApplicationInfo1.Enabled = false;
            ctrlSchedulTest1.TestIDVisible = false;
            ctrlSchedulTest1.DateVisible = false;
        }

        private void _FillDataApplication()
        {
            _Application.ApplicantPersonID = GlobalVariable._Person.PersonID;
            _Application.ApplicationDate = DateTime.Now;
            _Application.ApplicationTypeID = GlobalVariable._ApplicationType.ApplicationTypeID;
            _Application.ApplicationStatus = (int)GlobalVariable.EnStatus.New;
            _Application.LastStatusDate = DateTime.Now;
            _Application.PaidFees = GlobalVariable._ApplicationType.Fees;
            _Application.CreatedUserID = GlobalVariable._CurrentUser.UserID;
        }

        private void _FillData()
        {
            ctrlSchedulTest1.DLAppID = GlobalVariable._LocalDrivingLicense.LDLAPPID.ToString();
            ctrlSchedulTest1.DClass = GlobalVariable._LicenseClass.ClassName;
           
            ctrlSchedulTest1.DriverName = GlobalVariable._Person.FirstName + " " + GlobalVariable._Person.SecondName + " " +
                GlobalVariable._Person.ThirdName + " " + GlobalVariable._Person.LastName;

            ctrlSchedulTest1.Trail = _Trail.ToString();

            ctrlSchedulTest1.Fees = GlobalVariable._TestTypes.Fees.ToString();

            if(_Mode==enMode.AddNew)
            {
                if(_Trail>0)
                {
                    ctrlRetakeApplicationInfo1.Enabled = true;
                    ctrlSchedulTest1.Mode = "Schedule Retake Test";

                    GlobalVariable._ApplicationType = clsManageApplictionTypeBussiness.Find((int)GlobalVariable.EnApplicationsType.RetakeTest);
                    _Application = new clsApplicationsBussiness();
                    _FillDataApplication();
                    ctrlRetakeApplicationInfo1.RAppFees = _Application.PaidFees.ToString();
                    ctrlRetakeApplicationInfo1.TotalFees = (GlobalVariable._TestTypes.Fees + GlobalVariable._ApplicationType.Fees).ToString();
                }
                else
                {
                    ctrlRetakeApplicationInfo1.TotalFees = (GlobalVariable._TestTypes.Fees).ToString();
                }

                GlobalVariable._TestAppointment = new clsTestAppointmentsBussiness();
                
            }
            else
            {
                GlobalVariable._TestAppointment = clsTestAppointmentsBussiness.Find(_TestAppointmentID);
                ctrlSchedulTest1.AppointmentDate = GlobalVariable._TestAppointment.AppointmentsDate;
                if(GlobalVariable._TestAppointment.RetakeTestApplicationID!=0)
                {
                    ctrlRetakeApplicationInfo1.Enabled = true;

                    _Application = clsApplicationsBussiness.Find(GlobalVariable._TestAppointment.RetakeTestApplicationID);
                    ctrlRetakeApplicationInfo1.RAppFees = _Application.PaidFees.ToString();
                    ctrlRetakeApplicationInfo1.RTestAppID = _Application.ApplicationID.ToString();
                    ctrlRetakeApplicationInfo1.TotalFees = (GlobalVariable._TestTypes.Fees + _Application.PaidFees).ToString();
                }
                else
                {
                    ctrlRetakeApplicationInfo1.TotalFees = GlobalVariable._TestTypes.Fees.ToString();
                }

                if(GlobalVariable._TestAppointment.IsLocked==true)
                {
                    ctrlSchedulTest1.AppointmentDateEnabled = false;
                    btnSave.Enabled = false;
                    ctrlSchedulTest1.Statementlocked = true;
                }
            }

        }

        private void _FillTestAppointmentInfo()
        {
            GlobalVariable._TestAppointment.TestTypeID = GlobalVariable._TestTypes.TestID;
            GlobalVariable._TestAppointment.LDLAPPID = GlobalVariable._LocalDrivingLicense.LDLAPPID;
            GlobalVariable._TestAppointment.AppointmentsDate = ctrlSchedulTest1.AppointmentDate;
            GlobalVariable._TestAppointment.PaidFees = GlobalVariable._TestTypes.Fees;
            GlobalVariable._TestAppointment.CreatedByUserID = GlobalVariable._CurrentUser.UserID;
            GlobalVariable._TestAppointment.IsLocked = false;
            if(_Application!=null)
            {
                GlobalVariable._TestAppointment.RetakeTestApplicationID = _Application.ApplicationID;
            }
            else
            {
                GlobalVariable._TestAppointment.RetakeTestApplicationID = 0;

            }
        }

        private void _Load()
        {
            _FillData();
        }

      

        private void ScheduleTest_Load(object sender, EventArgs e)
        {
            _Load();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_Mode == enMode.AddNew)
            {
                if (_Trail > 0)
                {
                    if (_Application.Save())
                    {
                        _FillTestAppointmentInfo();
                        if (GlobalVariable._TestAppointment.Save())
                        {
                            MessageBox.Show("Data Saved Successfully.", "Successfull", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ctrlRetakeApplicationInfo1.RTestAppID = _Application.ApplicationID.ToString();
                            btnSave.Enabled = false;
                        }
                        else
                        {
                            MessageBox.Show("TestAppointment Saved Faild.", "Faild", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                        }
                    }
                    else
                    {
                        MessageBox.Show("Application Saved Faild.", "Faild", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    }
                }
                else
                {
                    _FillTestAppointmentInfo();
                    if (GlobalVariable._TestAppointment.Save())
                    {
                        btnSave.Enabled = false;
                        MessageBox.Show("Data Saved Successfully.", "Successfull", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("TestAppointment Saved Faild.", "Faild", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                    }
                }
            }
            else
            {
                _FillTestAppointmentInfo();
                if (GlobalVariable._TestAppointment.Save())
                {
                    btnSave.Enabled = false;
                    MessageBox.Show("Data Saved Successfully.", "Successfull", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("TestAppointment Saved Faild.", "Faild", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            
            this.Close();
        }
    }
}
