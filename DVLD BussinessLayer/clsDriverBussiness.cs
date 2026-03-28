using DVLD_DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_BussinessLayer
{
    public class clsDriverBussiness
    {
        public int DriverID { set; get; }

        public int PersonID { set; get; }

        public int CreatedByUserID { set; get; }

        public DateTime CreatedDate { set; get; }

        public clsDriverBussiness()
        {
            this.DriverID = -2;
            this.PersonID = -1;
            this.CreatedByUserID = -1;
            this.CreatedDate = DateTime.Now;
        }

        public clsDriverBussiness(int DriverID,int PersonID,int CreatedByUserID,DateTime CreatedDate)
        {
            this.DriverID = DriverID;
            this.PersonID = PersonID;
            this.CreatedByUserID = CreatedByUserID;
            this.CreatedDate = CreatedDate;
        }

        public static clsDriverBussiness FindByPersonID(int PersonID)
        {
            int DriverID = 0, CreatedByUserID = 0;
            DateTime CreatedDate = DateTime.Now; 

            if(clsDriverDataAccess.GetDriverInfoByPersonID(ref DriverID,PersonID,ref CreatedByUserID,ref CreatedDate))
            {
                return new clsDriverBussiness(DriverID, PersonID, CreatedByUserID, CreatedDate);
            }
            return null;
        }

        public static clsDriverBussiness Find(int DriverID)
        {
            int PersonID = 0, CreatedByUserID = 0;
            DateTime CreatedDate = DateTime.Now;

            if (clsDriverDataAccess.GetDriverInfoByDriverID( DriverID, ref PersonID, ref CreatedByUserID, ref CreatedDate))
            {
                return new clsDriverBussiness(DriverID, PersonID, CreatedByUserID, CreatedDate);
            }
            return null;
        }

        private bool _AddNewDriver()
        {
            this.DriverID = clsDriverDataAccess.AddNewDriver(this.PersonID, this.CreatedByUserID, this.CreatedDate);
            return (this.DriverID != -1);
        }

        public bool Save()
        {
            return _AddNewDriver();
        }

        public static DataTable GetAllDrivers()
        {
            return clsDriverDataAccess.GetAllDrivers();

        }

        public static DataTable FilterByDriverID(string DriverID)
        {
            return clsDriverDataAccess.FilterByDriverID(DriverID);
        }

        public static DataTable FilterByPersonID(string PersonID)
        {
            return clsDriverDataAccess.FilterByPersonID(PersonID);
        }

        public static DataTable FilterByNationalNo(string NationalNo)
        {
            return clsDriverDataAccess.FilterByNationalNo(NationalNo);
        }

        public static DataTable FilterByFullName(string FullName)
        {
            return clsDriverDataAccess.FilterByFullName(FullName);
        }
    }
}
