using DVLD_BussinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD
{
    public partial class UserDetails : Form
    {
        int _UserID;

        public UserDetails(int UserID)
        {
            InitializeComponent();
            _UserID = UserID;
        }

        private void GetUserByUserID()
        {
            GlobalVariable._User = clsUsersBussiness.FindUsersByUserID(_UserID);
        }


        private void _LoadPersonInformation()
        {
            // ctrlUserInformation1.ctrlPersonInformation.PersonID = GlobalVariable._User.PersonID.ToString();

            ctrlUserInformation1.ctrlPersonInformation.PersonID = GlobalVariable._User.PersonID.ToString();
            ctrlUserInformation1.ctrlPersonInformation.Name = GlobalVariable._User.FirstName +
                " " + GlobalVariable._User.SecondName + " " +
                GlobalVariable._User.ThirdName + " " +
                GlobalVariable._User.LastName;

            ctrlUserInformation1.ctrlPersonInformation.NationalNo = GlobalVariable._User.NationlaNo;
            if (GlobalVariable._User.Gendor == 0)
            {
                ctrlUserInformation1.ctrlPersonInformation.Gendor = "Male";
            }
            else
            {
                ctrlUserInformation1.ctrlPersonInformation.Gendor = "Female";

            }

            ctrlUserInformation1.ctrlPersonInformation.Email = GlobalVariable._User.Email;
            ctrlUserInformation1.ctrlPersonInformation.Address = GlobalVariable._User.Address;
            ctrlUserInformation1.ctrlPersonInformation.DateOfBirth = GlobalVariable._User.DateOfBirth.ToShortDateString();
            ctrlUserInformation1.ctrlPersonInformation.Phone = GlobalVariable._User.Phone;
            //ctrlPersonInformation1.Country=GlobalVariable._Person.

            if (GlobalVariable._User.ImagePath != "")
            {
                ctrlUserInformation1.ctrlPersonInformation.ImagePath = GlobalVariable._User.ImagePath;
            }
            else
            {
                if (GlobalVariable._User.Gendor == 0)
                {
                    ctrlUserInformation1.ctrlPersonInformation.ImagePath = GlobalVariable._MalePath;
                }
                else
                {
                    ctrlUserInformation1.ctrlPersonInformation.ImagePath = GlobalVariable._FemalePath;
                }
            }



            ctrlUserInformation1.ctrlPersonInformation.Country = GlobalVariable.Countries[GlobalVariable._User.NationalityCountryID - 1];


        }

        private void _LoadUserInformation()
        {
            ctrlUserInformation1.UserID = GlobalVariable._User.UserID.ToString();
            ctrlUserInformation1.UserName = GlobalVariable._User.Username;
            
            if(GlobalVariable._User.IsActive)
            {
                ctrlUserInformation1.IsActive = "Yes";
                ctrlUserInformation1.TextColor =  Color.Green;
            }
            else
            {
                ctrlUserInformation1.IsActive = "No";
                ctrlUserInformation1.TextColor = Color.Red;
            }
        }
        

        private void UserDetails_Load(object sender, EventArgs e)
        {
            GetUserByUserID();
            if(GlobalVariable._User!=null)
            {
                _LoadPersonInformation();
                _LoadUserInformation();
            }

            GlobalVariable._Person = clsPeopleBussiness.Find(GlobalVariable._User.PersonID);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            GlobalVariable._Person = null;
            GlobalVariable._User = null;
            this.Close();
        }

        private void ctrlUserInformation1_Load(object sender, EventArgs e)
        {

        }
    }
}
