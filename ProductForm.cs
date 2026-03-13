using DevExpress.XtraEditors;
using EFProjectFinal.Data.Context;
using EF_Project.Model;
using System;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Linq;

namespace EF_Project
{
    public partial class ProductForm : XtraForm
    {
        private readonly MyDbContext _db = new MyDbContext();
        private readonly Guid? _productId;

        public ProductForm(Guid? productId = null)
        {
            InitializeComponent();

            _productId = productId;
            this.Load += ProductForm_Load;
        }

        private void ProductForm_Load(object sender, EventArgs e)
        {
            if (_productId != null)
            {
                // Load existing product
                var product = _db.Products.FirstOrDefault(p => p.Id == _productId);
                if (product != null)
                {
                    txtId.Text = product.Id.ToString();
                    txtName.Text = product.Name;
                    txtVendor.Text = product.Vendor;
                    txtDescription.Text = product.PdtDescription;
                    txtScale.Text = product.Scale.ToString();
                    txtQtyInStock.Text = product.QtyInStock.ToString();
                    txtBuyPrice.Text = product.BuyPrice.ToString();
                    txtMSRP.Text = product.MSRP;
                }
            }
        }



        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (_productId.HasValue)
                {
                    // Update existing
                    var product = _db.Products.FirstOrDefault(p => p.Id == _productId);
                    if (product != null)
                    {
                        product.Name = txtName.Text.Trim();
                        product.Vendor = txtVendor.Text.Trim();
                        product.PdtDescription = txtDescription.Text.Trim();
                        product.Scale = int.Parse(txtScale.Text);
                        product.QtyInStock = int.Parse(txtQtyInStock.Text);
                        product.BuyPrice = decimal.Parse(txtBuyPrice.Text);
                        product.MSRP = txtMSRP.Text.Trim();
                    }
                }
                else
                {
                    // Add new
                    var product = new Product
                    {
                        Name = txtName.Text.Trim(),
                        Vendor = txtVendor.Text.Trim(),
                        PdtDescription = txtDescription.Text.Trim(),
                        Scale = int.Parse(txtScale.Text),
                        QtyInStock = int.Parse(txtQtyInStock.Text),
                        BuyPrice = decimal.Parse(txtBuyPrice.Text),
                        MSRP = txtMSRP.Text.Trim(),
                        ProductLineId = Guid.Parse("11111111-1111-1111-1111-111111111111")

                    };
                    _db.Products.Add(product);
                }

                _db.SaveChanges();

                MessageBox.Show("Product saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var product = _db.Products.FirstOrDefault(p => p.Id == _productId);
            _db.Products.Remove(product);
            _db.SaveChanges();
            MessageBox.Show("Product deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}