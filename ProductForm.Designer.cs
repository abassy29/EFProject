namespace EF_Project
{
    partial class ProductForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtId = new System.Windows.Forms.TextBox();
            txtName = new System.Windows.Forms.TextBox();
            txtVendor = new System.Windows.Forms.TextBox();
            txtDescription = new System.Windows.Forms.TextBox();
            txtScale = new System.Windows.Forms.TextBox();
            txtQtyInStock = new System.Windows.Forms.TextBox();
            txtBuyPrice = new System.Windows.Forms.TextBox();
            txtMSRP = new System.Windows.Forms.TextBox();
            btnSave = new DevExpress.XtraEditors.SimpleButton();
            id = new DevExpress.XtraEditors.LabelControl();
            labelControl1 = new DevExpress.XtraEditors.LabelControl();
            labelControl2 = new DevExpress.XtraEditors.LabelControl();
            labelControl3 = new DevExpress.XtraEditors.LabelControl();
            labelControl4 = new DevExpress.XtraEditors.LabelControl();
            labelControl5 = new DevExpress.XtraEditors.LabelControl();
            labelControl6 = new DevExpress.XtraEditors.LabelControl();
            labelControl7 = new DevExpress.XtraEditors.LabelControl();
            btnDelete = new DevExpress.XtraEditors.SimpleButton();
            labelControl8 = new DevExpress.XtraEditors.LabelControl();
            SuspendLayout();
            // 
            // txtId
            // 
            txtId.Enabled = false;
            txtId.Location = new System.Drawing.Point(92, 59);
            txtId.Name = "txtId";
            txtId.Size = new System.Drawing.Size(139, 23);
            txtId.TabIndex = 0;
            txtId.TextChanged += textBox1_TextChanged;
            // 
            // txtName
            // 
            txtName.Location = new System.Drawing.Point(92, 98);
            txtName.Name = "txtName";
            txtName.Size = new System.Drawing.Size(139, 23);
            txtName.TabIndex = 1;
            // 
            // txtVendor
            // 
            txtVendor.Location = new System.Drawing.Point(92, 137);
            txtVendor.Name = "txtVendor";
            txtVendor.Size = new System.Drawing.Size(139, 23);
            txtVendor.TabIndex = 2;
            // 
            // txtDescription
            // 
            txtDescription.Location = new System.Drawing.Point(92, 178);
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new System.Drawing.Size(139, 23);
            txtDescription.TabIndex = 3;
            // 
            // txtScale
            // 
            txtScale.Location = new System.Drawing.Point(92, 219);
            txtScale.Name = "txtScale";
            txtScale.Size = new System.Drawing.Size(139, 23);
            txtScale.TabIndex = 4;
            // 
            // txtQtyInStock
            // 
            txtQtyInStock.Location = new System.Drawing.Point(92, 259);
            txtQtyInStock.Name = "txtQtyInStock";
            txtQtyInStock.Size = new System.Drawing.Size(139, 23);
            txtQtyInStock.TabIndex = 5;
            // 
            // txtBuyPrice
            // 
            txtBuyPrice.Location = new System.Drawing.Point(92, 301);
            txtBuyPrice.Name = "txtBuyPrice";
            txtBuyPrice.Size = new System.Drawing.Size(139, 23);
            txtBuyPrice.TabIndex = 6;
            // 
            // txtMSRP
            // 
            txtMSRP.Location = new System.Drawing.Point(92, 347);
            txtMSRP.Name = "txtMSRP";
            txtMSRP.Size = new System.Drawing.Size(139, 23);
            txtMSRP.TabIndex = 7;
            // 
            // btnSave
            // 
            btnSave.Appearance.ForeColor = System.Drawing.Color.FromArgb(0, 192, 0);
            btnSave.Appearance.Options.UseForeColor = true;
            btnSave.Location = new System.Drawing.Point(17, 408);
            btnSave.Name = "btnSave";
            btnSave.Size = new System.Drawing.Size(118, 36);
            btnSave.TabIndex = 8;
            btnSave.Text = "save";
            btnSave.Click += btnSave_Click;
            // 
            // id
            // 
            id.Location = new System.Drawing.Point(17, 59);
            id.Name = "id";
            id.Size = new System.Drawing.Size(10, 16);
            id.TabIndex = 9;
            id.Text = "id";
            // 
            // labelControl1
            // 
            labelControl1.Location = new System.Drawing.Point(17, 144);
            labelControl1.Name = "labelControl1";
            labelControl1.Size = new System.Drawing.Size(39, 16);
            labelControl1.TabIndex = 10;
            labelControl1.Text = "vendor";
            // 
            // labelControl2
            // 
            labelControl2.Location = new System.Drawing.Point(17, 185);
            labelControl2.Name = "labelControl2";
            labelControl2.Size = new System.Drawing.Size(63, 16);
            labelControl2.TabIndex = 11;
            labelControl2.Text = "Description";
            // 
            // labelControl3
            // 
            labelControl3.Location = new System.Drawing.Point(17, 222);
            labelControl3.Name = "labelControl3";
            labelControl3.Size = new System.Drawing.Size(31, 16);
            labelControl3.TabIndex = 12;
            labelControl3.Text = "Scale";
            // 
            // labelControl4
            // 
            labelControl4.Location = new System.Drawing.Point(17, 262);
            labelControl4.Name = "labelControl4";
            labelControl4.Size = new System.Drawing.Size(29, 16);
            labelControl4.TabIndex = 13;
            labelControl4.Text = "stock";
            // 
            // labelControl5
            // 
            labelControl5.Location = new System.Drawing.Point(17, 304);
            labelControl5.Name = "labelControl5";
            labelControl5.Size = new System.Drawing.Size(28, 16);
            labelControl5.TabIndex = 14;
            labelControl5.Text = "price";
            // 
            // labelControl6
            // 
            labelControl6.Location = new System.Drawing.Point(17, 350);
            labelControl6.Name = "labelControl6";
            labelControl6.Size = new System.Drawing.Size(33, 16);
            labelControl6.TabIndex = 15;
            labelControl6.Text = "MSRP";
            // 
            // labelControl7
            // 
            labelControl7.Location = new System.Drawing.Point(17, 98);
            labelControl7.Name = "labelControl7";
            labelControl7.Size = new System.Drawing.Size(32, 16);
            labelControl7.TabIndex = 16;
            labelControl7.Text = "name";
            // 
            // btnDelete
            // 
            btnDelete.Appearance.ForeColor = System.Drawing.Color.Red;
            btnDelete.Appearance.Options.UseForeColor = true;
            btnDelete.Location = new System.Drawing.Point(187, 408);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new System.Drawing.Size(118, 36);
            btnDelete.TabIndex = 17;
            btnDelete.Text = "delete";
            btnDelete.Click += btnDelete_Click;
            // 
            // labelControl8
            // 
            labelControl8.Appearance.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            labelControl8.Appearance.ForeColor = System.Drawing.Color.ForestGreen;
            labelControl8.Appearance.Options.UseFont = true;
            labelControl8.Appearance.Options.UseForeColor = true;
            labelControl8.Location = new System.Drawing.Point(17, 12);
            labelControl8.Name = "labelControl8";
            labelControl8.Size = new System.Drawing.Size(90, 28);
            labelControl8.TabIndex = 18;
            labelControl8.Text = "Product";
            // 
            // ProductForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(486, 535);
            Controls.Add(labelControl8);
            Controls.Add(btnDelete);
            Controls.Add(labelControl7);
            Controls.Add(labelControl6);
            Controls.Add(labelControl5);
            Controls.Add(labelControl4);
            Controls.Add(labelControl3);
            Controls.Add(labelControl2);
            Controls.Add(labelControl1);
            Controls.Add(id);
            Controls.Add(btnSave);
            Controls.Add(txtMSRP);
            Controls.Add(txtBuyPrice);
            Controls.Add(txtQtyInStock);
            Controls.Add(txtScale);
            Controls.Add(txtDescription);
            Controls.Add(txtVendor);
            Controls.Add(txtName);
            Controls.Add(txtId);
            Name = "ProductForm";
            Text = "ProductForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TextBox txtId;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtVendor;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.TextBox txtScale;
        private System.Windows.Forms.TextBox txtQtyInStock;
        private System.Windows.Forms.TextBox txtBuyPrice;
        private System.Windows.Forms.TextBox txtMSRP;
        private DevExpress.XtraEditors.SimpleButton btnSave;
        private DevExpress.XtraEditors.LabelControl id;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraEditors.LabelControl labelControl3;
        private DevExpress.XtraEditors.LabelControl labelControl4;
        private DevExpress.XtraEditors.LabelControl labelControl5;
        private DevExpress.XtraEditors.LabelControl labelControl6;
        private DevExpress.XtraEditors.LabelControl labelControl7;
        private DevExpress.XtraEditors.SimpleButton btnDelete;
        private DevExpress.XtraEditors.LabelControl labelControl8;
    }
}