# Kurumsal Teknik Servis ve Operasyon Yönetimi (TechnicalServiceManagement)

Fırat Üniversitesi Teknoloji Fakültesi Yazılım Mühendisliği Bölümü **YMH219 – Nesne Tabanlı Programlama** dersi dönem projesi olarak geliştirilmiş, yapay zeka ön teşhis ve QR kod takip destekli C# Windows Forms masaüstü uygulamasıdır.

## Öne Çıkan Özellikler
- **Dashboard & KPI Kartları:** Toplam müşteri, bekleyen/incelemede/tamamlanan cihaz sayıları ve toplam ciro takibi.
- **Müşteri ve Servis Yönetimi (Tam CRUD):** Güvenli silme (`Soft-Delete` ve aktif servis kaydı kontrolü), durum bazlı hızlı filtreleme çipleri ve arama/gruplama.
- **Yapay Zeka Ön Teşhis (Google Gemini API):** Girilen arıza açıklamasına göre otomatik ön teşhis özeti ve tahmini onarım maliyeti üretimi.
- **Durum Takibi & İşlem Geçmişi (Audit Log):** `ServiceStatusLogs` tablosu ile her durum değişikliğinin tarih, eski/yeni durum ve açıklama notuyla kalıcı kaydı.
- **QR Etiket & PDF Teslim Fişi:** DevExpress `BarCodeControl` ve `PrintingSystem` ile telefon kamerasıyla okunabilir QR etiket ve kurumsal PDF teslim fişi üretimi.
- **Excel Aktarımı & Canlı Grafikler:** Tablo verilerini tek tıkla `.xlsx` formatına aktarma ve `ChartControl` ile canlı durum/ciro analizi.
- **Tema Değiştirici:** Açık (*Office2019Colorful*) ve koyu (*Office2019Black*) tema desteği.

## Kullanılan Teknolojiler
- **Dil & Platform:** C#, .NET Windows Forms
- **IDE:** Visual Studio 2026
- **Arayüz:** DevExpress WinForms (`XtraForm`, `GridControl`, `ChartControl`, `PrintingSystem`, `BarCodeControl`, `DXPopupMenu`)
- **Veritabanı & ORM:** SQL Server LocalDB, Entity Framework Core (Code-First)
- **Yapay Zeka:** Google Gemini API (`HttpClient`)
- **Sürüm Kontrolü:** Git & GitHub

## Mimari ve Veritabanı
Proje 4 katmanlı olarak tasarlanmıştır:
- `Entities/` – Veri modelleri ve kalıtım hiyerarşisi (`BaseEntity` -> `Device` -> `Computer`, `Customer`, `ServiceRecord`, `ServiceStatusLog`, `ServiceStatus` enum)
- `DataAccess/` – Entity Framework Core bağlamı (`AppDbContext`)
- `Services/` – İş mantığı ve yapay zeka servisi (`AiDiagnosisService`)
- `UI/` – DevExpress arayüz formları

**İlişkili Tablolar (1-N):** `Customers` <-> `ServiceRecords` <-> `ServiceStatusLogs`

## Kurulum ve Çalıştırma
1. Depoyu klonlayın: `git clone [https://github.com/yusuftugradeveci23/TechnicalServiceManagement.git](https://github.com/yusuftugradeveci23/TechnicalServiceManagement.git)`
2. `TechnicalServiceManagement.slnx` dosyasını **Visual Studio 2026** ile açın.
3. Gerekli NuGet paketlerinin (Entity Framework Core, DevExpress) geri yüklendiğinden emin olun.
4. Bilgisayarınızda **SQL Server LocalDB** kurulu olmalıdır. Uygulama ilk çalıştırmada veritabanı tablolarını otomatik oluşturur.
5. Gemini AI özelliğini kullanmak için yerel yapılandırma/ortam değişkenine kendi API anahtarınızı tanımlayın (güvenlik gereği repoda paylaşılmamıştır).
6. Projeyi derleyip çalıştırın (`F5`).

## Geliştirici
- **Yusuf Tuğra Deveci** – Fırat Üniversitesi, Yazılım Mühendisliği
- **GitHub:** [https://github.com/yusuftugradeveci23](https://github.com/yusuftugradeveci23)

## Veritabanı ve Yapılandırma Kurulumu

Güvenlik nedeniyle veritabanı bağlantı dizesi kaynak koddan çıkarılmıştır. Uygulamayı çalıştırmadan önce aşağıdaki **iki yöntemden birini** uygulamanız gerekir:

### Yöntem 1: appsettings.local.json Dosyası Oluşturma (Önerilen)
Proje kök dizininde (.csproj ile aynı klasörde) .gitignore kapsamındaki **appsettings.local.json** dosyasını oluşturun ve içine şu içeriği ekleyin:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=TechnicalServiceDb;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

### Yöntem 2: Ortam Değişkeni Tanımlama
Alternatif olarak PowerShell üzerinden bağlantı dizesini ortam değişkeni olarak tanımlayabilirsiniz:

```powershell
$env:TSM_CONNECTION_STRING="Server=(localdb)\\mssqllocaldb;Database=TechnicalServiceDb;Trusted_Connection=True;TrustServerCertificate=True;"
```

*(Opsiyonel: Gemini API ile canlı yapay zeka ön teşhisi için GEMINI_API_KEY ortam değişkenini tanımlayabilirsiniz; tanımlanmazsa uygulama yerleşik kural tabanlı analizle çalışır.)*
