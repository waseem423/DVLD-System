using DVLD_DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_BussinessLayer
{
    public class clsUsersBussiness:clsPeopleBussiness
    {
        enum enMode { AddNew,Update};

        enMode _Mode;

      public  int UserID { set; get; }

        public string Username { set; get; }

        public string Password { set; get; }

        public bool IsActive { set; get; }


        //Empty Constructor
       public clsUsersBussiness()
            :base()
        {
            this._Mode = enMode.AddNew;

            this.UserID = -1;
            this.Username = "";
            this.Password = "";
            this.IsActive = false;
        }

        public clsUsersBussiness(int UserID,string Username,string Password,bool IsActive,
            int PersonID, string NationalNo, string FirstName, string SecondName, string ThirdName, string LastName,
            DateTime DateOfBirth, int Gendor, string Address, string Phone, string Email, int NationalityCountryID,
            string ImagePath)
            :base(PersonID,NationalNo,FirstName,SecondName,ThirdName,LastName,DateOfBirth,
                 Gendor,Address,Phone,Email,NationalityCountryID,ImagePath)
        {
            this._Mode = enMode.Update;

            this.UserID = UserID;
            this.Username = Username;
            this.Password = Password;
            this.IsActive = IsActive;
        }

        public static clsUsersBussiness Find(string Username,string Password)
        {
            int UserID = 0;
            int PersonID = 0;
            bool IsActive = false;
            string NationalNo = "", FirstName = "", SecondName = "", ThirdName = "", LastName = "";
            DateTime DateOfBirth = DateTime.Now;
            int Gendor = 0;
            string Address = "", Phone = "", Email = "";
            int NationalityCountryID = 0;
            string ImagePath = "";

            if(clsUsersDataAccess.GetAllInfoAboutUser(ref UserID,  Username,  Password, ref IsActive,
            ref PersonID, ref NationalNo, ref FirstName, ref SecondName, ref ThirdName, ref LastName,
            ref DateOfBirth, ref Gendor, ref Address, ref Phone, ref Email, ref NationalityCountryID,
            ref ImagePath))
            {
                return new clsUsersBussiness(UserID, Username, Password, IsActive, PersonID, NationalNo,
                    FirstName, SecondName, ThirdName, LastName, DateOfBirth, Gendor, Address,
                    Phone, Email, NationalityCountryID, ImagePath);
            }
            return null;
        }

        public static clsUsersBussiness FindUsersByUserID(int UserID)
        {
            string UserName = "", Password = "";
            int PersonID = 0;
            bool IsActive = false;
            string NationalNo = "", FirstName = "", SecondName = "", ThirdName = "", LastName = "";
            DateTime DateOfBirth = DateTime.Now;
            int Gendor = 0;
            string Address = "", Phone = "", Email = "";
            int NationalityCountryID = 0;
            string ImagePath = "";

            if (clsUsersDataAccess.GetAllInfoAboutUserByUserID( UserID, ref UserName, ref Password, ref IsActive,
            ref PersonID, ref NationalNo, ref FirstName, ref SecondName, ref ThirdName, ref LastName,
            ref DateOfBirth, ref Gendor, ref Address, ref Phone, ref Email, ref NationalityCountryID,
            ref ImagePath))
            {
                return new clsUsersBussiness(UserID, UserName, Password, IsActive, PersonID, NationalNo,
                    FirstName, SecondName, ThirdName, LastName, DateOfBirth, Gendor, Address,
                    Phone, Email, NationalityCountryID, ImagePath);
            }
            return null;
        }


        public static DataTable GetAllUsers()
        {
            return clsUsersDataAccess.GetAllUsers();
        }

        public static int GetNumberOfUsers()
        {
            return clsUsersDataAccess.GetNumberOfUsers();
        }

        public static DataTable FilterUsersByUserID(string UserID)
        {
            return clsUsersDataAccess.FilterUsersByUsersID(UserID);
        }

        public static DataTable FilterUsersByPersonID(string PersonID)
        {
            return clsUsersDataAccess.FilterUsersByPersonID(PersonID);
        }

        public static DataTable FilterUsersByUserName(string UserName)
        {
            return clsUsersDataAccess.FilterUsersByUserName(UserName);
        }

        public static DataTable FilterUsersByActionation(int IsActive)
        {
            return clsUsersDataAccess.FilterUsersByActivation(IsActive);
        }

        
        public static bool IsPersonFoundInUsersTable(int PersonID)
        {
            return clsUsersDataAccess.IsPersonFoundInUsersTable(PersonID);
        }

        private bool _AddNewUser()
        {
            this.UserID = clsUsersDataAccess.AddNewUser(this.PersonID, this.Username, this.Password, this.IsActive);

            return (this.UserID != -1);
        }

        private bool _UpdateUser()
        {
            return clsUsersDataAccess.UpdateUser(this.UserID, this.PersonID, this.Username, this.Password, this.IsActive);
        }


        public static bool IsUserNameExist(string UserName)
        {
            return clsUsersDataAccess.IsUserNameExist(UserName);
        }

        public bool SaveUser()
        {
            switch(_Mode)
            {
                case enMode.AddNew:
                    {
                        if(_AddNewUser())
                        {
                            _Mode = enMode.Update;
                            return true;
                        }
                        else
                        {
                            return false;
                        }
                    }
                case enMode.Update:
                    {
                        return _UpdateUser();
                    }
            }

            return false;
        }

        public static bool DeleteUser(int UserID)
        {
            return clsUsersDataAccess.DeleteUser(UserID);
        }

        //Parameterized Constractor
       
    }
}
