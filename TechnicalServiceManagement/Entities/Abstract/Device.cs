using TechnicalServiceManagement.Entities.Concrete;

namespace TechnicalServiceManagement.Entities.Abstract
{
    public abstract class Device : BaseEntity
    {
        public string Brand { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public string SerialNumber { get; set; } = string.Empty;

        // Çok Biçimlilik (Polymorphism) için sanal metot
        public virtual string GetDeviceSummary()
        {
            return $"{Brand} {Model} (Seri No: {SerialNumber})";
        }
    }
}