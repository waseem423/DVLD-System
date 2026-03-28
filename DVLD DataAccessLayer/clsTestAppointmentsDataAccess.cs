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
    public class clsTestAppointmentsDataAccess
    {
        public static bool GetTestAppointmentInfo(int TestAppointmentID, ref int TestTypeID, ref int LDLAPPID, ref DateTime AppointmentsDate, ref decimal PaidFees, ref int CreatedByUserID, ref bool IsLocked, ref int RetakeTestApplicationID)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDVLDdataAccessSettings.ConnectionString);

            string query = "Select * From TestAppointments where TestAppointmentID=@TestAppointmentID;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    TestTypeID = (int)reader["TestTypeID"];
                    LDLAPPID = (int)reader["LocalDrivingLicenseApplicationID"];
                    AppointmentsDate = (DateTime)reader["AppointmentDate"];
                    PaidFees = (decimal)reader["PaidFees"];
                    CreatedByUserID = (int)reader["CreatedByUserID"];
                    IsLocked = (bool)reader["IsLocked"];

                    
                    if (reader["RetakeTestApplicationID"]!=DBNull.Value)
                    {
                        RetakeTestApplicationID = (int)reader["RetakeTestApplicationID"];
                    }
                    else
                    {
                        RetakeTestApplicationID = 0;
                    }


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

        public static int AddNewTestAppointments(int TestTypeID, int LDLAPPID, DateTime AppointmentsDate, decimal PaidFees, int CreatedByUserID, bool IsLocked,int RetakeTestApplicationID)
        {
            int TestAppointmentID = -1;

            SqlConnection connection = new SqlConnection(clsDVLDdataAccessSettings.ConnectionString);

            string query = @"insert into TestAppointments 
(TestTypeID,LocalDrivingLicenseApplicationID,AppointmentDate,PaidFees,CreatedByUserID,IsLocked,RetakeTestApplicationID)
Values (@TestTypeID,@LDLAPPID,@AppointmentsDate,@PaidFees,@CreatedByUserID,@IsLocked,@RetakeTestApplicationID)
                       Select SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);
            command.Parameters.AddWithValue("@LDLAPPID", LDLAPPID);
            command.Parameters.AddWithValue("@AppointmentsDate", AppointmentsDate);
            command.Parameters.AddWithValue("@PaidFees", PaidFees);
            command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
            command.Parameters.AddWithValue("@IsLocked", IsLocked);

            
            if(RetakeTestApplicationID==0)
            {
                command.Parameters.AddWithValue("@RetakeTestApplicationID", DBNull.Value);
            }
            else
            {
                command.Parameters.AddWithValue("@RetakeTestApplicationID", RetakeTestApplicationID);
            }

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int InsertedID))
                {
                    TestAppointmentID = InsertedID;
                }
            }
            catch
            {
                TestAppointmentID = -1;
            }
            finally
            {
                connection.Close();
            }

            return TestAppointmentID;
        }

        public static bool UpdateTestAppointment(int TestAppointmentID,DateTime AppointmentDate,bool IsLocked)
        {
            int rowaffected = 0;

            SqlConnection connection = new SqlConnection(clsDVLDdataAccessSettings.ConnectionString);


            string query = @"update TestAppointments 
                            set AppointmentDate=@AppointmentDate,IsLocked=@IsLocked
                            where TestAppointmentID=@TestAppointmentID;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@AppointmentDate", AppointmentDate);
            command.Parameters.AddWithValue("@IsLocked", IsLocked);
            command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);
           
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

        public static DataTable GetAllTestAppointmentByLocalDrivingLicenseAppIDandTestTypeID(int LocalDrivingLicenseAppID,int TestTypeID)
        {
            DataTable Dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDVLDdataAccessSettings.ConnectionString);

                string query = @"select TestAppointments.TestAppointmentID,
                                TestAppointments.AppointmentDate,
                                TestAppointments.PaidFees,TestAppointments.IsLocked 
                                From TestAppointments
                                where TestAppointments.TestTypeID=@TestTypeID and
                                LocalDrivingLicenseApplicationID=@LocalDrivingLicenseAppID;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);
            command.Parameters.AddWithValue("@LocalDrivingLicenseAppID", LocalDrivingLicenseAppID);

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


        public static bool FirstConditionBeforeAddNewTestAppointment(int LDLAPPID,int TestTypeID,ref bool Result)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDVLDdataAccessSettings.ConnectionString);

            string query = @"select TestAppointments.TestAppointmentID,
                            TestAppointments.LocalDrivingLicenseApplicationID,
                            TestAppointments.TestTypeID,
                            TestAppointments.IsLocked,Tests.TestResult
                            from TestAppointments inner join Tests 
                            On TestAppointments.TestAppointmentID=Tests.TestAppointmentID
                            where LocalDrivingLicenseApplicationID = @LDLAPPID and 
                            TestAppointments.TestTypeID=@TestTypeID
                            and Tests.TestResult=1;;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LDLAPPID", LDLAPPID);
            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);


            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                   
                    Result = (bool)reader["TestResult"];
                   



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
        
        public static bool SecondConditionBeforeAddNewTestAppointment(int LDLAPPID, int TestTypeID, ref bool IsLocked)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDVLDdataAccessSettings.ConnectionString);

            string query = @"select TestAppointments.TestAppointmentID,
                            TestAppointments.LocalDrivingLicenseApplicationID,
                            TestAppointments.TestTypeID,
                            TestAppointments.IsLocked
                            from TestAppointments 
                            where TestAppointments.LocalDrivingLicenseApplicationID = @LDLAPPID and 
                            TestAppointments.TestTypeID=@TestTypeID
                            and TestAppointments.IsLocked=0;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LDLAPPID", LDLAPPID);
            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);


            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {

                  
                    IsLocked = (bool)reader["IsLocked"];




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

        public static int GetNumberOFTrail(int LDLAppID,int TestTypeID,byte IsLocked)
        {
            int NumberOfTrail = 0;

            SqlConnection connection = new SqlConnection(clsDVLDdataAccessSettings.ConnectionString);

            string query = @"select count(*) From TestAppointments 
                            where TestTypeID=@TestTypeID and 
                            LocalDrivingLicenseApplicationID=@LDLAppID and
                            IsLocked=@IsLocked;";

            SqlCommand command = new SqlCommand(query, connection);


            command.Parameters.AddWithValue("@TestTypeID", TestTypeID);
            command.Parameters.AddWithValue("@LDLAppID", LDLAppID);
            command.Parameters.AddWithValue("@IsLocked", IsLocked);


            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null)
                {
                    NumberOfTrail = (int)result;
                }

            }
            catch
            {

            }
            finally
            {
                connection.Close();

            }

            return NumberOfTrail;
        }


    }
}
