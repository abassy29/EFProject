using System.Drawing;

namespace EF_Project
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            gridControl1 = new DevExpress.XtraGrid.GridControl();
            gridView1 = new DevExpress.XtraGrid.Views.Grid.GridView();
            btnAddProduct = new DevExpress.XtraEditors.SimpleButton();
            btnAddCustomer = new DevExpress.XtraEditors.SimpleButton();
            contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(components);
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            navBarControl1 = new DevExpress.XtraNavBar.NavBarControl();
            ((System.ComponentModel.ISupportInitialize)gridControl1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)navBarControl1).BeginInit();
            SuspendLayout();
            // 
            // gridControl1
            // 
            gridControl1.Dock = System.Windows.Forms.DockStyle.Bottom;
            gridControl1.EmbeddedNavigator.Margin = new System.Windows.Forms.Padding(2, 1, 2, 1);
            gridControl1.Location = new Point(0, 300);
            gridControl1.MainView = gridView1;
            gridControl1.Name = "gridControl1";
            gridControl1.Size = new Size(1195, 434);
            gridControl1.TabIndex = 0;
            gridControl1.ViewCollection.AddRange(new DevExpress.XtraGrid.Views.Base.BaseView[] { gridView1 });
            // 
            // gridView1
            // 
            gridView1.Appearance.HeaderPanel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            gridView1.Appearance.Row.Font = new Font("Segoe UI", 10F);
            gridView1.GridControl = gridControl1;
            gridView1.Name = "gridView1";
            gridView1.OptionsView.ShowGroupPanel = false;
            gridView1.RowHeight = 30;
            // 
            // btnAddProduct
            // 
            btnAddProduct.Appearance.BackColor = Color.FromArgb(0, 122, 204);
            btnAddProduct.Appearance.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAddProduct.Appearance.ForeColor = Color.White;
            btnAddProduct.Appearance.Options.UseBackColor = true;
            btnAddProduct.Appearance.Options.UseFont = true;
            btnAddProduct.Appearance.Options.UseForeColor = true;
            btnAddProduct.Cursor = System.Windows.Forms.Cursors.Hand;
            btnAddProduct.Location = new Point(1013, 66);
            btnAddProduct.Name = "btnAddProduct";
            btnAddProduct.Size = new Size(160, 45);
            btnAddProduct.TabIndex = 22;
            btnAddProduct.Text = "Add Product";
            btnAddProduct.Click += btnAddProduct_Click;
            // 
            // btnAddCustomer
            // 
            btnAddCustomer.Appearance.BackColor = Color.FromArgb(40, 167, 69);
            btnAddCustomer.Appearance.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAddCustomer.Appearance.ForeColor = Color.White;
            btnAddCustomer.Appearance.Options.UseBackColor = true;
            btnAddCustomer.Appearance.Options.UseFont = true;
            btnAddCustomer.Appearance.Options.UseForeColor = true;
            btnAddCustomer.Cursor = System.Windows.Forms.Cursors.Hand;
            btnAddCustomer.Location = new Point(1013, 0);
            btnAddCustomer.Name = "btnAddCustomer";
            btnAddCustomer.Size = new Size(160, 45);
            btnAddCustomer.TabIndex = 21;
            btnAddCustomer.Text = "Add Customer";
            btnAddCustomer.Click += btnAddCustomer_Click;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(20, 20);
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // navBarControl1
            // 
            navBarControl1.Appearance.Background.BackColor = Color.FromArgb(45, 45, 48);
            navBarControl1.Appearance.Background.Options.UseBackColor = true;
            navBarControl1.Location = new Point(0, 0);
            navBarControl1.Name = "navBarControl1";
            navBarControl1.OptionsNavPane.ExpandedWidth = 200;
            navBarControl1.Size = new Size(200, 300);
            navBarControl1.TabIndex = 20;
            navBarControl1.Click += navBarControl1_Click;
            // 
            // Form1
            // 
            Appearance.Options.UseFont = true;
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new Size(1195, 734);
            Controls.Add(navBarControl1);
            Controls.Add(btnAddCustomer);
            Controls.Add(btnAddProduct);
            Controls.Add(gridControl1);
            Font = new Font("Segoe UI", 10F);
            Name = "Form1";
            Text = "EF Project Dashboard";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)gridControl1).EndInit();
            ((System.ComponentModel.ISupportInitialize)gridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)navBarControl1).EndInit();
            ResumeLayout(false);
        }

        private DevExpress.XtraGrid.GridControl gridControl1;
        private DevExpress.XtraGrid.Views.Grid.GridView gridView1;

        private DevExpress.XtraEditors.SimpleButton btnAddProduct;
        private DevExpress.XtraEditors.SimpleButton btnAddCustomer;

        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;

        private DevExpress.XtraNavBar.NavBarControl navBarControl1;
    }
}