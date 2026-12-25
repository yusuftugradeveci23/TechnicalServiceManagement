using System;
using TechnicalServiceManagement.Entities.Abstract;
using TechnicalServiceManagement.Entities.Enums;

namespace TechnicalServiceManagement.Entities.Concrete
{
    public class ServiceRecord : BaseEntity
    {
        public string DeviceName { get; set; } = string.Empty;
        public string SerialNumber { get; set; } = string.Empty;
        public string FaultDescription { get; set; } = string.Empty;
        public string? AiDiagnosisSummary { get; set; }
        public decimal EstimatedCost { get; set; }
        public decimal FinalCost { get; set; }
        public ServiceStatus Status { get; set; } = ServiceStatus.Pending;

        // İlişkiler (Foreign Key & Navigation)
        public int CustomerId { get; set; }
        public virtual Customer Customer { get; set; } = null!;
    }
}