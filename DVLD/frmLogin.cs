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
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void RememberMe()
        {
            if(checkBoxRememberME.Checked)
            {
                Properties.Settings.Default.UserName = textBoxUsername.Text;
                Properties.Settings.Default.Password = textBoxPassword.Text;
            }
            else
            {
                Properties.Settings.Default.UserName = null;
                Properties.Settings.Default.Password = null;
            }

            Properties.Settings.Default.Save();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            GlobalVariable._CurrentUser = clsUsersBussiness.Find(textBoxUsername.Text, textBoxPassword.Text);

            if(GlobalVariable._CurrentUser!=null)
            {
                if(GlobalVariable._CurrentUser.IsActive)
                {
                    RememberMe();

                    Form1 Form = new Form1();
                    this.Hide();
                    Form.ShowDialog();
                    this.Close();

                    

                }
                else
                {
                    MessageBox.Show("Your Account Is Deactiveted Contact Your Admin.", "Active", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show("Invalid Username/Password.", "Wrong Credintials", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {

            


            if (Properties.Settings.Default.UserName!="")
            {
                checkBoxRememberME.Checked = true;
            }

            textBoxUsername.Text = Properties.Settings.Default.UserName;
            textBoxPassword.Text = Properties.Settings.Default.Password;
        }
    }
}
