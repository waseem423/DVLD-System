using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccessLayer
{
    public class clsManageApplicationTypeDataAccess
    {

        public static DataTable GetApplicationTypes()
        {
            DataTable Dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDVLDdataAccessSettings.ConnectionString);

            string query = @"select ApplicationTypes.ApplicationTypeID As ID,
                            ApplicationTypes.ApplicationTypeTitle As Title,
                            ApplicationTypes.ApplicationFees As Fees 
                            From ApplicationTypes";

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

        public static int GetNumberOfApplicationTypes()
        {
            int NumberOfApplicationTypes = 0;

            SqlConnection connection = new SqlConnection(clsDVLDdataAccessSettings.ConnectionString);

            string query = "Select Count(*) From ApplicationTypes;";

            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null)
                {
                    NumberOfApplicationTypes = (int)result;
                }

            }
            catch
            {

            }
            finally
            {
                connection.Close();

            }

            return NumberOfApplicationTypes;
        }


        public static bool GetInfoApplicationTypeByID(int ApplicationTypeID ,ref string Title,ref decimal Fees)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDVLDdataAccessSettings.ConnectionString);

            string query = @"select ApplicationTypes.ApplicationTypeID As ID,
                            ApplicationTypes.ApplicationTypeTitle As Title,
                            ApplicationTypes.ApplicationFees As Fees 
                            From ApplicationTypes

                            where ApplicationTypeID=@ApplicationTypeID;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    ApplicationTypeID = (int)reader["ID"];
                    Title = (string)reader["Title"];
                    Fees = (decimal)reader["Fees"];



                    isFound = true;

                    reader.Close();
                }
                else
                {
                    isFound = false;
                }
            }
            catch (Exception ex)
            {

                isFound = false;
            }
            finally
            {
                connection.Close();
            }
            return isFound;
        }

        public static bool Update(int ApplicationTypeID, string Title, decimal Fees)
        {
            int rowaffected = 0;

            SqlConnection connection = new SqlConnection(clsDVLDdataAccessSettings.ConnectionString);

            string query = @"update ApplicationTypes set ApplicationFees=@Fees,
                            ApplicationTypeTitle= @Title
                             where ApplicationTypeID=@ApplicationTypeID;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Fees", Fees);
            command.Parameters.AddWithValue("@Title", Title);
            command.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);

            try
            {
                connection.Open();

                rowaffected = command.ExecuteNonQuery();

            }
            catch (Exception ex)
            {

            }
            finally
            {
                connection.Close();
            }

            return (rowaffected > 0);
        }

        public static decimal GetFeesByAppID(int ApplicationTypeID)
        {
            decimal FeesOfApplication = -1;

            SqlConnection connection = new SqlConnection(clsDVLDdataAccessSettings.ConnectionString);

            string query = @"select ApplicationTypes.ApplicationFees As Fees 
                            From ApplicationTypes

                            where ApplicationTypeID=@ApplicationTypeID;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    FeesOfApplication = (decimal)reader["Fees"];

                    reader.Close();
                }
                else
                {
                    FeesOfApplication = -1;
                }
            }
            catch (Exception ex)
            {

               
            }
            finally
            {
                connection.Close();
            }

            return FeesOfApplication;
        }
    }
}
