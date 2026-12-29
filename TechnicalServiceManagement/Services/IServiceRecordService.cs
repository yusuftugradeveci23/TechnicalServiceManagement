using TechnicalServiceManagement.Entities.Concrete;
using TechnicalServiceManagement.Entities.Enums;

namespace TechnicalServiceManagement.Services
{
    public interface IServiceRecordService
    {
        List<ServiceRecord> GetAllRecords();
        bool CreateServiceRecord(ServiceRecord record, out string errorMessage);
        bool UpdateServiceStatus(int recordId, ServiceStatus newStatus, decimal cost, out string errorMessage);
    }
}