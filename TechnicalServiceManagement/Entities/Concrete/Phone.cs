using TechnicalServiceManagement.Entities.Abstract;

namespace TechnicalServiceManagement.Entities.Concrete
{
    public class Phone : Device
    {
        public string ImeiNumber { get; set; } = string.Empty;   // IMEI Numarası
        public int StorageCapacityGb { get; set; }               // Hafıza (GB)
        public int BatteryHealthPercent { get; set; } = 100;     // Pil Sağlığı (%)
        public bool HasScreenDamage { get; set; }                // Ekran Hasarı Var mı?

        // Polimorfizm: Üst sınıftaki özeti telefon detaylarıyla zenginleştiriyoruz
        public override string GetDeviceSummary()
        {
            string screenStatus = HasScreenDamage ? "Ekran Hasarlı" : "Ekran Sağlam";
            return $"{base.GetDeviceSummary()} - IMEI: {ImeiNumber} / {StorageCapacityGb}GB / Pil: %{BatteryHealthPercent} [{screenStatus}]";
        }
    }
}