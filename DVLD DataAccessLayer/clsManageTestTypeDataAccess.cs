using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccessLayer
{
    public class clsManageTestTypeDataAccess
    {
        
        public static DataTable GetAllTestType()
        {
            DataTable Dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDVLDdataAccessSettings.ConnectionString);

            string query = @" Select TestTypes.TestTypeID As ID,
                             TestTypes.TestTypeTitle As Title,
                             TestTypes.TestTypeDescription As Description,
                             TestTypes.TestTypeFees As Fees
                             From TestTypes;";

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

        public static int GetNumberOfTests()
        {
            int NumberOfTestsTypes = 0;

            SqlConnection connection = new SqlConnection(clsDVLDdataAccessSettings.ConnectionString);

            string query = "Select Count(*) From TestTypes;";

            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null)
                {
                    NumberOfTestsTypes = (int)result;
                }

            }
            catch
            {

            }
            finally
            {
                connection.Close();

            }

            return NumberOfTestsTypes;
        }

        public static bool GetAllInfoAboutTestByTestID(int TestTypeID, ref string Title,ref string Description,ref decimal Fees)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDVLDdataAccessSettings.ConnectionString);

            string query = @"Select TestTypes.TestTypeID As ID,
                             TestTypes.TestTypeTitle As Title,
                             TestTypes.TestTypeDescription As Description,
                             TestTypes.TestTypeFees As Fees
                             From TestTypes 
                             Where TestTypeID=@TestTypeID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    TestTypeID = (int)reader["ID"];
                    Title = (string)reader["Title"];
                    Description = (string)reader["Description"];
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


        public static bool UpdatTestType(int TestTypeID,string Title,string Description,decimal Fees)
        {
            int rowaffected = 0;

            SqlConnection connection = new SqlConnection(clsDVLDdataAccessSettings.ConnectionString);

            string query = @" update TestTypes set TestTypeTitle = @Title,
                             TestTypeDescription=@Description,
                             TestTypeFees=@Fees 
                            where TestTypeID=@TestTypeID;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Title", Title);
            command.Parameters.AddWithValue("@Description", Description);
            command.Parameters.AddWithValue("@Fees", Fees);
            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);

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

       

    }
}
