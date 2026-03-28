using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccessLayer
{
    public class clsDriverDataAccess
    {

        public static bool GetDriverInfoByPersonID(ref int DriverID,int PersonID,ref int CreatedByUserID,ref DateTime CreatedDate)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDVLDdataAccessSettings.ConnectionString);

            string query = "select * From Drivers where Drivers.PersonID =@PersonID ;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    DriverID = (int)reader["DriverID"];
                    CreatedByUserID = (int)reader["CreatedByUserID"];
                    CreatedDate = (DateTime)reader["CreatedDate"];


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

        public static bool GetDriverInfoByDriverID(int DriverID,ref int PersonID, ref int CreatedByUserID, ref DateTime CreatedDate)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDVLDdataAccessSettings.ConnectionString);

            string query = "Select * From Drivers where Drivers.DriverID=@DriverID ;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@DriverID", DriverID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    PersonID = (int)reader["PersonID"];
                    CreatedByUserID = (int)reader["CreatedByUserID"];
                    CreatedDate = (DateTime)reader["CreatedDate"];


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


        public static int AddNewDriver(int PersonID,int CreatedByUserID,DateTime CreatedDate)
        {

            int DriverID = -1;

            SqlConnection connection = new SqlConnection(clsDVLDdataAccessSettings.ConnectionString);

            string query = @"insert into Drivers (PersonID,CreatedByUserID,CreatedDate)
                            Values (@PersonID,@CreatedByUserID,@CreatedDate);
                            Select SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
            command.Parameters.AddWithValue("@CreatedDate", CreatedDate);
           
            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int InsertedID))
                {
                    DriverID = InsertedID;
                }
            }
            catch
            {
                DriverID = -1;
            }
            finally
            {
                connection.Close();
            }

            return DriverID;
        }

        public static DataTable GetAllDrivers()
        {
            DataTable Dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDVLDdataAccessSettings.ConnectionString);

            string query = "selecT * From Drivers_View;";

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


        public static DataTable FilterByDriverID(string DriverID)
        {
            DataTable Dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDVLDdataAccessSettings.ConnectionString);

            string query = @"select * From Drivers_View where Drivers_View.DriverID Like @DriverID";

            SqlCommand command = new SqlCommand(query, connection);

            //command.Parameters.AddWithValue("@PersonID", "%" + PersonID + "%");

            command.Parameters.AddWithValue("@DriverID", "%" + DriverID + "%");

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

        public static DataTable FilterByPersonID(string PersonID)
        {
            DataTable Dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDVLDdataAccessSettings.ConnectionString);

            string query = @"select * From Drivers_View where Drivers_View.PersonID Like @PersonID";

            SqlCommand command = new SqlCommand(query, connection);

            //command.Parameters.AddWithValue("@PersonID", "%" + PersonID + "%");

            command.Parameters.AddWithValue("@PersonID", "%" + PersonID + "%");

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

        public static DataTable FilterByNationalNo(string NationalNo)
        {
            DataTable Dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDVLDdataAccessSettings.ConnectionString);

            string query = @"select * From Drivers_View where Drivers_View.NationalNo Like @NationalNo";

            SqlCommand command = new SqlCommand(query, connection);

            //command.Parameters.AddWithValue("@PersonID", "%" + PersonID + "%");

            command.Parameters.AddWithValue("@NationalNo", "%" + NationalNo + "%");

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

        public static DataTable FilterByFullName(string FullName)
        {
            DataTable Dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDVLDdataAccessSettings.ConnectionString);

            string query = @"select * From Drivers_View where Drivers_View.FullName Like @FullName";

            SqlCommand command = new SqlCommand(query, connection);

            //command.Parameters.AddWithValue("@PersonID", "%" + PersonID + "%");

            command.Parameters.AddWithValue("@FullName", "%" + FullName + "%");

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
    }
}
