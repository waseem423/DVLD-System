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
    public partial class frmManagePeople : Form
    {

      public enum enFilter
        {
            None=0,
            PersonID=1,
            NationalNo=2,
            FirstName=3,
            SecondName=4,
            ThirdName=5,
            LastName=6,
            Nationality=7,
            Gendor=8,
            Phone=9,
            Eamil=10
        }

        enFilter _Filter;

        public enum enMode { AddNew,Update};

        enMode Mode;

        public frmManagePeople()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void _LoadData()
        {
            
            
            DGVPeople.DataSource = clsPeopleBussiness.GetAllPeople();
            
            lblRecord.Text = clsPeopleBussiness.GetNumberOfPeople().ToString();
            
            _Filter = enFilter.None;
            
            comboBoxToFilter.SelectedIndex = (int)_Filter;
            
            
        }

        private void frmManagePeople_Load(object sender, EventArgs e)
        {
            _LoadData();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            AddEditPerson Form = new AddEditPerson(-1);
            Form.ShowDialog();
            _LoadData();
        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Person_Details PersonDetails = new Person_Details((int)DGVPeople.CurrentRow.Cells[0].Value);
            PersonDetails.ShowDialog();
            _LoadData();

        }

        private void addNewPersonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AddEditPerson Form = new AddEditPerson(-1);
            Form.ShowDialog();
            _LoadData();

        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {

            AddEditPerson Form = new AddEditPerson((int)DGVPeople.CurrentRow.Cells[0].Value);
            Form.ShowDialog();
            _LoadData();
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //MessageBox.Show("This Code Dose not Emlemented yet.");

            int PersonID = (int)DGVPeople.CurrentRow.Cells[0].Value;

            if (MessageBox.Show("Are You Sure You Want To Delete Person With ID ["+ (PersonID).ToString()+"] ? ","Delte",
                MessageBoxButtons.YesNoCancel)==DialogResult.Yes)
            {
                if(clsPeopleBussiness.DeletePerson(PersonID))
                {
                    MessageBox.Show("Person Deleted Successfully", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _LoadData();
                    clsPeopleBussiness.DeletePictureIsNotFoundInDataBase();
                }
                else
                {
                    MessageBox.Show("Person Was Not Deleted Because It Has Data Linked To It.", 
                        "Delete", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Person Was Not Deleted", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

        }

        private void sendEmailToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This Code Dose not Emlemented yet.");

        }

        private void phoneCallToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This Code Dose not Emlemented yet.");

        }


        private void FilterByPersonID()
        {
            DGVPeople.DataSource = clsPeopleBussiness.FilterPeopleByPersonID(textBox1.Text);
            lblRecord.Text = DGVPeople.Rows.Count.ToString();
        }

        private void FilterByNationalNo()
        {
            DGVPeople.DataSource = clsPeopleBussiness.FilterPeopleByNationalNo(textBox1.Text);
            lblRecord.Text = DGVPeople.Rows.Count.ToString();

        }

        private void FilterByFirstName()
        {
            DGVPeople.DataSource = clsPeopleBussiness.FilterPeopleByFirstName(textBox1.Text);
            lblRecord.Text = DGVPeople.Rows.Count.ToString();

        }
        private void FilterBySecondName()
        {
            DGVPeople.DataSource = clsPeopleBussiness.FilterPeopleBySecondName(textBox1.Text);
            lblRecord.Text = DGVPeople.Rows.Count.ToString();

        }
        private void FilterByThirdName()
        {
            DGVPeople.DataSource = clsPeopleBussiness.FilterPeopleByThirdName(textBox1.Text);
            lblRecord.Text = DGVPeople.Rows.Count.ToString();

        }
        private void FilterByLastName()
        {
            DGVPeople.DataSource = clsPeopleBussiness.FilterPeopleByLastName(textBox1.Text);
            lblRecord.Text = DGVPeople.Rows.Count.ToString();

        }
        private void FilterByNationality()
        {
            DGVPeople.DataSource = clsPeopleBussiness.FilterPeopleByNationality(textBox1.Text);
            lblRecord.Text = DGVPeople.Rows.Count.ToString();

        }
        private void FilterByGendor()
        {
            DGVPeople.DataSource = clsPeopleBussiness.FilterPeopleByGendor(textBox1.Text);
            lblRecord.Text = DGVPeople.Rows.Count.ToString();

        }
        private void FilterByPhone()
        {
            DGVPeople.DataSource = clsPeopleBussiness.FiltePeopleByPhone(textBox1.Text);
            lblRecord.Text = DGVPeople.Rows.Count.ToString();

        }
        private void FilterByEmail()
        {
            DGVPeople.DataSource = clsPeopleBussiness.FilterPeopleByEmail(textBox1.Text);
            lblRecord.Text = DGVPeople.Rows.Count.ToString();

        }

        private void comboBoxToFilter_TextChanged(object sender, EventArgs e)
        {
            switch(comboBoxToFilter.SelectedIndex)
            {
                case 0:
                    _Filter = enFilter.None;
                    textBox1.Visible = false;
                    break;

                case 1:
                    _Filter = enFilter.PersonID;
                    textBox1.Visible = true;
                    break;

                case 2:
                    _Filter = enFilter.NationalNo;
                    textBox1.Visible = true;
                    break;

                case 3:
                    _Filter = enFilter.FirstName;
                    textBox1.Visible = true;
                    break;

                case 4:
                    _Filter = enFilter.SecondName;
                    textBox1.Visible = true;
                    break;

                case 5:
                    _Filter = enFilter.ThirdName;
                    textBox1.Visible = true;
                    break;

                case 6:
                    _Filter = enFilter.LastName;
                    textBox1.Visible = true;
                    break;

                case 7:
                    _Filter = enFilter.Nationality;
                    textBox1.Visible = true;
                    break;

                case 8:
                    _Filter = enFilter.Gendor;
                    textBox1.Visible = true;
                    break;

                case 9:
                    _Filter = enFilter.Phone;
                    textBox1.Visible = true;
                    break;

                case 10:
                    _Filter = enFilter.Eamil;
                    textBox1.Visible = true;
                    break;

                default:
                    _Filter = enFilter.PersonID;
                    textBox1.Visible = true;
                    break;

            }

            textBox1.Focus();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            switch(_Filter)
            {
                case enFilter.PersonID:
                    FilterByPersonID();
                    break;

                case enFilter.NationalNo:
                    FilterByNationalNo();
                    break;

                case enFilter.FirstName:
                    FilterByFirstName();
                    break;

                case enFilter.SecondName:
                    FilterBySecondName();
                    break;

                case enFilter.ThirdName:
                    FilterByThirdName();
                    break;

                case enFilter.LastName:
                    FilterByLastName();
                    break;

                case enFilter.Nationality:
                    FilterByNationality();
                    break;

                case enFilter.Gendor:
                    FilterByGendor();
                    break;

                case enFilter.Phone:
                    FilterByPhone();
                    break;

                case enFilter.Eamil:
                    FilterByEmail();
                    break;

                default:
                    FilterByPersonID();
                    break;


            }
        }


    }
}
