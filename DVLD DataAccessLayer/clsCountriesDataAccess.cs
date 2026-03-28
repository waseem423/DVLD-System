using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccessLayer
{
    public class clsCountriesDataAccess
    {

        public static DataTable GetAllCountriesInTheSystem()
        {
            DataTable Dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDVLDdataAccessSettings.ConnectionString);

            string query = @"Select * From Countries;";
            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    Dt.Load(reader);
                }
                reader.Close();


            }
            catch
            {

            }
            finally
            {
                connection.Close();
            }
            return Dt;
        }

        public static List<string> AllCountries()
        {
            List<string> countryList = new List<string>();

            using (SqlConnection con = new SqlConnection(clsDVLDdataAccessSettings.ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("Select CountryName From Countries;", con);
                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    countryList.Add(dr["CountryName"].ToString());
                }
            }

            return countryList;

        }
    }


}
