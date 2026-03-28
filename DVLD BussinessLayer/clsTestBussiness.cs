using DVLD_DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_BussinessLayer
{
    public class clsTestBussiness
    {
        public int TestID { set; get; }

        public int TestAppointmentID { set; get;}

        public bool TestResult { set; get; }

        public string Notes { set; get; }

        public int CreatedByUserID { set; get; }


        public clsTestBussiness()
        {
            this.TestID = -1;
            this.TestAppointmentID = -1;
            this.TestResult = false;
            this.Notes = "";
            this.CreatedByUserID = -1;
        }

        public clsTestBussiness(int TestID,int TestAppointmentID,bool TestResult,string Notes,int CreatedByUserID)
        {
            this.TestID = TestID;
            this.TestAppointmentID = TestAppointmentID;
            this.TestResult = TestResult;
            this.Notes = Notes;
            this.CreatedByUserID = CreatedByUserID;
        }

        private bool _AddNewTest()
        {
            this.TestID = clsTestDataAccess.AddNewTest(this.TestAppointmentID, this.TestResult, this.Notes, this.CreatedByUserID);
            return (this.TestID != -1);
        }

        public bool Save()
        {
            return _AddNewTest();
        }

        public static int GetNumberOfPassedTest(int LDLAPPID,int TestResult)
        {
            return clsTestDataAccess.GetNumberOfPassedTestByLDLAPPID(LDLAPPID, TestResult);
        }

    }
}
