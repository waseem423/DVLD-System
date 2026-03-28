using DVLD_DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_BussinessLayer
{
    public class clsManageApplictionTypeBussiness
    {

        public int ApplicationTypeID { set; get; }

        public string Title { set; get; }

        public decimal Fees { set; get; }


        public clsManageApplictionTypeBussiness(int ApplicationTypeID,string Title,decimal Fees)
        {
            this.ApplicationTypeID = ApplicationTypeID;
            this.Title = Title;
            this.Fees = Fees;
        }

        public static DataTable GetApplicationTypes()
        {
            return clsManageApplicationTypeDataAccess.GetApplicationTypes();
        }

        public static int GetNumberOfApplicationTypes()
        {
            return clsManageApplicationTypeDataAccess.GetNumberOfApplicationTypes();
        }

        public static clsManageApplictionTypeBussiness Find(int ApplicationID)
        {
            string Title = "";
            decimal Fees = 0;

            if(clsManageApplicationTypeDataAccess.GetInfoApplicationTypeByID(ApplicationID,ref Title,ref Fees))
            {
                return new clsManageApplictionTypeBussiness(ApplicationID, Title, Fees);
            }

            return null;
        }

        public bool Update()
        {
            return clsManageApplicationTypeDataAccess.Update(this.ApplicationTypeID, this.Title, this.Fees);
        }

        public static decimal GetFeesByAppID(int AppID)
        {
            return clsManageApplicationTypeDataAccess.GetFeesByAppID(AppID);
        }
    }
}
