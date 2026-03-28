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
    public class clsManageTestTypeBussiness
    {

        public int TestID { set; get; }

        public string Title { set; get; }

        public string Description { set; get; }

        public decimal Fees { set; get; }

       public clsManageTestTypeBussiness(int TestID, string Title, string Description, decimal Fees)
       {
            this.TestID = TestID;
            this.Title = Title;
            this.Description = Description;
            this.Fees = Fees;
       }


        public static DataTable GetAllTestTypes()
        {
            return clsManageTestTypeDataAccess.GetAllTestType();
        }

        public static int GetNumberOfTestTypes()
        {
            return clsManageTestTypeDataAccess.GetNumberOfTests();
        }

        public static clsManageTestTypeBussiness Find(int TestTypeID)
        {
            string Title = "", Description = "";
            decimal Fees = 0;

            if(clsManageTestTypeDataAccess.GetAllInfoAboutTestByTestID(TestTypeID,ref Title,ref Description,ref Fees))
            {
                return new clsManageTestTypeBussiness(TestTypeID, Title, Description, Fees);
            }

            return null;
        }

        public bool UpdateTestType()
        {
            return clsManageTestTypeDataAccess.UpdatTestType(this.TestID,this.Title,this.Description,this.Fees);
        }

        
    }
}
