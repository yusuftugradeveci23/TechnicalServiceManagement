using Microsoft.EntityFrameworkCore;
using TechnicalServiceManagement.DataAccess;
using TechnicalServiceManagement.Entities.Concrete;
using TechnicalServiceManagement.Entities.Enums;

namespace TechnicalServiceManagement.Services
{
    public class ServiceRecordService : IServiceRecordService
    {
        private readonly AppDbContext _context;

        public ServiceRecordService()
        {
            _context = new AppDbContext();
        }

        // 1. Tüm servis kayıtlarını müşteri detaylarıyla birlikte listele
        public List<ServiceRecord> GetAllRecords()
        {
            return _context.ServiceRecords
                           .Include(sr => sr.Customer)
                           .Where(sr => sr.IsActive)
                           .OrderByDescending(sr => sr.CreatedDate)
                           .ToList();
        }

        // 2. Yeni servis kaydı oluştur
        public bool CreateServiceRecord(ServiceRecord record, out string errorMessage)
        {
            errorMessage = string.Empty;

            if (record.CustomerId <= 0)
            {
                errorMessage = "Geçerli bir müşteri seçilmelidir.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(record.DeviceName))
            {
                errorMessage = "Cihaz adı / modeli boş bırakılamaz.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(record.FaultDescription))
            {
                errorMessage = "Arıza açıklaması boş bırakılamaz.";
                return false;
            }

            try
            {
                _context.ServiceRecords.Add(record);
                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = $"Kayıt oluşturulurken hata oluştu: {ex.Message}";
                return false;
            }
        }

        // 3. Servis durumunu ve maliyetini güncelle
        public bool UpdateServiceStatus(int recordId, ServiceStatus newStatus, decimal cost, out string errorMessage)
        {
            errorMessage = string.Empty;

            try
            {
                var record = _context.ServiceRecords.Find(recordId);
                if (record == null)
                {
                    errorMessage = "Güncellenecek servis kaydı bulunamadı.";
                    return false;
                }

                record.Status = newStatus;
                record.EstimatedCost = cost;

                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                errorMessage = $"Durum güncellenirken hata oluştu: {ex.Message}";
                return false;
            }
        }
    }
}