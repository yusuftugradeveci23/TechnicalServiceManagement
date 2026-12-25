namespace TechnicalServiceManagement.UI
{
    partial class FormCustomerAdd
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblFirstName = new DevExpress.XtraEditors.LabelControl();
            txtFirstName = new DevExpress.XtraEditors.TextEdit();
            lblLastName = new DevExpress.XtraEditors.LabelControl();
            txtLastName = new DevExpress.XtraEditors.TextEdit();
            lblPhone = new DevExpress.XtraEditors.LabelControl();
            txtPhone = new DevExpress.XtraEditors.TextEdit();
            lblEmail = new DevExpress.XtraEditors.LabelControl();
            txtEmail = new DevExpress.XtraEditors.TextEdit();
            lblAddress = new DevExpress.XtraEditors.LabelControl();
            memoAddress = new DevExpress.XtraEditors.MemoEdit();
            btnSave = new DevExpress.XtraEditors.SimpleButton();
            btnCancel = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)txtFirstName.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtLastName.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtPhone.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtEmail.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)memoAddress.Properties).BeginInit();
            SuspendLayout();
            // 
            // lblFirstName
            // 
            lblFirstName.Location = new System.Drawing.Point(24, 25);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Size = new System.Drawing.Size(20, 16);
            lblFirstName.TabIndex = 0;
            lblFirstName.Text = "Ad:";
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new System.Drawing.Point(100, 22);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new System.Drawing.Size(240, 22);
            txtFirstName.TabIndex = 1;
            // 
            // lblLastName
            // 
            lblLastName.Location = new System.Drawing.Point(24, 60);
            lblLastName.Name = "lblLastName";
            lblLastName.Size = new System.Drawing.Size(40, 16);
            lblLastName.TabIndex = 2;
            lblLastName.Text = "Soyad:";
            // 
            // txtLastName
            // 
            txtLastName.Location = new System.Drawing.Point(100, 57);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new System.Drawing.Size(240, 22);
            txtLastName.TabIndex = 3;
            // 
            // lblPhone
            // 
            lblPhone.Location = new System.Drawing.Point(24, 95);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new System.Drawing.Size(48, 16);
            lblPhone.TabIndex = 4;
            lblPhone.Text = "Telefon:";
            // 
            // txtPhone
            // 
            txtPhone.Location = new System.Drawing.Point(100, 92);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new System.Drawing.Size(240, 22);
            txtPhone.TabIndex = 5;
            // 
            // lblEmail
            // 
            lblEmail.Location = new System.Drawing.Point(24, 130);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new System.Drawing.Size(49, 16);
            lblEmail.TabIndex = 6;
            lblEmail.Text = "E-Posta:";
            // 
            // txtEmail
            // 
            txtEmail.Location = new System.Drawing.Point(100, 127);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new System.Drawing.Size(240, 22);
            txtEmail.TabIndex = 7;
            // 
            // lblAddress
            // 
            lblAddress.Location = new System.Drawing.Point(24, 165);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new System.Drawing.Size(38, 16);
            lblAddress.TabIndex = 8;
            lblAddress.Text = "Adres:";
            // 
            // memoAddress
            // 
            memoAddress.Location = new System.Drawing.Point(100, 162);
            memoAddress.Name = "memoAddress";
            memoAddress.Size = new System.Drawing.Size(240, 70);
            memoAddress.TabIndex = 9;
            // 
            // btnSave
            // 
            btnSave.Location = new System.Drawing.Point(100, 245);
            btnSave.Name = "btnSave";
            btnSave.Size = new System.Drawing.Size(115, 32);
            btnSave.TabIndex = 10;
            btnSave.Text = "Kaydet";
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new System.Drawing.Point(225, 245);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new System.Drawing.Size(115, 32);
            btnCancel.TabIndex = 11;
            btnCancel.Text = "İptal";
            btnCancel.Click += btnCancel_Click;
            // 
            // FormCustomerAdd
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(370, 300);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(memoAddress);
            Controls.Add(lblAddress);
            Controls.Add(txtEmail);
            Controls.Add(lblEmail);
            Controls.Add(txtPhone);
            Controls.Add(lblPhone);
            Controls.Add(txtLastName);
            Controls.Add(lblLastName);
            Controls.Add(txtFirstName);
            Controls.Add(lblFirstName);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Yeni Müşteri Ekle";
            ((System.ComponentModel.ISupportInitialize)txtFirstName.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtLastName.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtPhone.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtEmail.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)memoAddress.Properties).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblFirstName;
        private DevExpress.XtraEditors.TextEdit txtFirstName;
        private DevExpress.XtraEditors.LabelControl lblLastName;
        private DevExpress.XtraEditors.TextEdit txtLastName;
        private DevExpress.XtraEditors.LabelControl lblPhone;
        private DevExpress.XtraEditors.TextEdit txtPhone;
        private DevExpress.XtraEditors.LabelControl lblEmail;
        private DevExpress.XtraEditors.TextEdit txtEmail;
        private DevExpress.XtraEditors.LabelControl lblAddress;
        private DevExpress.XtraEditors.MemoEdit memoAddress;
        private DevExpress.XtraEditors.SimpleButton btnSave;
        private DevExpress.XtraEditors.SimpleButton btnCancel;
    }
}