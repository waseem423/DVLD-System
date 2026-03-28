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
    public partial class ctrlUserInformation : UserControl
    {
        public ctrlUserInformation()
        {
            InitializeComponent();
        }

        //public string Country
        //{
        //    set { lblCountry.Text = value; }
        //    get { return lblCountry.Text; }
        //}

        public string UserID
        {
            set { lblUserID.Text = value; }
            get { return lblUserID.Text; }
        }

        public string UserName
        {
            set { lblUserName.Text = value; }
            get { return lblUserName.Text; }
        }

        public string IsActive
        {
            set { lblIsActive.Text = value; }
            get { return lblIsActive.Text; }
        }
        
        public ctrlPersonInformation ctrlPersonInformation
        {
            set { ctrlPersonInformation1 = value; }
            get { return ctrlPersonInformation1; }
        }


        public Color TextColor
        {
            get { return lblIsActive.ForeColor; }
            set { lblIsActive.ForeColor = value; }
        }

        private void ctrlPersonInformation1_Load(object sender, EventArgs e)
        {

        }
    }
}
