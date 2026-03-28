using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;
using DVLD_DataAccessLayer;

namespace DVLD_BussinessLayer
{
    public class clsLocalDrivingLicenseAppsBussiness
    {
        private enum enMode { AddNew = 1, Update = 2 }

        enMode _Mode;
        public int LDLAPPID { set; get; }

        public int ApplicationID { set; get; }

        public int LicenseClassID { set; get; }


        public clsLocalDrivingLicenseAppsBussiness()
        {
            _Mode = enMode.AddNew;
            this.LDLAPPID = -1;
            this.ApplicationID = -1;
            this.LicenseClassID = -1;

        }

        public clsLocalDrivingLicenseAppsBussiness(int LDLAPPID,int ApplicationID,int LicenseClassID)
        {
            _Mode = enMode.Update;
            this.LDLAPPID = LDLAPPID;
            this.ApplicationID = ApplicationID;
            this.LicenseClassID=LicenseClassID;
        }
        
        public static DataTable GetAllLocalDrivingLicenseApplications()
        {
            return clsLocalDrivingLicenseAppsDataAccess.GetAllLocalDrivingLicenseApplications();
        }

        public static DataTable FilterByLDLAPPID(string LocalDrivingLicenseApplicationID)
        {
            return clsLocalDrivingLicenseAppsDataAccess.FilterByLDLAPPID(LocalDrivingLicenseApplicationID);
        }

        public static DataTable FilterByNationalNo(string NationalNo)
        {
            return clsLocalDrivingLicenseAppsDataAccess.FilterByNationalNo(NationalNo);
        }

        public static DataTable FilterByFullName(string FullName)
        {
            return clsLocalDrivingLicenseAppsDataAccess.FilterByFullName(FullName);
        }

        public static DataTable FilterByStatus(string Status)
        {
            return clsLocalDrivingLicenseAppsDataAccess.FilterByStatus(Status);
        }

        public static clsLocalDrivingLicenseAppsBussiness Find(ref int LDLAPPID,ref int ApplicationID, int ApplicantPersonID, int LicenseClassID, ref int ApplicationStatus)
        {
            
            if(clsLocalDrivingLicenseAppsDataAccess.IsFound(ref LDLAPPID, ref ApplicationID, ApplicantPersonID, LicenseClassID, ref ApplicationStatus))
            {
                return new clsLocalDrivingLicenseAppsBussiness(LDLAPPID, ApplicationID, LicenseClassID);
            }

            return null;
        }

        public static clsLocalDrivingLicenseAppsBussiness Find(int LDLAPPID)
        {
            int ApplicationID = 0;
            int LicenseClassID = 0;

            if (clsLocalDrivingLicenseAppsDataAccess.IsFound( LDLAPPID, ref ApplicationID, ref LicenseClassID))
            {
                return new clsLocalDrivingLicenseAppsBussiness(LDLAPPID, ApplicationID, LicenseClassID);
            }

            return null;
        }

        public static clsLocalDrivingLicenseAppsBussiness FindByAppID(int ApplicationID)
        {
            int LDLAPPID = 0;
            int LicenseClassID = 0;

            if (clsLocalDrivingLicenseAppsDataAccess.IsFoundByApplicationID( ref LDLAPPID,  ApplicationID, ref LicenseClassID))
            {
                return new clsLocalDrivingLicenseAppsBussiness(LDLAPPID, ApplicationID, LicenseClassID);
            }

            return null;
        }

        private bool _AddNewLocalDrivingLicense()
        {
            this.LDLAPPID = clsLocalDrivingLicenseAppsDataAccess.AddNewLocalDrivingLicense(this.ApplicationID, this.LicenseClassID);

            return (this.LDLAPPID != -1);
        }

        public bool Save()
        {
            switch(_Mode)
            {
                case enMode.AddNew:
                    {
                        if(_AddNewLocalDrivingLicense())
                        {
                            _Mode = enMode.Update;
                            return true;
                        }
                        else
                        {
                            return false;
                        }
                    }
            }

            return false;
        }
    }
}
