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
    public partial class AddEditPerson : Form
    {
        

        int _PerosnID = 0;

        enum enMode { AddNew,Update};
        enMode Mode;


        public AddEditPerson(int PersonID)
        {
            InitializeComponent();

            _PerosnID = PersonID;

            if(_PerosnID==-1)
            {
                Mode = enMode.AddNew;
                lblMode.Text = "Add New Perosn";

                GlobalVariable._Person = new clsPeopleBussiness();

                
            }
            else
            {
                Mode = enMode.Update;
                lblMode.Text = "Update Person";

                GlobalVariable._Person = clsPeopleBussiness.Find(_PerosnID);

                if (GlobalVariable._Person != null)
                {
                    lblPersonID.Text = GlobalVariable._Person.PersonID.ToString();
                    lblNationalNo.Text = GlobalVariable._Person.NationlaNo;

                }
            }

        }



        private void _Load()
        {
            if(Mode==enMode.AddNew)
                ctrlPerson1.SelectedIndex = 169 - 1;
        }

        private void ctrlPerson1_Load(object sender, EventArgs e)
        {
            
        }

        private void AddEditPerson_Load(object sender, EventArgs e)
        {
            _Load();
        }
    }
}
