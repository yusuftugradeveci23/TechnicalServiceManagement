using TechnicalServiceManagement.Entities.Concrete;

namespace TechnicalServiceManagement.Services
{
    public interface ICustomerService
    {
        List<Customer> GetAllCustomers();
        bool AddCustomer(Customer customer, out string errorMessage);
        List<Customer> SearchCustomers(string searchTerm);
    }
}