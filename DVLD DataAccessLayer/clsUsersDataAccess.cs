using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccessLayer
{
    public class clsUsersDataAccess
    {
        public static bool GetAllInfoAboutUser(ref int UserID,string Username, string Password,ref bool IsActive,
           ref int PersonID,ref string NationalNo,ref string FirstName,ref string SecondName,ref string ThirdName,ref string LastName,
           ref DateTime DateOfBirth,ref int Gendor,ref string Address,ref string Phone,ref string Email,ref int NationalityCountryID,
           ref string ImagePath)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDVLDdataAccessSettings.ConnectionString);

            string query = @"Select * From AllInfoAboutUser 
                            where AllInfoAboutUser.UserName=@Username 
                            and 
                            AllInfoAboutUser.Password=@Password;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Username", Username);
            command.Parameters.AddWithValue("@Password", Password);


            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    UserID = (int)reader["UserID"];

                    IsActive = (bool)reader["IsActive"];
                    PersonID = (int)reader["PersonID"];

                    NationalNo = (string)reader["NationalNo"];
                    FirstName = (string)reader["FirstName"];
                    SecondName = (string)reader["SecondName"];
                    ThirdName = (string)reader["ThirdName"];
                    LastName = (string)reader["LastName"];
                    DateOfBirth = (DateTime)reader["DateOfBirth"];
                    Gendor = (byte)reader["Gendor"];
                    Address = (string)reader["Address"];

                    if (reader["Email"] != DBNull.Value)
                        Email = (string)reader["Email"];
                    else
                        Email = "";

                    Phone = (string)reader["Phone"];

                    NationalityCountryID = (int)reader["NationalityCountryID"];

                    if (reader["ImagePath"] != DBNull.Value)
                        ImagePath = (string)reader["ImagePath"];
                    else
                        ImagePath = "";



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


        public static bool GetAllInfoAboutUserByUserID( int UserID, ref string Username, ref string Password, ref bool IsActive,
           ref int PersonID, ref string NationalNo, ref string FirstName, ref string SecondName, ref string ThirdName, ref string LastName,
           ref DateTime DateOfBirth, ref int Gendor, ref string Address, ref string Phone, ref string Email, ref int NationalityCountryID,
           ref string ImagePath)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDVLDdataAccessSettings.ConnectionString);

            string query = @"Select * From AllInfoAboutUser 
                            where AllInfoAboutUser.UserID=@UserID";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@UserID", UserID);
            //command.Parameters.AddWithValue("@Password", Password);


            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    //UserID = (int)reader["UserID"];
                    Username = (string)reader["UserName"];
                    Password = (string)reader["Password"];

                    IsActive = (bool)reader["IsActive"];
                    PersonID = (int)reader["PersonID"];

                    NationalNo = (string)reader["NationalNo"];
                    FirstName = (string)reader["FirstName"];
                    SecondName = (string)reader["SecondName"];
                    ThirdName = (string)reader["ThirdName"];
                    LastName = (string)reader["LastName"];
                    DateOfBirth = (DateTime)reader["DateOfBirth"];
                    Gendor = (byte)reader["Gendor"];
                    Address = (string)reader["Address"];

                    if (reader["Email"] != DBNull.Value)
                        Email = (string)reader["Email"];
                    else
                        Email = "";

                    Phone = (string)reader["Phone"];

                    NationalityCountryID = (int)reader["NationalityCountryID"];

                    if (reader["ImagePath"] != DBNull.Value)
                        ImagePath = (string)reader["ImagePath"];
                    else
                        ImagePath = "";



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

        public static DataTable GetAllUsers()
        {
            DataTable Dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDVLDdataAccessSettings.ConnectionString);

            string query = @"select AllInfoAboutUser.UserID,AllInfoAboutUser.PersonID,
                            AllInfoAboutUser.FirstName+' '+AllInfoAboutUser.SecondName
                            +' '+AllInfoAboutUser.ThirdName+' ' +AllInfoAboutUser.LastName 
                            as FullName , AllInfoAboutUser.UserName,AllInfoAboutUser.IsActive
                            From AllInfoAboutUser";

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

        public static DataTable FilterUsersByUsersID(string UserID)
        {
            DataTable Dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDVLDdataAccessSettings.ConnectionString);

            string query = @"select AllInfoAboutUser.UserID,AllInfoAboutUser.PersonID,
                            AllInfoAboutUser.FirstName+' '+AllInfoAboutUser.SecondName
                            +' '+AllInfoAboutUser.ThirdName+' ' +AllInfoAboutUser.LastName 
                            as FullName , AllInfoAboutUser.UserName,AllInfoAboutUser.IsActive
                            From AllInfoAboutUser
                            where AllInfoAboutUser.UserID Like @UserID";

            SqlCommand command = new SqlCommand(query, connection);

            //command.Parameters.AddWithValue("@PersonID", "%" + PersonID + "%");

            command.Parameters.AddWithValue("@UserID", "%" + UserID + "%");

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

        public static DataTable FilterUsersByPersonID(string PersonID)
        {
            DataTable Dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDVLDdataAccessSettings.ConnectionString);

            string query = @"select AllInfoAboutUser.UserID,AllInfoAboutUser.PersonID,
                            AllInfoAboutUser.FirstName+' '+AllInfoAboutUser.SecondName
                            +' '+AllInfoAboutUser.ThirdName+' ' +AllInfoAboutUser.LastName 
                            as FullName , AllInfoAboutUser.UserName,AllInfoAboutUser.IsActive
                            From AllInfoAboutUser
                            where AllInfoAboutUser.PersonID Like @PersonID";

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

        public static DataTable FilterUsersByUserName(string UserName)
        {
            DataTable Dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDVLDdataAccessSettings.ConnectionString);

            string query = @"select AllInfoAboutUser.UserID,AllInfoAboutUser.PersonID,
                            AllInfoAboutUser.FirstName+' '+AllInfoAboutUser.SecondName
                            +' '+AllInfoAboutUser.ThirdName+' ' +AllInfoAboutUser.LastName 
                            as FullName , AllInfoAboutUser.UserName,AllInfoAboutUser.IsActive
                            From AllInfoAboutUser
                            where AllInfoAboutUser.UserName Like @UserName";

            SqlCommand command = new SqlCommand(query, connection);

            //command.Parameters.AddWithValue("@PersonID", "%" + PersonID + "%");

            command.Parameters.AddWithValue("@UserName", "%" + UserName + "%");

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

        public static DataTable FilterUsersByActivation(int IsActive)
        {
            DataTable Dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDVLDdataAccessSettings.ConnectionString);

            string query = @"select AllInfoAboutUser.UserID,AllInfoAboutUser.PersonID,
                            AllInfoAboutUser.FirstName+' '+AllInfoAboutUser.SecondName
                            +' '+AllInfoAboutUser.ThirdName+' ' +AllInfoAboutUser.LastName 
                            as FullName , AllInfoAboutUser.UserName,AllInfoAboutUser.IsActive
                            From AllInfoAboutUser
                            where AllInfoAboutUser.IsActive Like @IsActive";

            SqlCommand command = new SqlCommand(query, connection);

            //command.Parameters.AddWithValue("@PersonID", "%" + PersonID + "%");

            command.Parameters.AddWithValue("@IsActive", "%" + IsActive + "%");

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

        public static int GetNumberOfUsers()
        {
            int NumberOfUsers = 0;

            SqlConnection connection = new SqlConnection(clsDVLDdataAccessSettings.ConnectionString);

            string query = "Select Count(*) From AllInfoAboutUser;";

            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null)
                {
                    NumberOfUsers = (int)result;
                }

            }
            catch
            {

            }
            finally
            {
                connection.Close();

            }

            return NumberOfUsers;
        }



        public static bool IsPersonFoundInUsersTable(int PersonID)
        {
            bool isExist = false;

            SqlConnection connection = new SqlConnection(clsDVLDdataAccessSettings.ConnectionString);

            string query = @"Select Found=1 From Users Where PersonID=@PersonID;";

            SqlCommand command = new SqlCommand(query, connection);


            command.Parameters.AddWithValue(@"PersonID", PersonID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                isExist = reader.HasRows;

                reader.Close();

            }
            catch
            {
                isExist = false;
            }
            finally
            {
                connection.Close();
            }
            return isExist;
        }

        public static int AddNewUser(int PersonID,string UserName,string Password,bool IsActive)
        {
            int UserID = -1;
            SqlConnection connection = new SqlConnection(clsDVLDdataAccessSettings.ConnectionString);

            string query = @"Insert Into Users (PersonID,UserName,Password,IsActive)
					Values (@PersonID,@UserName,@Password,@IsActive);
                    Select SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@UserName", UserName);
            command.Parameters.AddWithValue("@Password", Password);
            command.Parameters.AddWithValue("@IsActive", IsActive);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int InsertedID))
                {
                    UserID = InsertedID;
                }
            }
            catch
            {
                UserID = -1;
            }
            finally
            {
                connection.Close();
            }

            return UserID;
        }


        public static bool IsUserNameExist(string UserName)
        {
            bool isExist = false;

            SqlConnection connection = new SqlConnection(clsDVLDdataAccessSettings.ConnectionString);

            string query = @"Select Found =1 From Users Where Users.UserName=@UserName;";

            SqlCommand command = new SqlCommand(query, connection);


            command.Parameters.AddWithValue(@"UserName", UserName);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                isExist = reader.HasRows;

                reader.Close();

            }
            catch
            {
                isExist = false;
            }
            finally
            {
                connection.Close();
            }
            return isExist;
        }

        public static bool UpdateUser(int UserID,int PersonID,string UserName,string Password,bool IsActive)
        {
            int rowaffected = 0;

            SqlConnection connection = new SqlConnection(clsDVLDdataAccessSettings.ConnectionString);
            string query = @"update Users set PersonID=@PersonID,UserName=@UserName,Password=@Password,
                            IsActive=@IsActive
                            where UserID=@UserID;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@UserName", UserName);
            command.Parameters.AddWithValue("@Password", Password);
            command.Parameters.AddWithValue("@IsActive", IsActive);
            command.Parameters.AddWithValue("@UserID", UserID);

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


        public static bool DeleteUser(int UserID)
        {
            int rowsAffected = 0;

            SqlConnection connection = new SqlConnection(clsDVLDdataAccessSettings.ConnectionString);


            string query = "Delete From Users Where Users.UserID=@UserID;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@UserID", UserID);

            try
            {
                connection.Open();

                rowsAffected = command.ExecuteNonQuery();


            }
            catch (Exception ex)
            {

            }
            finally
            {
                connection.Close();
            }

            return (rowsAffected > 0);
        }

    }

   
}
