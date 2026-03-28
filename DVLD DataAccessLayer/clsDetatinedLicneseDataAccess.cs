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
    public class clsDetatinedLicneseDataAccess
    {
        public static bool GetInfoDetainedLicenseByLicenseID(ref int DetainID, int LicenseID,ref DateTime DetainDate,ref decimal FineFees,ref int CreatedByUserID, bool IsReleased,ref Nullable<DateTime> ReleaseDate,ref int ReleasedByUserID,ref int ReleaseApplicationID)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDVLDdataAccessSettings.ConnectionString);

            string query = @"Select * From DetainedLicenses 
                            Where DetainedLicenses.LicenseID=@LicenseID
                            And DetainedLicenses.IsReleased=@IsReleased;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LicenseID", LicenseID);

            command.Parameters.AddWithValue("@IsReleased", IsReleased);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    DetainID = (int)reader["DetainID"];
                    DetainDate = (DateTime)reader["DetainDate"];
                    FineFees = (decimal)reader["FineFees"];
                    CreatedByUserID = (int)reader["CreatedByUserID"];

                    if (reader["ReleaseDate"] != DBNull.Value)
                        ReleaseDate = (DateTime)reader["ReleaseDate"];
                    else
                        ReleaseDate = null;

                    if (reader["ReleasedByUserID"] != DBNull.Value)
                        ReleasedByUserID = (int)reader["ReleasedByUserID"];
                    else
                        ReleasedByUserID = 0;

                    if (reader["ReleaseApplicationID"] != DBNull.Value)
                        ReleaseApplicationID = (int)reader["ReleaseApplicationID"];
                    else
                        ReleaseApplicationID = 0;
                    
                   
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
        
        public static int AddNewDetainLicense( int LicenseID,  DateTime DetainDate,  decimal FineFees,  int CreatedByUserID, bool IsReleased,  Nullable<DateTime> ReleaseDate,  int ReleasedByUserID,  int ReleaseApplicationID)
        {
            int DetainID = -1;

            SqlConnection connection = new SqlConnection(clsDVLDdataAccessSettings.ConnectionString);

            string query = @"insert into DetainedLicenses (LicenseID,DetainDate,FineFees,CreatedByUserID,IsReleased,
                            ReleaseDate,ReleasedByUserID,ReleaseApplicationID)
                            Values(@LicenseID,@DetainDate,@FineFees,@CreatedByUserID,@IsReleased,@ReleaseDate,
                            @ReleasedByUserID,@ReleaseApplicationID);
                            Select SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@LicenseID", LicenseID);
            command.Parameters.AddWithValue("@DetainDate", DetainDate);
            command.Parameters.AddWithValue("@FineFees", FineFees);
            command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
            command.Parameters.AddWithValue("@IsReleased", IsReleased);
            if(ReleaseDate!=null)
            {
                command.Parameters.AddWithValue("@ReleaseDate", ReleaseDate);
            }
            else
            {
                command.Parameters.AddWithValue("@ReleaseDate", DBNull.Value);

            }

            if (ReleasedByUserID!=0)
                command.Parameters.AddWithValue("@ReleasedByUserID", ReleasedByUserID);
           else
                command.Parameters.AddWithValue("@ReleasedByUserID", DBNull.Value);

            if(ReleaseApplicationID!=0)
                command.Parameters.AddWithValue("@ReleaseApplicationID", ReleaseApplicationID);
           else
                command.Parameters.AddWithValue("@ReleaseApplicationID", DBNull.Value);
            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int InsertedID))
                {
                    DetainID = InsertedID;
                }
            }
            catch
            {
                DetainID = -1;
            }
            finally
            {
                connection.Close();
            }

            return DetainID;
        }
    
        public static bool UpdateDetainLicense(int DetainID,bool IsReleased, Nullable<DateTime> ReleaseDate, int ReleasedByUserID, int ReleaseApplicationID)
        {
            int rowaffected = 0;

            SqlConnection connection = new SqlConnection(clsDVLDdataAccessSettings.ConnectionString);


            string query = @" update DetainedLicenses set IsReleased=@IsReleased, ReleaseDate=@ReleaseDate,
                            ReleasedByUserID=@ReleasedByUserID,ReleaseApplicationID=@ReleaseApplicationID
                            where DetainedLicenses.DetainID=@DetainID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@IsReleased", IsReleased);
            command.Parameters.AddWithValue("@ReleaseDate", ReleaseDate);
            command.Parameters.AddWithValue("@ReleasedByUserID", ReleasedByUserID);
            command.Parameters.AddWithValue("@ReleaseApplicationID", ReleaseApplicationID);
            command.Parameters.AddWithValue("@DetainID", DetainID);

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

        public static DataTable GetAllDetainLicenses()
        {
            DataTable Dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDVLDdataAccessSettings.ConnectionString);

            string query = " select * From DetainedLicenses_View;";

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
    }
}
