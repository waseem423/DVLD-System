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
    public partial class frmManageUsers : Form
    {

        enum enFilter { None,UserID,PersonID,UserName,IsActive};

        enFilter _Filter;

        

        public frmManageUsers()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();

        }

        private void _MakeIsActiveChebox()
        {
            // تحويل العمود IsActive إلى CheckBox
            if (DGVUsers.Columns.Contains("IsActive"))
            {
                int colIndex = DGVUsers.Columns["IsActive"].Index;
                DGVUsers.Columns.RemoveAt(colIndex);

                DataGridViewCheckBoxColumn chk = new DataGridViewCheckBoxColumn();
                chk.HeaderText = "Active?";
                chk.Name = "IsActive";
                chk.DataPropertyName = "IsActive"; // يربطه بالداتا
                chk.TrueValue = 1;
                chk.FalseValue = 0;
                chk.ThreeState = false;

                DGVUsers.Columns.Insert(colIndex, chk);
            }
        }

        private void _Load()
        {
            DGVUsers.DataSource = clsUsersBussiness.GetAllUsers();

            _MakeIsActiveChebox();

            lblRecord.Text = clsUsersBussiness.GetNumberOfUsers().ToString();
        }

        private void frmManageUsers_Load(object sender, EventArgs e)
        {
            _Load();
        }


        private void _FilterUserByUserID()
        {
            DGVUsers.DataSource = clsUsersBussiness.FilterUsersByUserID(textBoxToFilter.Text);
            _MakeIsActiveChebox();
            lblRecord.Text = DGVUsers.Rows.Count.ToString();
        }

        private void _FilterUsersByPersonID()
        {
            DGVUsers.DataSource = clsUsersBussiness.FilterUsersByPersonID(textBoxToFilter.Text);
            _MakeIsActiveChebox();
            lblRecord.Text = DGVUsers.Rows.Count.ToString();

        }

        private void _FilterUserByUserName()
        {
            DGVUsers.DataSource = clsUsersBussiness.FilterUsersByUserName(textBoxToFilter.Text);
            _MakeIsActiveChebox();
            lblRecord.Text = DGVUsers.Rows.Count.ToString();

        }

        private void _FilterUsersByActivation(int Number)
        {
            DGVUsers.DataSource = clsUsersBussiness.FilterUsersByActionation(Number);
            _MakeIsActiveChebox();
            lblRecord.Text = DGVUsers.Rows.Count.ToString();

        }


        private void comboBoxToFilter_TextChanged(object sender, EventArgs e)
        {
            switch(comboBoxToFilter.SelectedIndex)
            {
                case 0:
                    _Filter = enFilter.None;
                    textBoxToFilter.Visible = false;
                    comboBoxToActive.Visible = false;
                    break;

                case 1:
                    _Filter = enFilter.UserID;
                    textBoxToFilter.Visible = true;
                    comboBoxToActive.Visible = false;
                    break;

                case 2:
                    _Filter = enFilter.PersonID;
                    textBoxToFilter.Visible = true;
                    comboBoxToActive.Visible = false;
                    break;

                case 3:
                    _Filter = enFilter.UserName;
                    textBoxToFilter.Visible = true;
                    comboBoxToActive.Visible = false;
                    break;

                case 4:
                    _Filter = enFilter.IsActive;
                    textBoxToFilter.Visible = false;
                    comboBoxToActive.Visible = true;
                    break;

                default:
                    _Filter = enFilter.None;
                    textBoxToFilter.Visible = false;
                    comboBoxToActive.Visible = false;
                    break;

            }
        }

        private void textBoxToFilter_TextChanged(object sender, EventArgs e)
        {
            switch(_Filter)
            {
                case enFilter.UserID:
                    _FilterUserByUserID();
                    break;

                case enFilter.PersonID:
                    _FilterUsersByPersonID();
                    break;

                case enFilter.UserName:
                    _FilterUserByUserName();
                    break;
            }
        }

        private void comboBoxToActive_TextChanged(object sender, EventArgs e)
        {
            switch(comboBoxToActive.SelectedIndex)
            {
                case 0:
                    _Load();
                    break;

                case 1:

                    _FilterUsersByActivation(1);
                    break;

                case 2:
                    _FilterUsersByActivation(0);
                    break;

            }
        }

        private void btnAddNewUser_Click(object sender, EventArgs e)
        {
            frmAddEditUser AddNewUser = new frmAddEditUser(-1);
            AddNewUser.ShowDialog();
            _Load();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddEditUser UpdateUser = new frmAddEditUser((int)DGVUsers.CurrentRow.Cells[0].Value);
            UpdateUser.ShowDialog();
            _Load();
        }

        private void addNewUserToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddEditUser AddNewUser = new frmAddEditUser(-1);
            AddNewUser.ShowDialog();
            _Load();
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int UserID = (int)DGVUsers.CurrentRow.Cells[0].Value;

            if (MessageBox.Show("Are You Sure You Want To Delete User With UserID = ["+UserID+"] ? ","Delete",
                MessageBoxButtons.YesNoCancel,MessageBoxIcon.Warning)==DialogResult.Yes)
            {
                if(clsUsersBussiness.DeleteUser(UserID))
                {
                    MessageBox.Show("User Deleted Successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _Load();
                }
                else
                {
                    MessageBox.Show("User Was Not Deleted Because It Has Data Linked To It"
                        , "Faild", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UserDetails User = new UserDetails((int)DGVUsers.CurrentRow.Cells[0].Value);
            User.ShowDialog();
        }

        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmChangePassword ChangePass = new frmChangePassword((int)DGVUsers.CurrentRow.Cells[0].Value);
            ChangePass.ShowDialog();
            _Load();
        }
    }
}
