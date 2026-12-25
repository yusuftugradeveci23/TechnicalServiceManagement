namespace TechnicalServiceManagement.Entities.Enums
{
    public enum ServiceStatus
    {
        Pending = 0,          // Bekliyor
        UnderInspection = 1,  // İnceleniyor
        AwaitingApproval = 2, // Onay Bekliyor
        InRepair = 3,         // Onarımda
        WaitingForPart = 4,   // Parça Bekliyor
        Completed = 5,        // Tamamlandı
        Delivered = 6         // Teslim Edildi
    }
}