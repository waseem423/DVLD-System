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
    public partial class TakeTest : Form
    {
        int _TestAppointmentID;

        private enum enMode { VisionTest=1,WrittenTest=2,streetTest=3 }
        enMode _Mode;

        public TakeTest(int TestAppointmentID,int NumberOfTest)
        {
            InitializeComponent();
            _TestAppointmentID = TestAppointmentID;

            if(NumberOfTest==(int)GlobalVariable.EnTestType.VisionTest)
            {
                _Mode = enMode.VisionTest;
                pictureBoxMode.Image = Resources.Vision_512;
                ctrlSchedulTest1.Title = "Vision Test";
            }
            else if(NumberOfTest == (int)GlobalVariable.EnTestType.Written_TheoryTest)
            {
                _Mode = enMode.WrittenTest;
                pictureBoxMode.Image = Resources.Written_Test_512;
                ctrlSchedulTest1.Title = "Written Test";
            }
            else
            {
                _Mode = enMode.streetTest;
                pictureBoxMode.Image = Resources.driving_test_512;
                ctrlSchedulTest1.Title = "Street Test";
            }
        }

        private void _FillTestAppointmentObject()
        {
            GlobalVariable._TestAppointment = clsTestAppointmentsBussiness.Find(_TestAppointmentID);

            if(GlobalVariable._TestAppointment!=null)
            {
                ctrlSchedulTest1.Fees = GlobalVariable._TestAppointment.PaidFees.ToString();
            }
        }

        private void _Load()
        {
            _FillTestAppointmentObject();
            ctrlSchedulTest1.TestIDVisible = true;

            ctrlSchedulTest1.DLAppID = GlobalVariable._LocalDrivingLicense.LDLAPPID.ToString();
            ctrlSchedulTest1.DClass = GlobalVariable._LicenseClass.ClassName;
            ctrlSchedulTest1.DriverName = GlobalVariable._Person.FirstName + " " + GlobalVariable._Person.SecondName + " " +
                GlobalVariable._Person.ThirdName + " " + GlobalVariable._Person.LastName;

            ctrlSchedulTest1.Trail = clsTestAppointmentsBussiness.GetNumberOfTrailByLDLAPPIDandTestTypeandIsLocked(GlobalVariable._LocalDrivingLicense.LDLAPPID, GlobalVariable._TestTypes.TestID, 1).ToString();

            ctrlSchedulTest1.AppointmentDateVisible = false;
            ctrlSchedulTest1.DateVisible = true;
            ctrlSchedulTest1.Date = DateTime.Today.ToShortDateString();

        }


        private void TakeTest_Load(object sender, EventArgs e)
        {

            _Load();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            GlobalVariable._Test = null;
            this.Close();
        }

        private void _FillTestObject()
        {
            GlobalVariable._Test = new clsTestBussiness();

            GlobalVariable._Test.TestAppointmentID = GlobalVariable._TestAppointment.ID;

            if(rbPass.Checked)
            {
                GlobalVariable._Test.TestResult = true;
            }
            else
            {
                GlobalVariable._Test.TestResult = false;
            }

            GlobalVariable._Test.Notes = textBoxNotes.Text;

            GlobalVariable._Test.CreatedByUserID = GlobalVariable._CurrentUser.UserID;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            _FillTestObject();
            if(GlobalVariable._Test.Save())
            {
                GlobalVariable._TestAppointment.IsLocked = true;
                if(GlobalVariable._TestAppointment.Save())
                {
                    btnSave.Enabled = false;
                    MessageBox.Show("Data Saved Successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ctrlSchedulTest1.TestID = GlobalVariable._Test.TestID.ToString();

                }
                else
                {
                    MessageBox.Show("Data Saved Faild TestAppointment Save.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                }
            }
            else
            {
                MessageBox.Show("Data Saved Faild Test Save.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        
    }
}
