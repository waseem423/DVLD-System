using DVLD_DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_BussinessLayer
{
    public class clsTestAppointmentsBussiness
    {

        enum enMode { AddNew = 1, Update = 2 }

        enMode _Mode;

        public int ID { set; get; }

        public int TestTypeID { set; get; }

        public int LDLAPPID { set; get; }

        public DateTime AppointmentsDate { set; get; }

        public decimal PaidFees { set; get; }

        public int CreatedByUserID { set; get; }

        public bool IsLocked { set; get; }

        public int RetakeTestApplicationID { set; get; }

        public clsTestAppointmentsBussiness()
        {
            _Mode = enMode.AddNew;

            this.ID = -1;
            this.TestTypeID = -1;
            this.LDLAPPID = -1;
            this.AppointmentsDate = DateTime.Now;
            this.PaidFees = 0;
            this.CreatedByUserID = -1;
            this.IsLocked = false;

            this.RetakeTestApplicationID = -1;
        }

        public clsTestAppointmentsBussiness(int ID, int TestTypeID, int LDLAPPID, DateTime AppointmentsDate, decimal PaidFees, int CreatedByUserID, bool IsLocked,int RetakeTestApplicationID)
        {
            _Mode = enMode.Update;

            this.ID = ID;
            this.TestTypeID = TestTypeID;
            this.LDLAPPID = LDLAPPID;
            this.AppointmentsDate = AppointmentsDate;
            this.PaidFees = PaidFees;
            this.CreatedByUserID = CreatedByUserID;
            this.IsLocked = IsLocked;
            this.RetakeTestApplicationID = RetakeTestApplicationID;
        }

        public static clsTestAppointmentsBussiness Find(int ID)
        {
            int TestTypeID = 0, LDLAPPID = 0;

            DateTime AppointmentDate = DateTime.Now;

            decimal PaidFees = 0;
            int CreateByUserID = 0;
            bool IsLocked = false;
            int RetakeTestApplicationID = 0;

            if(clsTestAppointmentsDataAccess.GetTestAppointmentInfo(ID,ref TestTypeID,ref LDLAPPID,ref AppointmentDate,ref PaidFees,ref CreateByUserID,ref IsLocked,ref RetakeTestApplicationID))
            {
                return new clsTestAppointmentsBussiness(ID, TestTypeID, LDLAPPID, AppointmentDate, PaidFees, CreateByUserID, IsLocked,RetakeTestApplicationID);
            }

            return null;
        }

        public static DataTable GetAllTestAppointmentsByLocalDrivingLicenseAppID(int LocalDrivingLicenseAppID,int TestTypeID)
        {
            return clsTestAppointmentsDataAccess.GetAllTestAppointmentByLocalDrivingLicenseAppIDandTestTypeID(LocalDrivingLicenseAppID, TestTypeID);
        }

        private bool _AddNewTestAppointment()
        {
            this.ID = clsTestAppointmentsDataAccess.AddNewTestAppointments(this.TestTypeID, this.LDLAPPID, this.AppointmentsDate, this.PaidFees, this.CreatedByUserID, this.IsLocked,this.RetakeTestApplicationID);

            return (this.ID != -1);
        }

        private bool _UpdateTestAppointment()
        {
            return clsTestAppointmentsDataAccess.UpdateTestAppointment(this.ID, this.AppointmentsDate, this.IsLocked);
        }

        public bool Save()
        {
            switch(this._Mode)
            {
                case enMode.AddNew:
                    {
                        if(this._AddNewTestAppointment())
                        {
                            this._Mode = enMode.Update;
                            return true;
                        }
                        else
                        {
                            return false;
                        }
                    }
                case enMode.Update:
                    {
                        return this._UpdateTestAppointment();
                    }
            }
            return false;
        }

        public static bool FirstConditionBeforeAddNewTestAppointment(int LDLAPPID,int TestTypeID,ref bool Result)
        {
            return clsTestAppointmentsDataAccess.FirstConditionBeforeAddNewTestAppointment(LDLAPPID, TestTypeID, ref Result);
        }

        public static bool SecondConditionBeforeAddNewTestAppointment(int LDLAPPID, int TestTypeID, ref bool IsLocked)
        {
            return clsTestAppointmentsDataAccess.SecondConditionBeforeAddNewTestAppointment(LDLAPPID, TestTypeID, ref IsLocked);
        }

        public static int GetNumberOfTrailByLDLAPPIDandTestTypeandIsLocked(int LDLAppID,int TestTypeID,byte IsLocked)
        {
            return clsTestAppointmentsDataAccess.GetNumberOFTrail(LDLAppID, TestTypeID, IsLocked);
        }
    }
}
