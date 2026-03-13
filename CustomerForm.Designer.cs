namespace EF_Project
{
    partial class CustomerForm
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
            delete = new DevExpress.XtraEditors.SimpleButton();
            labelControl7 = new DevExpress.XtraEditors.LabelControl();
            save = new DevExpress.XtraEditors.SimpleButton();
            labelControl6 = new DevExpress.XtraEditors.LabelControl();
            labelControl5 = new DevExpress.XtraEditors.LabelControl();
            labelControl4 = new DevExpress.XtraEditors.LabelControl();
            labelControl3 = new DevExpress.XtraEditors.LabelControl();
            labelControl2 = new DevExpress.XtraEditors.LabelControl();
            labelControl1 = new DevExpress.XtraEditors.LabelControl();
            city = new DevExpress.XtraEditors.TextEdit();
            country = new DevExpress.XtraEditors.TextEdit();
            address = new DevExpress.XtraEditors.TextEdit();
            phone = new DevExpress.XtraEditors.TextEdit();
            name = new DevExpress.XtraEditors.TextEdit();
            id = new DevExpress.XtraEditors.TextEdit();
            ((System.ComponentModel.ISupportInitialize)city.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)country.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)address.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)phone.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)name.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)id.Properties).BeginInit();
            SuspendLayout();
            // 
            // delete
            // 
            delete.Appearance.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            delete.Appearance.ForeColor = System.Drawing.Color.Red;
            delete.Appearance.Options.UseFont = true;
            delete.Appearance.Options.UseForeColor = true;
            delete.Cursor = System.Windows.Forms.Cursors.Hand;
            delete.Location = new System.Drawing.Point(176, 375);
            delete.Name = "delete";
            delete.Size = new System.Drawing.Size(89, 29);
            delete.TabIndex = 31;
            delete.Text = "delete";
            delete.Click += delete_Click;
            // 
            // labelControl7
            // 
            labelControl7.Appearance.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            labelControl7.Appearance.ForeColor = System.Drawing.Color.ForestGreen;
            labelControl7.Appearance.Options.UseFont = true;
            labelControl7.Appearance.Options.UseForeColor = true;
            labelControl7.Location = new System.Drawing.Point(12, 12);
            labelControl7.Name = "labelControl7";
            labelControl7.Size = new System.Drawing.Size(112, 28);
            labelControl7.TabIndex = 30;
            labelControl7.Text = "Customer";
            labelControl7.Click += labelControl7_Click;
            // 
            // save
            // 
            save.Appearance.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            save.Appearance.ForeColor = System.Drawing.Color.SeaGreen;
            save.Appearance.Options.UseFont = true;
            save.Appearance.Options.UseForeColor = true;
            save.Cursor = System.Windows.Forms.Cursors.Hand;
            save.Location = new System.Drawing.Point(39, 375);
            save.Name = "save";
            save.Size = new System.Drawing.Size(89, 29);
            save.TabIndex = 29;
            save.Text = "save";
            save.Click += save_Click_1;
            // 
            // labelControl6
            // 
            labelControl6.Appearance.FontStyleDelta = System.Drawing.FontStyle.Bold;
            labelControl6.Appearance.Options.UseFont = true;
            labelControl6.Location = new System.Drawing.Point(17, 284);
            labelControl6.Name = "labelControl6";
            labelControl6.Size = new System.Drawing.Size(24, 16);
            labelControl6.TabIndex = 28;
            labelControl6.Text = "city";
            // 
            // labelControl5
            // 
            labelControl5.Appearance.FontStyleDelta = System.Drawing.FontStyle.Bold;
            labelControl5.Appearance.Options.UseFont = true;
            labelControl5.Location = new System.Drawing.Point(17, 248);
            labelControl5.Name = "labelControl5";
            labelControl5.Size = new System.Drawing.Size(51, 16);
            labelControl5.TabIndex = 27;
            labelControl5.Text = "country";
            // 
            // labelControl4
            // 
            labelControl4.Appearance.FontStyleDelta = System.Drawing.FontStyle.Bold;
            labelControl4.Appearance.Options.UseFont = true;
            labelControl4.Location = new System.Drawing.Point(17, 208);
            labelControl4.Name = "labelControl4";
            labelControl4.Size = new System.Drawing.Size(46, 16);
            labelControl4.TabIndex = 26;
            labelControl4.Text = "addess";
            // 
            // labelControl3
            // 
            labelControl3.Appearance.FontStyleDelta = System.Drawing.FontStyle.Bold;
            labelControl3.Appearance.Options.UseFont = true;
            labelControl3.Location = new System.Drawing.Point(17, 170);
            labelControl3.Name = "labelControl3";
            labelControl3.Size = new System.Drawing.Size(40, 16);
            labelControl3.TabIndex = 25;
            labelControl3.Text = "phone";
            // 
            // labelControl2
            // 
            labelControl2.Appearance.FontStyleDelta = System.Drawing.FontStyle.Bold;
            labelControl2.Appearance.Options.UseFont = true;
            labelControl2.Location = new System.Drawing.Point(17, 136);
            labelControl2.Name = "labelControl2";
            labelControl2.Size = new System.Drawing.Size(35, 16);
            labelControl2.TabIndex = 24;
            labelControl2.Text = "name";
            labelControl2.Click += labelControl2_Click;
            // 
            // labelControl1
            // 
            labelControl1.Appearance.FontStyleDelta = System.Drawing.FontStyle.Bold;
            labelControl1.Appearance.Options.UseFont = true;
            labelControl1.Location = new System.Drawing.Point(39, 95);
            labelControl1.Name = "labelControl1";
            labelControl1.Size = new System.Drawing.Size(11, 16);
            labelControl1.TabIndex = 23;
            labelControl1.Text = "id";
            labelControl1.Click += labelControl1_Click;
            // 
            // city
            // 
            city.Location = new System.Drawing.Point(98, 281);
            city.Name = "city";
            city.Size = new System.Drawing.Size(223, 22);
            city.TabIndex = 22;
            // 
            // country
            // 
            country.Location = new System.Drawing.Point(98, 242);
            country.Name = "country";
            country.Size = new System.Drawing.Size(223, 22);
            country.TabIndex = 21;
            // 
            // address
            // 
            address.Location = new System.Drawing.Point(98, 205);
            address.Name = "address";
            address.Size = new System.Drawing.Size(223, 22);
            address.TabIndex = 20;
            // 
            // phone
            // 
            phone.Location = new System.Drawing.Point(98, 167);
            phone.Name = "phone";
            phone.Size = new System.Drawing.Size(223, 22);
            phone.TabIndex = 19;
            // 
            // name
            // 
            name.Location = new System.Drawing.Point(98, 130);
            name.Name = "name";
            name.Size = new System.Drawing.Size(223, 22);
            name.TabIndex = 18;
            // 
            // id
            // 
            id.Enabled = false;
            id.Location = new System.Drawing.Point(98, 92);
            id.Name = "id";
            id.Size = new System.Drawing.Size(223, 22);
            id.TabIndex = 17;
            // 
            // CustomerForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(599, 482);
            Controls.Add(delete);
            Controls.Add(labelControl7);
            Controls.Add(save);
            Controls.Add(labelControl6);
            Controls.Add(labelControl5);
            Controls.Add(labelControl4);
            Controls.Add(labelControl3);
            Controls.Add(labelControl2);
            Controls.Add(labelControl1);
            Controls.Add(city);
            Controls.Add(country);
            Controls.Add(address);
            Controls.Add(phone);
            Controls.Add(name);
            Controls.Add(id);
            Name = "CustomerForm";
            Text = "CustomerForm";
            Load += CustomerForm_Load_1;
            ((System.ComponentModel.ISupportInitialize)city.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)country.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)address.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)phone.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)name.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)id.Properties).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.SimpleButton delete;
        private DevExpress.XtraEditors.LabelControl labelControl7;
        private DevExpress.XtraEditors.SimpleButton save;
        private DevExpress.XtraEditors.LabelControl labelControl6;
        private DevExpress.XtraEditors.LabelControl labelControl5;
        private DevExpress.XtraEditors.LabelControl labelControl4;
        private DevExpress.XtraEditors.LabelControl labelControl3;
        private DevExpress.XtraEditors.LabelControl labelControl2;
        private DevExpress.XtraEditors.LabelControl labelControl1;
        private DevExpress.XtraEditors.TextEdit city;
        private DevExpress.XtraEditors.TextEdit country;
        private DevExpress.XtraEditors.TextEdit address;
        private DevExpress.XtraEditors.TextEdit phone;
        private DevExpress.XtraEditors.TextEdit name;
        private DevExpress.XtraEditors.TextEdit id;
    }
}