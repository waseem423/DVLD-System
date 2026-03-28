using DVLD_DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_BussinessLayer
{
    public class clsApplicationsBussiness
    {

        enum enMode { AddNew=1,Update=2};

        enMode _Mode;

        public int ApplicationID { set; get; }

        public int ApplicantPersonID { set; get; }

        public DateTime ApplicationDate { set; get; }

        public int ApplicationTypeID { set; get; }

        public int ApplicationStatus { set; get; }

        public DateTime LastStatusDate { set; get; }

        public decimal PaidFees { set; get; }

        public int CreatedUserID { set; get; }


        public clsApplicationsBussiness()
        {
            _Mode = enMode.AddNew;
            this.ApplicationID = -1;
            this.ApplicantPersonID = -1;
            this.ApplicationDate = DateTime.Now;
            this.ApplicationTypeID = -1;
            this.ApplicationStatus = -1;
            this.LastStatusDate = DateTime.Now;
            this.PaidFees = -1;
            this.CreatedUserID = -1;
        }

        public clsApplicationsBussiness(int ApplicationID,int ApplicantPersonID,DateTime ApplicationDate,int ApplicationTypeID,int ApplicationStatus,DateTime LastStatusDate,decimal PaidFees,int CreatedUserID)
        {
            _Mode = enMode.Update;
            this.ApplicationID = ApplicationID;
            this.ApplicantPersonID = ApplicantPersonID;
            this.ApplicationDate = ApplicationDate;
            this.ApplicationTypeID = ApplicationTypeID;
            this.ApplicationStatus = ApplicationStatus;
            this.LastStatusDate = LastStatusDate;
            this.PaidFees = PaidFees;
            this.CreatedUserID = CreatedUserID;
        }

        public static clsApplicationsBussiness Find(int ApplicationID)
        {
            int ApplicantPersonID = 0;
            DateTime ApplicationDate = DateTime.Now;
            int ApplicationTypeID = 0;
            int ApplicationStatus = 0;
            DateTime LastStatusDate = DateTime.Now;
            decimal PaidFees = 0;
            int CreatedUserID = 0;

            if(clsApplicationsDataAccess.GetApplicationInfoByID(ApplicationID,ref ApplicantPersonID,ref ApplicationDate,ref ApplicationTypeID,ref ApplicationStatus,ref LastStatusDate,ref PaidFees,ref CreatedUserID))
            {
                return new clsApplicationsBussiness(ApplicationID, ApplicantPersonID, ApplicationDate, ApplicationTypeID, ApplicationStatus, LastStatusDate, PaidFees, CreatedUserID);
            }

            return null;
        }

        private bool _AddNewApplication()
        {
            this.ApplicationID = clsApplicationsDataAccess.AddNewApplication(this.ApplicantPersonID, this.ApplicationDate, this.ApplicationTypeID, this.ApplicationStatus, this.LastStatusDate, this.PaidFees, this.CreatedUserID);
            return (this.ApplicationID != -1);
        }

        private bool _UpdateApplication()
        {
            return clsApplicationsDataAccess.UpdateApplication(this.ApplicationID, this.ApplicantPersonID, this.ApplicationDate, this.ApplicationTypeID, this.ApplicationStatus, this.LastStatusDate, this.PaidFees, this.CreatedUserID);
        }

        public bool Save()
        {
            switch(_Mode)
            {
                case enMode.AddNew:
                    {
                        if(_AddNewApplication())
                        {
                            _Mode = enMode.Update;
                            return true;
                        }
                        else
                        {
                            return false;
                        }
                    }

                case enMode.Update:
                    {
                        return _UpdateApplication();
                    }
            }

            return false;
        }

    }
}
