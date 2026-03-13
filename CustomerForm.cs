using DevExpress.DataAccess.Native.Json;
using DevExpress.XtraEditors;
using EFProjectFinal.Data.Context;
using EF_Project.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace EF_Project
{
    public partial class CustomerForm : DevExpress.XtraEditors.XtraForm
    {
        private readonly MyDbContext _db = new MyDbContext();
        private readonly Guid? _customerId;

        public CustomerForm(Guid? customerId = null)
        {
            InitializeComponent();
            _customerId = customerId;
            this.Load += CustomerForm_Load;
        }
        private void CustomerForm_Load(object sender, EventArgs e)
        {
            if (_customerId != null)
            {
                // Load existing product
                var customer = _db.Customers.FirstOrDefault(p => p.Id == _customerId);
                if (customer != null)
                {
                    id.Text = customer.Id.ToString();
                    name.Text = customer.Name;
                    phone.Text = customer.Phone;
                    country.Text = customer.Country;
                    city.Text = customer.City;
                    address.Text = customer.City;
                }
            }
        }
        private void addCustomer()
        {
            string cName = name.Text.Trim();
            var names = cName.Split(" ");

            Customer newCustomer = new Customer()
            {
                Name = name.Text.Trim(),
                FirstName = names[0],
                LastName = names.Length > 1 ? names[1] : "",
                Phone = phone.Text.Trim(),
                Country = country.Text.Trim(),
                City = city.Text.Trim(),
                Address1 = address.Text.Trim(),
            };
            _db.Add(newCustomer);

        }
        private void editCustomer()
        {
            string cName = name.Text.Trim();
            var names = cName.Split(" ");

            var customer = _db.Customers.FirstOrDefault(c => c.Id == _customerId);
            if (customer != null)
            {
                customer.Name = cName;
                customer.FirstName = names[0];
                if (names.Length > 1)
                {
                    customer.LastName = names[1] ?? "";
                }
                customer.Phone = phone.Text.Trim();
                customer.Country = country.Text.Trim();
                customer.City = city.Text.Trim();
                customer.Address1 = address.Text.Trim();
            }
        }





        private void save_Click_1(object sender, EventArgs e)
        {

            if (_customerId==null)
            {
                addCustomer();

            }
            else
            {
                editCustomer();
            }
            _db.SaveChanges();
            MessageBox.Show("Product saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void delete_Click(object sender, EventArgs e)
        {
            var customer = _db.Customers.FirstOrDefault(c => c.Id == _customerId);
            if (customer != null)
            {
                _db.Customers.Remove(customer);
            }
            _db.SaveChanges();

            MessageBox.Show("Customer deleted successfully!", "delete", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void labelControl7_Click(object sender, EventArgs e)
        {

        }

        private void labelControl1_Click(object sender, EventArgs e)
        {

        }

        private void labelControl2_Click(object sender, EventArgs e)
        {

        }

        private void CustomerForm_Load_1(object sender, EventArgs e)
        {

        }
    }
}