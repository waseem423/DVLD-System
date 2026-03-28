using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_DataAccessLayer
{
    public class clsPeopleDataAccess
    {


       public static DataTable GetAllPeople()
        {

            DataTable Dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDVLDdataAccessSettings.ConnectionString);

            string query = "select * From MyView;";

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

        public static DataTable FilterPeopleByPersonID(string PersonID)
        {
            DataTable Dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDVLDdataAccessSettings.ConnectionString);

           string query = @"Select * From MyView Where MyView.PersonID Like @PersonID;";

            SqlCommand command = new SqlCommand(query, connection);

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

        public static DataTable FilterPeopleByNationalNo(string NationalNo)
        {
            DataTable Dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDVLDdataAccessSettings.ConnectionString);

            string query = @"Select * From MyView Where MyView.NationalNo Like @NationalNo;";

            SqlCommand command = new SqlCommand(query, connection);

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
       
        public static DataTable FilterPeopleByFirstName(string FirstName)
        {
            DataTable Dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDVLDdataAccessSettings.ConnectionString);

            string query = @"Select * From MyView Where MyView.FirstName Like @FirstName;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@FirstName", "%" + FirstName + "%");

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

        public static DataTable FilterPeopleBySecondName(string SecondName)
        {
            DataTable Dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDVLDdataAccessSettings.ConnectionString);

            string query = @"Select * From MyView Where MyView.SecondName Like @SecondName;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@SecondName", "%" + SecondName + "%");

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

        public static DataTable FilterPeopleByThirdName(string ThirdName)
        {
            DataTable Dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDVLDdataAccessSettings.ConnectionString);

            string query = @"Select * From MyView Where MyView.ThirdName Like @ThirdName;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@ThirdName", "%" + ThirdName + "%");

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

        public static DataTable FilterPeopleByLastName(string LastName)
        {
            DataTable Dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDVLDdataAccessSettings.ConnectionString);

            string query = @"Select * From MyView Where MyView.LastName Like @LastName;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@LastName", "%" + LastName + "%");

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

        public static DataTable FilterPeopleByNationality(string Nationality)
        {
            DataTable Dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDVLDdataAccessSettings.ConnectionString);

            string query = @"Select * From MyView Where MyView.CountryName Like @Nationality;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Nationality", "%" + Nationality + "%");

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

        public static DataTable FilterPeopleByGendor(string Gendor)
        {
            DataTable Dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDVLDdataAccessSettings.ConnectionString);

            string query = @"Select * From MyView Where MyView.Gendor Like @Gendor;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Gendor", "%" + Gendor + "%");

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

        public static DataTable FilterPeopleByPhone(string Phone)
        {
            DataTable Dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDVLDdataAccessSettings.ConnectionString);

            string query = @"Select * From MyView Where MyView.Phone Like @Phone;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Phone", "%" + Phone + "%");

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

        public static DataTable FilterPeopleByEmail(string Email)
        {
            DataTable Dt = new DataTable();

            SqlConnection connection = new SqlConnection(clsDVLDdataAccessSettings.ConnectionString);

            string query = @"Select * From MyView Where MyView.Email Like @Email;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@Email", "%" + Email + "%");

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

        public static int GetNumberOfPeople()
        {
            int NumberOfPeople = 0;

            SqlConnection connection = new SqlConnection(clsDVLDdataAccessSettings.ConnectionString);

            string query = "Select Count(*) From People;";

            SqlCommand command = new SqlCommand(query, connection);

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null)
                {
                    NumberOfPeople = (int)result;
                }

            }
            catch
            {

            }
            finally
            {
                connection.Close();

            }

            return NumberOfPeople;

        }

        public static bool IsNationalNumberIsExist(string NationalNumber)
        {
            bool isExist = false;

            SqlConnection connection = new SqlConnection(clsDVLDdataAccessSettings.ConnectionString);

            string query = @"Select Found =1 From people Where People.NationalNo=@NationalNumber;";

            SqlCommand command = new SqlCommand(query, connection);


            command.Parameters.AddWithValue(@"NationalNumber", NationalNumber);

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

        public static int AddNewPerson(string NationalNo,string FirstName, string SecondName, string ThirdName, string LastName,
            DateTime DateOfBirth, int Gendor, string Address, string Phone, string Email, int NationalityCountryID,
            string ImagePath)
        {

            int PersonID = -1;

            SqlConnection connection = new SqlConnection(clsDVLDdataAccessSettings.ConnectionString);

            string query = @"insert into People 
	 (NationalNo,FirstName,SecondName,ThirdName,LastName,DateOfBirth,Gendor,Address,Phone,Email,NationalityCountryID,ImagePath)
				Values   
				(@NationalNo,@FirstName,@SecondName,@ThirdName,@LastName,@DateOfBirth,@Gendor,@Address,@Phone,@Email,@NationalityCountryID,@ImagePath);
                            Select SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@NationalNo", NationalNo);
            command.Parameters.AddWithValue("@FirstName", FirstName);
            command.Parameters.AddWithValue("@SecondName", SecondName);
            command.Parameters.AddWithValue("@ThirdName", ThirdName);
            command.Parameters.AddWithValue("@LastName", LastName);
            command.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
            command.Parameters.AddWithValue("@Gendor", Gendor);
            command.Parameters.AddWithValue("@Address", Address);
            command.Parameters.AddWithValue("@Phone", Phone);



            if (Email == "")
            {
                command.Parameters.AddWithValue("@Email", DBNull.Value);
            }
            else
            {
                command.Parameters.AddWithValue("@Email", Email);
            }
            command.Parameters.AddWithValue("@NationalityCountryID", NationalityCountryID);

            if(ImagePath=="")
            {
                command.Parameters.AddWithValue("@ImagePath", DBNull.Value);
            }
            else
            {
                command.Parameters.AddWithValue("@ImagePath", ImagePath);
            }

            try
            {
                connection.Open();

                object result = command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int InsertedID))
                {
                    PersonID = InsertedID;
                }
            }
            catch
            {
                PersonID = -1;
            }
            finally
            {
                connection.Close();
            }

            return PersonID;
        }


        public static bool GetPeronsInfoByPersonID(int PersonID,ref string NationalNo, ref string FirstName, ref string SecondName, ref string ThirdName, ref string LastName,
         ref DateTime DateOfBirth, ref int Gendor, ref string Address, ref string Phone, ref string Email, ref int NationalityCountryID,
         ref string ImagePath)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDVLDdataAccessSettings.ConnectionString);

            string query = "Select * From People Where People.PersonID=@PersonID;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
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

        public static bool GetPeronsInfoByNationalNo(ref int PersonID,  string NationalNo, ref string FirstName, ref string SecondName, ref string ThirdName, ref string LastName,
         ref DateTime DateOfBirth, ref int Gendor, ref string Address, ref string Phone, ref string Email, ref int NationalityCountryID,
         ref string ImagePath)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(clsDVLDdataAccessSettings.ConnectionString);

            string query = "Select * From People Where People.NationalNo=@NationalNo;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@NationalNo", NationalNo);

            try
            {
                connection.Open();

                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {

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


        public static bool UpdatePerson(int PersonID, string NationalNo, string FirstName, string SecondName, string ThirdName, string LastName,
            DateTime DateOfBirth, int Gendor, string Address, string Phone, string Email, int NationalityCountryID,
            string ImagePath)
        {
            int rowaffected = 0;

            SqlConnection connection = new SqlConnection(clsDVLDdataAccessSettings.ConnectionString);


            string query = @"Update People set NationalNo=@NationalNo, FirstName =@FirstName,SecondName=@SecondName,
                            ThirdName=@ThirdName,LastName=@LastName,
				            DateOfBirth=@DateOfBirth,Gendor=@Gendor,Address=@Address,Phone=@Phone,Email=@Email,
				            NationalityCountryID=@NationalityCountryID,ImagePath=@ImagePath
				            where PersonID=@PersonID;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PersonID", PersonID);
            command.Parameters.AddWithValue("@NationalNo", NationalNo);
            command.Parameters.AddWithValue("@FirstName", FirstName);
            command.Parameters.AddWithValue("@SecondName", SecondName);
            command.Parameters.AddWithValue("@ThirdName", ThirdName);
            command.Parameters.AddWithValue("@LastName", LastName);
            command.Parameters.AddWithValue("@DateOfBirth", DateOfBirth);
            command.Parameters.AddWithValue("@Gendor", Gendor);
            command.Parameters.AddWithValue("@Address", Address);
            command.Parameters.AddWithValue("@Phone", Phone);

            if (Email == "")
            {
                command.Parameters.AddWithValue("@Email", DBNull.Value);
            }
            else
            {
                command.Parameters.AddWithValue("@Email", Email);
            }
            command.Parameters.AddWithValue("@NationalityCountryID", NationalityCountryID);
            if (ImagePath != "")
                command.Parameters.AddWithValue("@ImagePath", ImagePath);
            else
                command.Parameters.AddWithValue("@ImagePath", DBNull.Value);
            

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

        public static bool DeletePerson(int PersonID)
        {
            int rowsAffected = 0;

            SqlConnection connection = new SqlConnection(clsDVLDdataAccessSettings.ConnectionString);


            string query = "Delete From People Where People.PersonID=@PersonID;";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@PersonID", PersonID);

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

       public static void DeletePictureIsNotFoundInDatabase()
        {
            List<string> dbPaths = new List<string>();

            using (SqlConnection con = new SqlConnection(clsDVLDdataAccessSettings.ConnectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT ImagePath FROM People", con);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    // نتحقق أول شي إذا القيمة NULL
                    if (!reader.IsDBNull(0))
                    {
                        string path = reader.GetString(0).ToLower();
                        if (!string.IsNullOrWhiteSpace(path))
                            dbPaths.Add(path);
                    }
                }
            }

            // المسار تبع الفولدر
            string folderPath = @"C:\DVLD_Images";

            // نجيب الملفات من الفولدر
            string[] files = Directory.GetFiles(folderPath);

            // نعمل مقارنة
            foreach (string file in files)
            {
                if (!dbPaths.Contains(file.ToLower()))
                {
                    try
                    {
                        File.Delete(file); // 🚮 امسح الملف
                    }
                    catch (Exception ex)
                    {
                        // إذا صار أي خطأ بالمسح (مثلاً الملف مستخدم أو محمي)
                        //Console.WriteLine($"ما قدرت امسح {file}: {ex.Message}");
                    }
                }
            }
        }
    }

}

