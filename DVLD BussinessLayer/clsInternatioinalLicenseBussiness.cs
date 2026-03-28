using DVLD_DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_BussinessLayer
{
    public class clsInternatioinalLicenseBussiness
    {
        private enum enMode { Addnew=1,update=2};
        enMode Mode;

        public int InternationalLicenseID { set; get; }

        public int ApplicationID { set; get; }

        public int DriverID { set; get; }

        public int IssuedUsingLocalLicenseID { set; get; }

        public DateTime IssueDate { set; get; }

        public DateTime ExpirationDate { set; get; }

        public bool IsActive { set; get; }

        public int CreatedByUserID { set; get; }


        public clsInternatioinalLicenseBussiness()
        {
            Mode = enMode.Addnew;
            this.InternationalLicenseID = -1;
            this.ApplicationID = -1;
            this.DriverID = -1;
            this.IssuedUsingLocalLicenseID = -1;
            this.IssueDate = DateTime.Now;
            this.ExpirationDate = DateTime.Now;
            this.IsActive = false;
            this.CreatedByUserID = -1;
        }

        public clsInternatioinalLicenseBussiness(int InternationalLicenseID,int ApplicationID,int DriverID,int IssuedUsingLocalLicenseID,DateTime IssueDate,DateTime ExpirationDate,bool IsActive,int CreatedByUserID)
        {
            Mode = enMode.update;
            this.InternationalLicenseID = InternationalLicenseID; ;
            this.ApplicationID = ApplicationID;
            this.DriverID = DriverID;
            this.IssuedUsingLocalLicenseID = IssuedUsingLocalLicenseID;
            this.IssueDate = IssueDate;
            this.ExpirationDate = ExpirationDate;
            this.IsActive = IsActive;
            this.CreatedByUserID = CreatedByUserID;
        }

        public static DataTable GetAllInternationalLicensesByDriverID(int DriverID)
        {
            return clsInternationalLicensesDataAccess.GetAllInternationaLicensesByDriverID(DriverID);
        }

        public static DataTable GetAllInternationalLicense()
        {
            return clsInternationalLicensesDataAccess.GetAllInternationalLicense();
        }

        public static clsInternatioinalLicenseBussiness FindByLDLID(int IssuedUsingLocalLicenseID)
        {
            int InternationalLicenseID=0, ApplicationID=0, DriverID=0;
            DateTime IssueDate= DateTime.Now, EpirationDate=DateTime.Now;
            bool IsActive = false;
            int CreatedByUserID = 0;

            if(clsInternationalLicensesDataAccess.GetInfointernationallicenseByIssuedLLID(ref InternationalLicenseID,ref ApplicationID,ref DriverID, IssuedUsingLocalLicenseID,ref IssueDate,ref EpirationDate,ref IsActive,ref CreatedByUserID))
            {
                return new clsInternatioinalLicenseBussiness(InternationalLicenseID, ApplicationID, DriverID, IssuedUsingLocalLicenseID, IssueDate, EpirationDate, IsActive, CreatedByUserID);

            }

            return null;
        }

        public static clsInternatioinalLicenseBussiness Find(int InternationalLicenseID)
        {
            int IssuedUsingLocalLicenseID = 0, ApplicationID = 0, DriverID = 0;
            DateTime IssueDate = DateTime.Now, EpirationDate = DateTime.Now;
            bool IsActive = false;
            int CreatedByUserID = 0;

            if(clsInternationalLicensesDataAccess.GetInfointernationallicenseByID( InternationalLicenseID, ref ApplicationID, ref DriverID,ref IssuedUsingLocalLicenseID, ref IssueDate, ref EpirationDate, ref IsActive, ref CreatedByUserID))
            {
                return new clsInternatioinalLicenseBussiness(InternationalLicenseID, ApplicationID, DriverID, IssuedUsingLocalLicenseID, IssueDate, EpirationDate, IsActive, CreatedByUserID);
            }
            return null;

        }

        private bool _AddNewInternationalLicense()
        {
            this.InternationalLicenseID = clsInternationalLicensesDataAccess.AddNewInternationalLicense(this.ApplicationID, this.DriverID, this.IssuedUsingLocalLicenseID, this.IssueDate, this.ExpirationDate, this.IsActive, this.CreatedByUserID);
            return (this.InternationalLicenseID != -1);
        }

        private  bool _UpdateInternationalLicense()
        {
            return false;
        }

        public bool Save()
        {
            switch(Mode)
            {
                case enMode.Addnew:
                    {
                        if(_AddNewInternationalLicense())
                        {
                            Mode = enMode.update;
                            return true;
                        }
                        else
                        {
                            return false;
                        }
                    }

                case enMode.update:
                    {
                        return _UpdateInternationalLicense();
                    }
            }

            return false; ;
        }
    }
}
