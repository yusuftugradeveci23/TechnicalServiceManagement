using System.Collections.Generic;
using TechnicalServiceManagement.Entities.Abstract;

namespace TechnicalServiceManagement.Entities.Concrete
{
    public class Customer : BaseEntity
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;

        // Kapsülleme (Encapsulation) örneği: UI tarafında kolay listeleme için
        public string FullName => $"{FirstName} {LastName}".Trim();

        // Bire-Çok ilişki (Navigation Property): Bir müşterinin birden çok cihazı/kaydı olabilir
        public virtual ICollection<ServiceRecord> ServiceRecords { get; set; } = new List<ServiceRecord>();
    }
}