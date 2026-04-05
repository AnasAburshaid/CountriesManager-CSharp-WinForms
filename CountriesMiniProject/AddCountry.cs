using ConsoleBusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CountriesMiniProject
{
    public partial class AddCountry : Form
    {
        enum enMode {Update = 0,Add = 1 };

        enMode _Mode;
        int _CountryID;
        clsCountries _Country;

        private ErrorProvider _errorProvider = new ErrorProvider();
        public AddCountry( int countryid )
        {
            InitializeComponent();
            this._CountryID = countryid;
            
            if(_CountryID == -1)
                _Mode = enMode.Add;
            else
                _Mode = enMode.Update;
        }

        private bool _Error()
        {
            bool isValid = true;

            if (string.IsNullOrWhiteSpace(txtCountryName.Text))
            {
                _errorProvider.SetError(txtCountryName, "Country name is required.");
                isValid = false;
            }
            else
                _errorProvider.SetError(txtCountryName, "");

            if (string.IsNullOrWhiteSpace(txtCountryCode.Text))
            {
                _errorProvider.SetError(txtCountryCode, "Country Code is required.");
                isValid = false;
            }
            else
                _errorProvider.SetError(txtCountryCode, "");

            return isValid;
        }


        private void _LoadData()
        {
            if(_Mode  == enMode.Add)
            {
                _Country = new clsCountries();
                return;
            }

            _Country = clsCountries.Find(_CountryID);
            if (_Mode == enMode.Update)
            {
                if (_Country != null)
                {
                    lblNameHolder.Visible = false;
                    lblPhoneHolder.Visible = false;
                    lblCodeHolder.Visible = false;

                    txtCountryName.Text = _Country.CountryName;
                    txtCountryCode.Text = _Country.Code;
                    if(_Country.PhoneCode ==null)
                        txtPhoneCode.Text = "";
                    else
                        txtPhoneCode.Text = _Country.PhoneCode;

                    lblID.Text = _Country.CountryID.ToString();
                    lblMode.Text = "Updating Country";
                }
                
            }
        }

        private void _SaveData()
        {
            if (!_Error())
                return;

            _Country.CountryName = txtCountryName.Text;
            _Country.CountryID = _CountryID;
            _Country.Code = txtCountryCode.Text;
            if (string.IsNullOrWhiteSpace(txtPhoneCode.Text))
                _Country.PhoneCode = null;
            else
                _Country.PhoneCode = txtPhoneCode.Text;

            if(_Country.Save())
            {
                if (_Mode == enMode.Add)
                {
                    MessageBox.Show("Country has been added Successfully .. ");
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Country has been Updated Successfully .. ");
                    this.Close();
                }
            }
            _Mode = enMode.Update;
            lblID.Text = _Country.CountryID.ToString();
        }
        private void AddCountry_Load(object sender, EventArgs e)
        {
            _LoadData();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            _SaveData();
        }
        private void PlaceHolderRemover()
        {
            if (!string.IsNullOrEmpty(txtCountryName.Text))
                lblNameHolder.Visible = false;
            else
                lblNameHolder.Visible = true;

            if (!string.IsNullOrEmpty(txtCountryCode.Text))
                lblCodeHolder.Visible = false;
            else
                lblCodeHolder.Visible = true;

            if (!string.IsNullOrEmpty(txtPhoneCode.Text))
                lblPhoneHolder.Visible = false;
            else
                lblPhoneHolder.Visible = true;
        }

        private void txtPlaceHolder_TextChanged(object sender, EventArgs e)
        {
            PlaceHolderRemover();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
