using DVLD_BussinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http.Headers;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static DVLD.frmManagePeople;

namespace DVLD
{
    public partial class Drivers : Form
    {
        enum enFilter { None, DriverID, PersonID, NationalNo, FullName };

        enFilter _Filter;
        public Drivers()
        {
            InitializeComponent();
        }

        private void _FillDriversData()
        {
            DGVDrivers.DataSource = clsDriverBussiness.GetAllDrivers();
            lblRecord.Text = DGVDrivers.Rows.Count.ToString();

        }

        private void _Load()
        {
            _FillDriversData();
        }

        private void Drivers_Load(object sender, EventArgs e)
        {
            _Load();
        }

        //None
        //DriverID
        //PersonID
        //NationalNo
        //FullName
        private void _FilterByDriverID()
        {
            DGVDrivers.DataSource = clsDriverBussiness.FilterByDriverID(textBoxToFilter.Text);
            lblRecord.Text = DGVDrivers.Rows.Count.ToString();

        }

        private void _FilterByPersonID()
        {
            DGVDrivers.DataSource = clsDriverBussiness.FilterByPersonID(textBoxToFilter.Text);
            lblRecord.Text = DGVDrivers.Rows.Count.ToString();

        }

        private void _FilterByNationalNo()
        {
            DGVDrivers.DataSource = clsDriverBussiness.FilterByNationalNo(textBoxToFilter.Text);
            lblRecord.Text = DGVDrivers.Rows.Count.ToString();
        }

        private void  _FilterByFullName()
        {
            DGVDrivers.DataSource = clsDriverBussiness.FilterByFullName(textBoxToFilter.Text);
            lblRecord.Text = DGVDrivers.Rows.Count.ToString();
        }
        private void comboBoxToFilter_TextChanged(object sender, EventArgs e)
        {
            switch (comboBoxToFilter.SelectedIndex)
            {
                case 0:
                    _Filter = enFilter.None;
                    textBoxToFilter.Visible = false;
                    break;

                case 1:
                    _Filter = enFilter.DriverID;
                    textBoxToFilter.Visible = true;
                    textBoxToFilter.Focus();

                    break;

                case 2:
                    _Filter = enFilter.PersonID;
                    textBoxToFilter.Visible = true;
                    textBoxToFilter.Focus();

                    break;

                case 3:
                    _Filter = enFilter.NationalNo;
                    textBoxToFilter.Visible = true;
                    textBoxToFilter.Focus();

                    break;

                case 4:
                    _Filter = enFilter.FullName;
                    textBoxToFilter.Visible = true;
                    textBoxToFilter.Focus();

                    break;

                default:
                    _Filter = enFilter.None;
                    textBoxToFilter.Visible = false;

                    break;

            }
        }

        private void textBoxToFilter_TextChanged(object sender, EventArgs e)
        {
            switch (_Filter)
            {
                case enFilter.DriverID:
                    _FilterByDriverID();
                    break;

                case enFilter.PersonID:
                    _FilterByPersonID();
                    break;

                case enFilter.NationalNo:
                    _FilterByNationalNo();
                    break;

                case enFilter.FullName:
                    _FilterByFullName();
                    break;
                default:
                    _Load();
                    break;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
