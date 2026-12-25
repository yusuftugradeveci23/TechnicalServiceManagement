using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using TechnicalServiceManagement.DataAccess;
using TechnicalServiceManagement.Entities.Concrete;
using TechnicalServiceManagement.Entities.Enums;
using TechnicalServiceManagement.Services;

namespace TechnicalServiceManagement.UI
{
    public partial class FormServiceRecordAdd : XtraForm
    {
        private readonly AiDiagnosisService _aiService;
        private SimpleButton btnAiAnalyze;

        public FormServiceRecordAdd()
        {
            InitializeComponent();
            this.Text = "Yeni Servis Kaydı & AI Ön Teşhis";
            this.StartPosition = FormStartPosition.CenterParent;
            _aiService = new AiDiagnosisService();
            LoadCustomersIntoLookUp();
            ReorganizeLayoutAndAddAiButton();
        }

        private void ReorganizeLayoutAndAddAiButton()
        {
            this.ClientSize = new Size(390, 460);
            memoFaultDescription.Height = 55;

            btnAiAnalyze = new SimpleButton
            {
                Text = "✨ AI ile Arızayı Teşhis Et",
                Size = new Size(250, 30),
                Location = new Point(105, 230),
                Parent = this
            };
            btnAiAnalyze.LookAndFeel.UseDefaultLookAndFeel = false;
            btnAiAnalyze.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
            btnAiAnalyze.Appearance.BackColor = Color.FromArgb(124, 58, 237);
            btnAiAnalyze.Appearance.ForeColor = Color.White;
            btnAiAnalyze.Appearance.Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            btnAiAnalyze.Click += BtnAiAnalyze_Click;

            lblAiDiagnosis.Location = new Point(lblAiDiagnosis.Location.X, 272);
            memoAiDiagnosis.Location = new Point(105, 270);
            memoAiDiagnosis.Size = new Size(250, 60);

            btnSave.Location = new Point(105, 360);
            btnSave.LookAndFeel.UseDefaultLookAndFeel = false;
            btnSave.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;
            btnSave.Appearance.BackColor = Color.FromArgb(16, 185, 129);
            btnSave.Appearance.ForeColor = Color.White;
            btnSave.Appearance.Font = new Font("Segoe UI", 9f, FontStyle.Bold);

            btnCancel.Location = new Point(230, 360);

            btnAiAnalyze.BringToFront();
        }

        private async void BtnAiAnalyze_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(memoFaultDescription.Text))
            {
                XtraMessageBox.Show("Lütfen önce arıza açıklamasını giriniz.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            btnAiAnalyze.Enabled = false;
            btnAiAnalyze.Text = "Gemini Analiz Ediyor...";

            try
            {
                var (diagnosis, cost) = await _aiService.AnalyzeFaultAsync(txtDeviceName.Text, memoFaultDescription.Text);

                memoAiDiagnosis.Text = diagnosis;
                if (spinEstimatedCost.Value == 0 || spinEstimatedCost.Value != cost)
                {
                    spinEstimatedCost.Value = cost;
                }
            }
            finally
            {
                btnAiAnalyze.Enabled = true;
                btnAiAnalyze.Text = "✨ AI ile Arızayı Teşhis Et";
            }
        }

        private void LoadCustomersIntoLookUp()
        {
            using var context = new AppDbContext();
            var customerList = context.Customers
                .Where(c => c.IsActive)
                .Select(c => new
                {
                    c.Id,
                    AdSoyad = c.FirstName + " " + c.LastName,
                    c.PhoneNumber
                })
                .ToList();

            lookUpEditCustomer.Properties.DataSource = customerList;
            lookUpEditCustomer.Properties.DisplayMember = "AdSoyad";
            lookUpEditCustomer.Properties.ValueMember = "Id";

            lookUpEditCustomer.Properties.Columns.Clear();
            lookUpEditCustomer.Properties.Columns.Add(new LookUpColumnInfo("AdSoyad", "Müşteri Adı"));
            lookUpEditCustomer.Properties.Columns.Add(new LookUpColumnInfo("PhoneNumber", "Telefon"));
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (lookUpEditCustomer.EditValue == null)
            {
                XtraMessageBox.Show("Lütfen bir müşteri seçiniz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtDeviceName.Text))
            {
                XtraMessageBox.Show("Cihaz adı boş bırakılamaz!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using var context = new AppDbContext();
                var newRecord = new ServiceRecord
                {
                    CustomerId = (int)lookUpEditCustomer.EditValue,
                    DeviceName = txtDeviceName.Text.Trim(),
                    SerialNumber = txtSerialNumber.Text.Trim(),
                    FaultDescription = memoFaultDescription.Text.Trim(),
                    AiDiagnosisSummary = memoAiDiagnosis.Text.Trim(),
                    EstimatedCost = spinEstimatedCost.Value,
                    Status = ServiceStatus.Pending,
                    CreatedDate = DateTime.Now,
                    IsActive = true
                };

                context.ServiceRecords.Add(newRecord);
                context.SaveChanges();

                XtraMessageBox.Show("Servis kaydı başarıyla oluşturuldu.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show($"Kayıt oluşturulurken bir hata oluştu: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}