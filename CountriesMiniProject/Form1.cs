using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using ConsoleBusinessLayer;
namespace CountriesMiniProject
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if(!string.IsNullOrEmpty(txtSearch.Text))
                lblPlaceHolder.Visible = false;
            else
                lblPlaceHolder.Visible = true;

            DataTable dt = clsCountries.GetListCountries();

            DataView Data = dt.DefaultView;

            Data.RowFilter = $"CountryName LIKE '{txtSearch.Text}%' ";

            listView1.Items.Clear();

            foreach (DataRowView row in Data)
            {
                ListViewItem item = new ListViewItem(row["countryID"].ToString());

                item.SubItems.Add(row["countryName"].ToString());
                item.SubItems.Add(row["code"].ToString().ToUpper());
                item.SubItems.Add(row["PhoneCode"].ToString());

                listView1.Items.Add(item);
            }
        }

        public void FillCountriesData()
        {
            listView1.Items.Clear();
            DataTable CountriesTable = clsCountries.GetListCountries();

            foreach(DataRow row in CountriesTable.Rows)
            {
                ListViewItem item = new ListViewItem(row["countryID"].ToString());

                item.SubItems.Add(row["countryName"].ToString());
                item.SubItems.Add(row["code"].ToString().ToUpper());
                item.SubItems.Add(row["PhoneCode"].ToString());

                listView1.Items.Add(item);
            }

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            FillCountriesData();
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(listView1.SelectedItems.Count >0)
            {
                ListViewItem SelectedItems = listView1.SelectedItems[0];

                lblCountryName.Text = SelectedItems.SubItems[1].Text;
                lblCountryCode.Text = SelectedItems.SubItems[2].Text;
                lblPhoneCode.Text = SelectedItems.SubItems[3].Text;

                lblCountryName.Visible = true;
                lblPhoneCode.Visible = true;
                lblCountryCode.Visible = true;
            }
            else
            {
                lblCountryName.Visible = false;
                lblPhoneCode.Visible   = false;
                lblCountryCode.Visible = false;
            }
        }

       
        private void btnAddNew_Click(object sender, EventArgs e)
        {
            Form form2 = new AddCountry(-1);
            form2.ShowDialog();
            FillCountriesData();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if(listView1.SelectedItems.Count >0)
            {
                int SelectedID = int.Parse(listView1.SelectedItems[0].Text);

                Form frm = new AddCountry(SelectedID);
                frm.ShowDialog();
                FillCountriesData();
            }
            else
            {
                MessageBox.Show("Please Choose a country to modify","Warning",MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {

            if (listView1.SelectedItems.Count > 0)
            {
                int SelectedID = int.Parse(listView1.SelectedItems[0].Text);
                if (MessageBox.Show("Are you sure you want to delete Country " +
               "with id = [" + SelectedID + "] ?", "Delete Country",
               MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    clsCountries.deleteCountry(SelectedID);
                    MessageBox.Show("Country has been delete successfully");
                    FillCountriesData();
                }
            }
            else
            {
                MessageBox.Show("Please Choose a country to Delete", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
        }

       
    }
}
