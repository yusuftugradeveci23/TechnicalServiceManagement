using System;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using TechnicalServiceManagement.Entities.Concrete;
using TechnicalServiceManagement.Services;

namespace TechnicalServiceManagement.UI
{
    public partial class FormCustomerAdd : XtraForm
    {
        private readonly ICustomerService _customerService;

        public FormCustomerAdd()
        {
            InitializeComponent();
            _customerService = new CustomerService();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            var customer = new Customer
            {
                FirstName = txtFirstName.Text.Trim(),
                LastName = txtLastName.Text.Trim(),
                PhoneNumber = txtPhone.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                Address = memoAddress.Text.Trim(),
                CreatedDate = DateTime.Now,
                IsActive = true
            };

            if (_customerService.AddCustomer(customer, out string errorMessage))
            {
                XtraMessageBox.Show("Müşteri başarıyla eklendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                XtraMessageBox.Show(errorMessage, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}