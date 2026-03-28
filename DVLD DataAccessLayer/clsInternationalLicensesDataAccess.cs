using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace DVLD_DataAccessLayer
{
    public class clsInternationalLicensesDataAccess
    {
        public static DataTable GetAllInternationaLicensesByDriverID(int DriverID)
        {
            DataTable Dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDVLDdataAccessSettings.ConnectionString);

            string query = @"select InternationalLicenses.InternationalLicenseID as 'Int.LicenseID',
                              InternationalLicenses.ApplicationID ,
                              InternationalLicenses.IssuedUsingLocalLicenseID as 'L.LicenseID',
                              InternationalLicenses.IssueDate,
                              InternationalLicenses.ExpirationDate,
                              InternationalLicenses.IsActive
                              From InternationalLicenses
                              where InternationalLicenses.DriverID=@DriverID;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@DriverID", DriverID);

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

        public static DataTable GetAllInternationalLicense()
        {
            DataTable Dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDVLDdataAccessSettings.ConnectionString);

            string query = @"select InternationalLicenses.InternationalLicenseID as 'Int.LicenseID',
                              InternationalLicenses.ApplicationID ,
                              InternationalLicenses.DriverID,
                              InternationalLicenses.IssuedUsingLocalLicenseID as 'L.LicenseID',
                              InternationalLicenses.IssueDate,
                              InternationalLicenses.ExpirationDate,
                              InternationalLicenses.IsActive
                              From InternationalLicenses;";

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

        public static bool GetInfointernationallicenseByIssuedLLID(ref int InternationalLicenseID,ref int ApplicationID,ref int DriverID, int IssuedUsingLocalLicenseID,ref DateTime IssueDate,ref DateTime ExpirationDate,ref bool IsActive,ref int CreatedByUserID)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDVLDdataAccessSettings.ConnectionString);

            string query = @"select * From InternationalLicenses 
                        where IssuedUsingLocalLicenseID=@IssuedUsingLocalLicenseID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@IssuedUsingLocalLicenseID", IssuedUsingLocalLicenseID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    InternationalLicenseID = (int)reader["InternationalLicenseID"];

                    ApplicationID = (int)reader["ApplicationID"];
                    DriverID = (int)reader["DriverID"];
                    
                    IssueDate = (DateTime)reader["IssueDate"];
                    ExpirationDate = (DateTime)reader["ExpirationDate"];

                    IsActive = (bool)reader["IsActive"];
                    
                    CreatedByUserID = (int)reader["CreatedByUserID"];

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


        public static bool GetInfointernationallicenseByID( int InternationalLicenseID, ref int ApplicationID, ref int DriverID,ref int IssuedUsingLocalLicenseID, ref DateTime IssueDate, ref DateTime ExpirationDate, ref bool IsActive, ref int CreatedByUserID)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDVLDdataAccessSettings.ConnectionString);

            string query = @"select * From InternationalLicenses 
                        where InternationalLicenseID=@InternationalLicenseID;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@InternationalLicenseID", InternationalLicenseID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    IssuedUsingLocalLicenseID = (int)reader["IssuedUsingLocalLicenseID"];

                    ApplicationID = (int)reader["ApplicationID"];
                    DriverID = (int)reader["DriverID"];

                    IssueDate = (DateTime)reader["IssueDate"];
                    ExpirationDate = (DateTime)reader["ExpirationDate"];

                    IsActive = (bool)reader["IsActive"];

                    CreatedByUserID = (int)reader["CreatedByUserID"];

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

        public static int AddNewInternationalLicense(int ApplicationID, int DriverID, int IssuedUsingLocalLicenseID, DateTime IssueDate, DateTime ExpirationDate, bool IsActive, int CreatedByUserID)
        {
            int InternationalLicenseID = -1;

            SqlConnection connection = new SqlConnection(clsDVLDdataAccessSettings.ConnectionString);

            string query = @"insert into InternationalLicenses (ApplicationID,DriverID,
                        IssuedUsingLocalLicenseID,IssueDate,ExpirationDate,IsActive,CreatedByUserID)
                        values (@ApplicationID,@DriverID,@IssuedUsingLocalLicenseID,
                        @IssueDate,@ExpirationDate,@IsActive,@CreatedByUserID);
                            Select SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            command.Parameters.AddWithValue("@DriverID", DriverID);
            command.Parameters.AddWithValue("@IssuedUsingLocalLicenseID", IssuedUsingLocalLicenseID);
            command.Parameters.AddWithValue("@IssueDate", IssueDate);
            command.Parameters.AddWithValue("@ExpirationDate", ExpirationDate);

            command.Parameters.AddWithValue("@IsActive", IsActive);
            
            command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int InsertedID))
                {
                    InternationalLicenseID = InsertedID;
                }
            }
            catch
            {
                InternationalLicenseID = -1;
            }
            finally
            {
                connection.Close();
            }

            return InternationalLicenseID;
        }
    }
}
