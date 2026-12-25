namespace TechnicalServiceManagement.UI
{
    partial class FormServiceRecordAdd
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
            lblCustomer = new DevExpress.XtraEditors.LabelControl();
            lookUpEditCustomer = new DevExpress.XtraEditors.LookUpEdit();
            lblDeviceName = new DevExpress.XtraEditors.LabelControl();
            txtDeviceName = new DevExpress.XtraEditors.TextEdit();
            lblSerialNumber = new DevExpress.XtraEditors.LabelControl();
            txtSerialNumber = new DevExpress.XtraEditors.TextEdit();
            lblEstimatedCost = new DevExpress.XtraEditors.LabelControl();
            spinEstimatedCost = new DevExpress.XtraEditors.SpinEdit();
            lblFaultDescription = new DevExpress.XtraEditors.LabelControl();
            memoFaultDescription = new DevExpress.XtraEditors.MemoEdit();
            lblAiDiagnosis = new DevExpress.XtraEditors.LabelControl();
            memoAiDiagnosis = new DevExpress.XtraEditors.MemoEdit();
            btnSave = new DevExpress.XtraEditors.SimpleButton();
            btnCancel = new DevExpress.XtraEditors.SimpleButton();
            ((System.ComponentModel.ISupportInitialize)lookUpEditCustomer.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtDeviceName.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)txtSerialNumber.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)spinEstimatedCost.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)memoFaultDescription.Properties).BeginInit();
            ((System.ComponentModel.ISupportInitialize)memoAiDiagnosis.Properties).BeginInit();
            SuspendLayout();
            // 
            // lblCustomer
            // 
            lblCustomer.Location = new System.Drawing.Point(24, 25);
            lblCustomer.Name = "lblCustomer";
            lblCustomer.Size = new System.Drawing.Size(46, 16);
            lblCustomer.TabIndex = 0;
            lblCustomer.Text = "Müşteri:";
            // 
            // lookUpEditCustomer
            // 
            lookUpEditCustomer.Location = new System.Drawing.Point(120, 22);
            lookUpEditCustomer.Name = "lookUpEditCustomer";
            lookUpEditCustomer.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            lookUpEditCustomer.Properties.NullText = "Müşteri seçiniz...";
            lookUpEditCustomer.Size = new System.Drawing.Size(260, 22);
            lookUpEditCustomer.TabIndex = 1;
            // 
            // lblDeviceName
            // 
            lblDeviceName.Location = new System.Drawing.Point(24, 60);
            lblDeviceName.Name = "lblDeviceName";
            lblDeviceName.Size = new System.Drawing.Size(58, 16);
            lblDeviceName.TabIndex = 2;
            lblDeviceName.Text = "Cihaz Adı:";
            // 
            // txtDeviceName
            // 
            txtDeviceName.Location = new System.Drawing.Point(120, 57);
            txtDeviceName.Name = "txtDeviceName";
            txtDeviceName.Size = new System.Drawing.Size(260, 22);
            txtDeviceName.TabIndex = 3;
            // 
            // lblSerialNumber
            // 
            lblSerialNumber.Location = new System.Drawing.Point(24, 95);
            lblSerialNumber.Name = "lblSerialNumber";
            lblSerialNumber.Size = new System.Drawing.Size(47, 16);
            lblSerialNumber.TabIndex = 4;
            lblSerialNumber.Text = "Seri No:";
            // 
            // txtSerialNumber
            // 
            txtSerialNumber.Location = new System.Drawing.Point(120, 92);
            txtSerialNumber.Name = "txtSerialNumber";
            txtSerialNumber.Size = new System.Drawing.Size(260, 22);
            txtSerialNumber.TabIndex = 5;
            // 
            // lblEstimatedCost
            // 
            lblEstimatedCost.Location = new System.Drawing.Point(24, 130);
            lblEstimatedCost.Name = "lblEstimatedCost";
            lblEstimatedCost.Size = new System.Drawing.Size(84, 16);
            lblEstimatedCost.TabIndex = 6;
            lblEstimatedCost.Text = "Tahmini Ücret:";
            // 
            // spinEstimatedCost
            // 
            spinEstimatedCost.EditValue = new decimal(new int[] { 0, 0, 0, 0 });
            spinEstimatedCost.Location = new System.Drawing.Point(120, 127);
            spinEstimatedCost.Name = "spinEstimatedCost";
            spinEstimatedCost.Properties.Buttons.AddRange(new DevExpress.XtraEditors.Controls.EditorButton[] {
            new DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)});
            spinEstimatedCost.Properties.DisplayFormat.FormatString = "c2";
            spinEstimatedCost.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
            spinEstimatedCost.Size = new System.Drawing.Size(260, 24);
            spinEstimatedCost.TabIndex = 7;
            // 
            // lblFaultDescription
            // 
            lblFaultDescription.Location = new System.Drawing.Point(24, 165);
            lblFaultDescription.Name = "lblFaultDescription";
            lblFaultDescription.Size = new System.Drawing.Size(91, 16);
            lblFaultDescription.TabIndex = 8;
            lblFaultDescription.Text = "Arıza Açıklama:";
            // 
            // memoFaultDescription
            // 
            memoFaultDescription.Location = new System.Drawing.Point(120, 162);
            memoFaultDescription.Name = "memoFaultDescription";
            memoFaultDescription.Size = new System.Drawing.Size(260, 60);
            memoFaultDescription.TabIndex = 9;
            // 
            // lblAiDiagnosis
            // 
            lblAiDiagnosis.Location = new System.Drawing.Point(24, 235);
            lblAiDiagnosis.Name = "lblAiDiagnosis";
            lblAiDiagnosis.Size = new System.Drawing.Size(68, 16);
            lblAiDiagnosis.TabIndex = 10;
            lblAiDiagnosis.Text = "Ön Teşhis:";
            // 
            // memoAiDiagnosis
            // 
            memoAiDiagnosis.Location = new System.Drawing.Point(120, 232);
            memoAiDiagnosis.Name = "memoAiDiagnosis";
            memoAiDiagnosis.Size = new System.Drawing.Size(260, 60);
            memoAiDiagnosis.TabIndex = 11;
            // 
            // btnSave
            // 
            btnSave.Location = new System.Drawing.Point(120, 310);
            btnSave.Name = "btnSave";
            btnSave.Size = new System.Drawing.Size(125, 32);
            btnSave.TabIndex = 12;
            btnSave.Text = "Kaydet";
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new System.Drawing.Point(255, 310);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new System.Drawing.Size(125, 32);
            btnCancel.TabIndex = 13;
            btnCancel.Text = "İptal";
            btnCancel.Click += btnCancel_Click;
            // 
            // FormServiceRecordAdd
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(410, 365);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(memoAiDiagnosis);
            Controls.Add(lblAiDiagnosis);
            Controls.Add(memoFaultDescription);
            Controls.Add(lblFaultDescription);
            Controls.Add(spinEstimatedCost);
            Controls.Add(lblEstimatedCost);
            Controls.Add(txtSerialNumber);
            Controls.Add(lblSerialNumber);
            Controls.Add(txtDeviceName);
            Controls.Add(lblDeviceName);
            Controls.Add(lookUpEditCustomer);
            Controls.Add(lblCustomer);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Yeni Servis Kaydı Ekle";
            ((System.ComponentModel.ISupportInitialize)lookUpEditCustomer.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtDeviceName.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)txtSerialNumber.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)spinEstimatedCost.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)memoFaultDescription.Properties).EndInit();
            ((System.ComponentModel.ISupportInitialize)memoAiDiagnosis.Properties).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DevExpress.XtraEditors.LabelControl lblCustomer;
        private DevExpress.XtraEditors.LookUpEdit lookUpEditCustomer;
        private DevExpress.XtraEditors.LabelControl lblDeviceName;
        private DevExpress.XtraEditors.TextEdit txtDeviceName;
        private DevExpress.XtraEditors.LabelControl lblSerialNumber;
        private DevExpress.XtraEditors.TextEdit txtSerialNumber;
        private DevExpress.XtraEditors.LabelControl lblEstimatedCost;
        private DevExpress.XtraEditors.SpinEdit spinEstimatedCost;
        private DevExpress.XtraEditors.LabelControl lblFaultDescription;
        private DevExpress.XtraEditors.MemoEdit memoFaultDescription;
        private DevExpress.XtraEditors.LabelControl lblAiDiagnosis;
        private DevExpress.XtraEditors.MemoEdit memoAiDiagnosis;
        private DevExpress.XtraEditors.SimpleButton btnSave;
        private DevExpress.XtraEditors.SimpleButton btnCancel;
    }
}