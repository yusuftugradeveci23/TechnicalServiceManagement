using TechnicalServiceManagement.Entities.Abstract;

namespace TechnicalServiceManagement.Entities.Concrete
{
    public class Computer : Device
    {
        public string Processor { get; set; } = string.Empty; // İşlemci
        public int RamCapacityGb { get; set; }                // RAM (GB)
        public string StorageInfo { get; set; } = string.Empty; // Disk Bilgisi
        public bool HasDedicatedGpu { get; set; }             // Harici Ekran Kartı Var mı?

        // Polimorfizm: Üst sınıftaki özeti donanım detaylarıyla zenginleştiriyoruz
        public override string GetDeviceSummary()
        {
            string gpuStatus = HasDedicatedGpu ? "Harici Ekran Kartlı" : "Dahili Grafik";
            return $"{base.GetDeviceSummary()} - {Processor} / {RamCapacityGb}GB RAM / {StorageInfo} [{gpuStatus}]";
        }
    }
}