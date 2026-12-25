using System;
using TechnicalServiceManagement.Entities.Abstract;
using TechnicalServiceManagement.Entities.Enums;

namespace TechnicalServiceManagement.Entities.Concrete
{
    public class ServiceStatusLog : BaseEntity
    {
        public int ServiceRecordId { get; set; }
        public ServiceRecord ServiceRecord { get; set; }

        public ServiceStatus OldStatus { get; set; }
        public ServiceStatus NewStatus { get; set; }
        public string Note { get; set; }
    }
}