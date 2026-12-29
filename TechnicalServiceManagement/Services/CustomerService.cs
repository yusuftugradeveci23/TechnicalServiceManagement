using Microsoft.EntityFrameworkCore;
using TechnicalServiceManagement.DataAccess;
using TechnicalServiceManagement.Entities.Concrete;

namespace TechnicalServiceManagement.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly AppDbContext _context;

        public CustomerService()
        {
            _context = new AppDbContext();
        }

        // Tüm aktif müşterileri listele
        public List<Customer> GetAllCustomers()
        {
            return _context.Customers
                           .Where(c => c.IsActive)
                           .OrderByDescending(c => c.CreatedDate)
                           .ToList();
        }

        // Yeni müşteri ekleme (Basit iş kuralı / validasyon ile)
        public bool AddCustomer(Customer customer, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (string.IsNullOrWhiteSpace(customer.FirstName) || string.IsNullOrWhiteSpace(customer.LastName))
            {
                errorMessage = "Müşteri adı ve soyadı boş bırakılamaz.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(customer.PhoneNumber))
            {
                errorMessage = "Telefon numarası zorunludur.";
                return false;
            }

            try
            {
                _context.Customers.Add(customer);
                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = $"Veritabanına kaydedilirken hata oluştu: {ex.Message}";
                return false;
            }
        }

        // İsim veya telefona göre arama
        public List<Customer> SearchCustomers(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return GetAllCustomers();

            searchTerm = searchTerm.Trim().ToLower();

            return _context.Customers
                           .Where(c => c.IsActive &&
                                      (c.FirstName.ToLower().Contains(searchTerm) ||
                                       c.LastName.ToLower().Contains(searchTerm) ||
                                       c.PhoneNumber.Contains(searchTerm)))
                           .ToList();
        }
    }
}