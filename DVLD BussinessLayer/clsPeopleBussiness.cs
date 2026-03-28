using DVLD_DataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.InteropServices;
using System.Runtime.Remoting;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_BussinessLayer
{
    public class clsPeopleBussiness
    {
         enum enMode { AddNew,Update};

         enMode _Mode;

        enum enGendor { Male=0,Female=1 };
        

        public int PersonID { set; get; }

        public string NationlaNo { set; get; }

        public string FirstName { set; get; }

        public string SecondName { set; get; }

        public string ThirdName { set; get; }

        public string LastName { set; get; }

        public DateTime DateOfBirth { set; get; }

        public int Gendor { set; get; }

        public string Address { set; get; }

        public string Phone { set; get; }

        public string Email { set; get; }

        public int NationalityCountryID { set; get; }

        public string ImagePath { set; get; }

        //public clsCountriesBussiness()
        //{
        //    FirstName = "";
        //}
        

        public clsPeopleBussiness()
        {
            _Mode = enMode.AddNew;

            PersonID = -1;
            NationlaNo = "";
            FirstName = "";
            SecondName = "";
            ThirdName = "";
            LastName = "";
            DateOfBirth = DateTime.Today.AddYears(-18);
            Gendor = (int)enGendor.Male;
            Address = "";
            Phone = "";
            Email = "";
            NationalityCountryID = 169;
            ImagePath = "";

        }


        public clsPeopleBussiness(int PersonID,string NationalNo,string FirstName,string SecondName,string ThirdName,string LastName,
            DateTime DateOfBirth,int Gendor,string Address,string Phone,string Email,int NationalityCountryID,
            string ImagePath)
        {
            _Mode = enMode.Update;

            this.PersonID = PersonID;
            this.NationlaNo = NationalNo;
            this.FirstName = FirstName;
            this.SecondName = SecondName;
            this.ThirdName = ThirdName;
            this.LastName = LastName;
            this.DateOfBirth = DateOfBirth;
            this.Gendor = Gendor;
            this.Address = Address;
            this.Phone = Phone;
            this.Email = Email;
            this.NationalityCountryID = NationalityCountryID;
            this.ImagePath = ImagePath;

        }

        public static clsPeopleBussiness Find(int PersonID)
        {
            string NationalNo="",FirstName = "", SecondName = "", ThirdName = "", LastName = "";
            DateTime DateOfBirth = DateTime.Now;
            int Gendor = 0;
            string Address = "", Phone = "", Email = "";
            int NationalityCountryID = 0;
            string ImagePath = "";


            if(clsPeopleDataAccess.GetPeronsInfoByPersonID(PersonID,ref NationalNo, ref FirstName, ref SecondName, ref ThirdName,
                ref LastName, ref DateOfBirth
                , ref Gendor, ref Address, ref Phone, ref Email, ref NationalityCountryID, ref ImagePath))
            {
                return new clsPeopleBussiness(PersonID, NationalNo, FirstName, SecondName, ThirdName, LastName,
                    DateOfBirth, Gendor, Address, Phone, Email, NationalityCountryID, ImagePath);
            }
            return null;

        }

        public static clsPeopleBussiness Find(string NationalNo)
        {
            int PersonID = 0;
            string  FirstName = "", SecondName = "", ThirdName = "", LastName = "";
            DateTime DateOfBirth = DateTime.Now;
            int Gendor = 0;
            string Address = "", Phone = "", Email = "";
            int NationalityCountryID = 0;
            string ImagePath = "";


            if (clsPeopleDataAccess.GetPeronsInfoByNationalNo(ref PersonID,  NationalNo, ref FirstName, ref SecondName, ref ThirdName,
                ref LastName, ref DateOfBirth
                , ref Gendor, ref Address, ref Phone, ref Email, ref NationalityCountryID, ref ImagePath))
            {
                return new clsPeopleBussiness(PersonID, NationalNo, FirstName, SecondName, ThirdName, LastName,
                    DateOfBirth, Gendor, Address, Phone, Email, NationalityCountryID, ImagePath);
            }
            return null;
        }


      public static DataTable GetAllPeople()
        {
            return clsPeopleDataAccess.GetAllPeople();
        }

        public static DataTable FilterPeopleByPersonID(string PersonID)
        {
            return clsPeopleDataAccess.FilterPeopleByPersonID(PersonID);
        }

        public static DataTable FilterPeopleByNationalNo(string NationalNo)
        {
            return clsPeopleDataAccess.FilterPeopleByNationalNo(NationalNo);
        }

        public static DataTable FilterPeopleByFirstName(string FirstName)
        {
            return clsPeopleDataAccess.FilterPeopleByFirstName(FirstName);
        }

        public static DataTable FilterPeopleBySecondName(string SecondName)
        {
            return clsPeopleDataAccess.FilterPeopleBySecondName(SecondName);
        }

        public static DataTable FilterPeopleByThirdName(string ThirdName)
        {
            return clsPeopleDataAccess.FilterPeopleByThirdName(ThirdName);
        }

        public static DataTable FilterPeopleByLastName(string LastName)
        {
            return clsPeopleDataAccess.FilterPeopleByLastName(LastName);
        }


        public static DataTable FilterPeopleByNationality(string Nationaliyt)
        {
            return clsPeopleDataAccess.FilterPeopleByNationality(Nationaliyt);
        }

        public static DataTable FilterPeopleByGendor(string Gendor)
        {
            return clsPeopleDataAccess.FilterPeopleByGendor(Gendor);
        }

        public static DataTable FiltePeopleByPhone(string Phone)
        {
            return clsPeopleDataAccess.FilterPeopleByPhone(Phone);
        }

        public static DataTable FilterPeopleByEmail(string Email)
        {
            return clsPeopleDataAccess.FilterPeopleByEmail(Email);
        }

        private bool _AddNewPerson()
        {
            this.PersonID = clsPeopleDataAccess.AddNewPerson(this.NationlaNo, this.FirstName, this.SecondName
                , this.ThirdName, this.LastName, this.DateOfBirth, this.Gendor, this.Address,
                this.Phone, this.Email, this.NationalityCountryID, this.ImagePath);

            return (this.PersonID != -1);
        }

        private bool _UpdatePerson()
        {
            return clsPeopleDataAccess.UpdatePerson(this.PersonID, this.NationlaNo, this.FirstName, this.SecondName
                , this.ThirdName, this.LastName, this.DateOfBirth, this.Gendor, this.Address,
                this.Phone, this.Email, this.NationalityCountryID, this.ImagePath);
        }

        public bool Save()
        {
            switch(_Mode)
            {
                case enMode.AddNew:
                    {
                        if(_AddNewPerson())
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
                        return _UpdatePerson();
                    }
            }
            return false;
        }

        public static bool DeletePerson(int PersonID)
        {
            return clsPeopleDataAccess.DeletePerson(PersonID);
        }
        public static int GetNumberOfPeople()
        {
            return clsPeopleDataAccess.GetNumberOfPeople();
        }

        public static bool IsNationalNumberExist(string NationalNumber)
        {
            return clsPeopleDataAccess.IsNationalNumberIsExist(NationalNumber);
        }

       public static void DeletePictureIsNotFoundInDataBase()
        {
            clsPeopleDataAccess.DeletePictureIsNotFoundInDatabase();
        }

    }
}
