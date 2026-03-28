using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccessLayer
{
    public class clsTestDataAccess
    {

        public static int GetNumberOfPassedTestByLDLAPPID(int LDLAPPID,int TestResult)
        {
            int NumberOfPassedTest = 0;

            SqlConnection connection = new SqlConnection(clsDVLDdataAccessSettings.ConnectionString);

            string query = @"select Count(*) From Tests 
                            inner join TestAppointments On 
                            Tests.TestAppointmentID=TestAppointments.TestAppointmentID
                            where TestAppointments.LocalDrivingLicenseApplicationID=@LDLAPPID 
                            and Tests.TestResult=@TestResult; ";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LDLAPPID", LDLAPPID);
            command.Parameters.AddWithValue("@TestResult", TestResult);


            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null)
                {
                    NumberOfPassedTest = (int)result;
                }

            }
            catch
            {

            }
            finally
            {
                connection.Close();

            }

            return NumberOfPassedTest;
        }

        public static int AddNewTest(int TestAppointmentID,bool TestResult,string Notes,int CreatedByUserID)
        {
            int TestID = -1;

            SqlConnection connection = new SqlConnection(clsDVLDdataAccessSettings.ConnectionString);

            string query = @"insert into Tests(TestAppointmentID,TestResult,Notes,CreatedByUserID)
                            Values(@TestAppointmentID,@TestResult,@Notes,@CreatedByUserID);
                            Select SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@TestAppointmentID", TestAppointmentID);
            command.Parameters.AddWithValue("@TestResult", TestResult);
            if (Notes == "")
            {
                command.Parameters.AddWithValue("@Notes", DBNull.Value);
            }
            else
            {
                command.Parameters.AddWithValue("@Notes", Notes);
            }
            command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
           

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int InsertedID))
                {
                    TestID = InsertedID;
                }
            }
            catch
            {
                TestID = -1;
            }
            finally
            {
                connection.Close();
            }

            return TestID;
        }
    }
}
