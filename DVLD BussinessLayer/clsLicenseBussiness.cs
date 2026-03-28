using DVLD_DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_BussinessLayer
{
    public class clsLicenseBussiness
    {

        enum enMode { AddNew=1,Update=2};
        enMode _mode;
        public int LicenseID { set; get; }

        public int ApplicationID { set; get; }

        public int DriverID { set; get; }

        public int LicenseClass { set; get; }

        public DateTime IssueDate { set; get; }

        public DateTime ExpirationDate { set; get; }

        public string Notes { set; get; }

        public decimal PaidFees { set; get; }

        public bool IsActive { set; get; }

        public byte IssueReason { set; get; }

        public int CreatedByUserID { set; get; }

        

        public clsLicenseBussiness()
        {
            _mode = enMode.AddNew;
            this.LicenseID = -1;
            this.ApplicationID = -1;
            this.DriverID = -1;
            this.LicenseClass = -1;
            this.IssueDate = DateTime.Now;
            this.ExpirationDate = DateTime.Now;
            this.Notes = "";
            this.PaidFees = 0;
            this.IsActive = false;
            this.IssueReason = 0;
            this.CreatedByUserID = -1;
        }

        public clsLicenseBussiness(int LicenseID,int ApplicationID,int DriverID,int LicenseClass,DateTime IssueDate,DateTime ExpirationDate,string Notes,decimal PaidFees,bool IsActive,byte IssueReason,int CreatedByUserID)
        {
            _mode = enMode.Update;
            this.LicenseID = LicenseID;
            this.ApplicationID = ApplicationID;
            this.DriverID = DriverID;
            this.LicenseClass = LicenseClass;
            this.IssueDate = IssueDate;
            this.ExpirationDate = ExpirationDate;
            this.Notes = Notes;
            this.PaidFees = PaidFees;
            this.IsActive = IsActive;
            this.IssueReason = IssueReason;
            this.CreatedByUserID = CreatedByUserID;
        }

        public static clsLicenseBussiness Find(int LicenseID)
        {
            int ApplicationID = 0, DriverID = 0, LicenseClass = 0;
            DateTime IssueDate = DateTime.Now, ExpirationDate = DateTime.Now;
            string Notes = "";
            decimal PaidFees = 0;
            bool IsActive = false;
            byte IssueReason = 0;
            int CreatedByUserID = 0;
            if(clsLicensesDataAccess.GetLicenseInfoByLicenseID(LicenseID,ref ApplicationID,ref DriverID,ref LicenseClass,ref IssueDate,ref ExpirationDate,ref Notes,ref PaidFees,ref IsActive,ref IssueReason,ref CreatedByUserID))
            {
                return new clsLicenseBussiness(LicenseID, ApplicationID, DriverID, LicenseClass, IssueDate, ExpirationDate, Notes, PaidFees, IsActive, IssueReason, CreatedByUserID);
            }
            return null;

        }

        public static clsLicenseBussiness FindByApplicationID(int ApplicationID)
        {
            int LicenseID = 0, DriverID = 0, LicenseClass = 0;
            DateTime IssueDate = DateTime.Now, ExpirationDate = DateTime.Now;
            string Notes = "";
            decimal PaidFees = 0;
            bool IsActive = false;
            byte IssueReason = 0;
            int CreatedByUserID = 0;
            if (clsLicensesDataAccess.GetLicenseInfoByApplicationID(ref LicenseID,ApplicationID, ref DriverID, ref LicenseClass, ref IssueDate, ref ExpirationDate, ref Notes, ref PaidFees, ref IsActive, ref IssueReason, ref CreatedByUserID))
            {
                return new clsLicenseBussiness(LicenseID, ApplicationID, DriverID, LicenseClass, IssueDate, ExpirationDate, Notes, PaidFees, IsActive, IssueReason, CreatedByUserID);
            }
            return null;
        }

        private bool _AddNewLicense()
        {
            this.LicenseID = clsLicensesDataAccess.AddNewLicense(this.ApplicationID, this.DriverID, this.LicenseClass, this.IssueDate, this.ExpirationDate, this.Notes, this.PaidFees, this.IsActive, this.IssueReason, this.CreatedByUserID);
            return (this.LicenseID != -1);
        }

        private bool _UpdateLicense()
        {
            return clsLicensesDataAccess.UpdateLicense(this.IsActive, this.LicenseID);
        }

        public bool Save()
        {
            switch(this._mode)
            {
                case enMode.AddNew:
                    {
                        if(_AddNewLicense())
                        {
                            _mode = enMode.Update;
                            return true;
                        }
                        else
                        {
                            return false;
                        }
                    }
                case enMode.Update:
                    {
                        return _UpdateLicense();
                    }
            }

            return false;

        }

        public static DataTable GetAllLocalDrivingLicenseByDriverID(int DriverID)
        {
            return clsLicensesDataAccess.GetAllLocalDrivingLicenseByDriverID(DriverID);
        }
    }
}
