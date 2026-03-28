using DVLD_DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_BussinessLayer
{
    public class clsDetainedLicensesBussiness
    {
        private enum enMode { AddNew=0,Update=1};

        enMode _Mode;

        public int DetainID { set; get; }

        public int LicenseID { set; get; }

        public DateTime DetainDate { set; get; }

        public decimal FineFees { set; get; }

        public int CreatedByUSerID { set; get; }

        public bool IsReleased { set; get; }

        public Nullable<DateTime>  ReleaseDate { set; get; }

        public int ReleasedByUserID { set; get; }

        public int ReleaseApplicationID { set; get; }


        public clsDetainedLicensesBussiness()
        {
            _Mode = enMode.AddNew;

            this.DetainID = -1;
            this.LicenseID = -1;
            this.DetainDate = DateTime.Now;
            this.FineFees = 0;
            this.CreatedByUSerID = -1;
            this.IsReleased = false;
            this.ReleaseDate = DateTime.Now;
            this.ReleasedByUserID = -1;
            this.ReleaseApplicationID = -1;
        }

        public clsDetainedLicensesBussiness(int DetainID,int LicenseID,DateTime DetainDate,decimal FineFees,int CreatedByUserID,bool IsReleased,Nullable <DateTime> ReleaseDate,int ReleasedByUserID,int ReleaseApplicationID)
        {
            _Mode = enMode.Update;

            this.DetainID = DetainID;
            this.LicenseID = LicenseID;
            this.DetainDate = DetainDate;
            this.FineFees = FineFees;
            this.CreatedByUSerID = CreatedByUserID;
            this.IsReleased = IsReleased;
            this.ReleaseDate = ReleaseDate;
            this.ReleasedByUserID = ReleasedByUserID;
            this.ReleaseApplicationID = ReleaseApplicationID;
        }

        public static clsDetainedLicensesBussiness FindByLicneseID(int LicenseID,bool IsReleased)
        {
            int DetainID = 0;
            DateTime DetainDate = DateTime.Now;
            decimal FineFees = 0;
            int CreatedByUserID = 0;
            Nullable<DateTime> ReleaseDate = DateTime.Now;
            int ReleasedByUserID = 0;
            int ReleaseApplicationID = 0;

            if(clsDetatinedLicneseDataAccess.GetInfoDetainedLicenseByLicenseID(ref  DetainID,  LicenseID,ref  DetainDate,ref FineFees, ref CreatedByUserID,  IsReleased, ref ReleaseDate, ref ReleasedByUserID, ref ReleaseApplicationID))
            {
                return new clsDetainedLicensesBussiness(DetainID, LicenseID, DetainDate, FineFees, CreatedByUserID, IsReleased, ReleaseDate, ReleasedByUserID, ReleaseApplicationID);
            }
            return null;
        }

        private bool _AddNewDetainLicnese()
        {
            this.DetainID = clsDetatinedLicneseDataAccess.AddNewDetainLicense(this.LicenseID, this.DetainDate, this.FineFees, this.CreatedByUSerID, this.IsReleased, this.ReleaseDate, this.ReleasedByUserID, this.ReleaseApplicationID);

            return (this.DetainID != -1);
        }

        private bool  _UpdateDetainLicense()
        {
            return clsDetatinedLicneseDataAccess.UpdateDetainLicense(this.DetainID, this.IsReleased, this.ReleaseDate, this.ReleasedByUserID, this.ReleaseApplicationID);
        }

        public bool Save()
        {
            switch(_Mode)
            {
                case enMode.AddNew:
                    {
                        if(_AddNewDetainLicnese())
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
                        return _UpdateDetainLicense();
                    }
            }
            return false;
        }

        public static DataTable GetAllDetainLicenses()
        {
            return clsDetatinedLicneseDataAccess.GetAllDetainLicenses();
        }

    }
}
