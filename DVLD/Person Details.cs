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
    public partial class Person_Details : Form
    {
        int _PersonID = 0;

        public Person_Details(int PersonID)
        {
            InitializeComponent();
            _PersonID = PersonID;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void _LoadDataToForm()
        {
            ctrlPersonInformation1.PersonID = GlobalVariable._Person.PersonID.ToString();
            ctrlPersonInformation1.Name = GlobalVariable._Person.FirstName +
                " " + GlobalVariable._Person.SecondName + " " +
                GlobalVariable._Person.ThirdName + " " +
                GlobalVariable._Person.LastName;

            ctrlPersonInformation1.NationalNo = GlobalVariable._Person.NationlaNo;
            if(GlobalVariable._Person.Gendor==0)
            {
                ctrlPersonInformation1.Gendor = "Male";
            }
            else
            {
                ctrlPersonInformation1.Gendor = "Female";

            }

            ctrlPersonInformation1.Email = GlobalVariable._Person.Email;
            ctrlPersonInformation1.Address = GlobalVariable._Person.Address;
            ctrlPersonInformation1.DateOfBirth = GlobalVariable._Person.DateOfBirth.ToShortDateString();
            ctrlPersonInformation1.Phone = GlobalVariable._Person.Phone;
            //ctrlPersonInformation1.Country=GlobalVariable._Person.

            if(GlobalVariable._Person.ImagePath!="")
            {
                ctrlPersonInformation1.ImagePath = GlobalVariable._Person.ImagePath;
            }
            else
            {
                if(GlobalVariable._Person.Gendor==0)
                {
                    ctrlPersonInformation1.ImagePath = GlobalVariable._MalePath;
                }
                else
                {
                    ctrlPersonInformation1.ImagePath = GlobalVariable._FemalePath;
                }
            }



            ctrlPersonInformation1.Country = GlobalVariable.Countries[GlobalVariable._Person.NationalityCountryID - 1];



        }

        private void _Load()
        {
            GlobalVariable._Person = clsPeopleBussiness.Find(_PersonID);

            if(GlobalVariable._Person!=null)
            {
                
                _LoadDataToForm();
            }
        }

        private void Person_Details_Load(object sender, EventArgs e)
        {
            _Load();
        }
    }
}
