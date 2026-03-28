using DVLD_DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_BussinessLayer
{
    public class clsCountriesBussiness
    {

        public static DataTable GetAllCountriesInTheSystem()
        {
            return clsCountriesDataAccess.GetAllCountriesInTheSystem();
        }

        public static List<string> GetAllCountries()
        {
            return clsCountriesDataAccess.AllCountries();
        }

    }
}
