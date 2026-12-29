using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace TechnicalServiceManagement.Services
{
    public class AiDiagnosisService : IAiDiagnosisService
    {
        private readonly HttpClient _httpClient;
        private const string ModelName = "gemini-2.5-flash";

        public AiDiagnosisService()
        {
            _httpClient = new HttpClient
            {
                Timeout = TimeSpan.FromSeconds(25)
            };
        }

        public async Task<(string Diagnosis, decimal SuggestedCost)> AnalyzeFaultAsync(string deviceName, string faultDescription)
        {
            if (string.IsNullOrWhiteSpace(faultDescription))
            {
                return ("Lütfen arıza detaylarını belirtin.", 0);
            }

            string apiKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY");

            if (string.IsNullOrWhiteSpace(apiKey))
            {
                return SmartContextualFallback(deviceName, faultDescription);
            }

            try
            {
                string endpoint = $"https://generativelanguage.googleapis.com/v1beta/models/{ModelName}:generateContent?key={apiKey}";

                string prompt = $@"Sen kıdemli bir donanım ve elektronik teknik servis mühendisisin.
Müşterinin getirdiği cihaz ve arıza kaydını bağımsız ve derinlemesine analiz et:

Cihaz Marka/Model: {(string.IsNullOrWhiteSpace(deviceName) ? "Belirtilmemiş Bilgisayar/Cihaz" : deviceName)}
Müşterinin Bildirdiği Arıza: {faultDescription}

Analiz Kuralları:
1. Genel geçer kalıp cümleler kurma; doğrudan yukarıda yazılan cihaz modeline ve belirtilen spesifik semptomlara odaklan.
2. Olası kök nedeni (anakart devresi, güç entegresi, soğutma bloğu, panel/flex, depolama birimi vb.) ve uygulanacak spesifik teknik servis müdahalesini 2 net cümleyle Türkçe açıkla.
3. İşçilik ve olası parça değişimini göz önüne alarak Türkiye güncel servis piyasasına uygun gerçekçi bir tahmini maliyet (TL) belirle.

SADECE aşağıdaki JSON formatında yanıt ver:
{{
  ""diagnosis"": ""cihaza ve arızaya özel teknik analiz"",
  ""suggestedCost"": 1450
}}";

                var requestBody = new
                {
                    contents = new[]
                    {
                        new
                        {
                            parts = new[]
                            {
                                new { text = prompt }
                            }
                        }
                    },
                    generationConfig = new
                    {
                        responseMimeType = "application/json",
                        temperature = 0.7
                    }
                };

                string jsonContent = JsonSerializer.Serialize(requestBody);
                using var httpContent = new StringContent(jsonContent, Encoding.UTF8, "application/json");

                HttpResponseMessage response = await _httpClient.PostAsync(endpoint, httpContent);

                if (response.IsSuccessStatusCode)
                {
                    string responseString = await response.Content.ReadAsStringAsync();
                    using var doc = JsonDocument.Parse(responseString);

                    var root = doc.RootElement;
                    string candidateText = root
                        .GetProperty("candidates")[0]
                        .GetProperty("content")
                        .GetProperty("parts")[0]
                        .GetProperty("text")
                        .GetString();

                    if (!string.IsNullOrWhiteSpace(candidateText))
                    {
                        candidateText = candidateText.Replace("```json", "").Replace("```", "").Trim();
                        using var resultDoc = JsonDocument.Parse(candidateText);
                        string diagnosis = resultDoc.RootElement.GetProperty("diagnosis").GetString();
                        decimal cost = resultDoc.RootElement.GetProperty("suggestedCost").GetDecimal();

                        return (diagnosis, cost);
                    }
                }

                return SmartContextualFallback(deviceName, faultDescription);
            }
            catch
            {
                return SmartContextualFallback(deviceName, faultDescription);
            }
        }

        private (string Diagnosis, decimal SuggestedCost) SmartContextualFallback(string deviceName, string faultDescription)
        {
            string text = faultDescription.ToLower();
            string deviceLabel = string.IsNullOrWhiteSpace(deviceName) ? "Cihazda" : $"{deviceName} cihazında";

            var findings = new List<string>();
            decimal totalCost = 350m; // Temel arıza tespit ve işçilik

            if (text.Contains("fan") && (text.Contains("çalışmıyor") || text.Contains("dönmüyor") || text.Contains("durdu")))
            {
                findings.Add("soğutma fanı motoru arızalanmış veya anakart PWM fan kontrol devresinde güç kesintisi oluşmuş");
                totalCost += 850m;
            }
            else if (text.Contains("ısın") || text.Contains("sıcak") || text.Contains("termal") || text.Contains("kapanıyor"))
            {
                findings.Add("işlemci/GPU üzerindeki termal iletkenlik kaybolmuş ve soğutma kanalları toz birikimiyle tıkanmış");
                totalCost += 600m;
            }

            if (text.Contains("sıvı") || text.Contains("su") || text.Contains("kahve") || text.Contains("çay") || text.Contains("dökül"))
            {
                findings.Add("anakart ve klavye matriksinde sıvı temasına bağlı oksitlenme ve kısa devre riski mevcut");
                totalCost += 1450m;
            }

            if (text.Contains("ekran") || text.Contains("görüntü") || text.Contains("çizgi") || text.Contains("kırık") || text.Contains("karar"))
            {
                findings.Add("LCD/OLED panel matrisi veya eDP görüntü flex kablosu hasar görmüş");
                totalCost += 2100m;
            }

            if (text.Contains("şarj") || text.Contains("batarya") || text.Contains("pil") || text.Contains("adaptör") || text.Contains("açılmıyor"))
            {
                findings.Add("şarj kontrol entegresi (BQ/ISL devresi) veya batarya hücre grubu işlevini yitirmiş");
                totalCost += 950m;
            }

            if (text.Contains("mavi ekran") || text.Contains("ssd") || text.Contains("disk") || text.Contains("yavaş") || text.Contains("format"))
            {
                findings.Add("NVMe/SSD depolama biriminde bad-sector veya işletim sistemi çekirdek bozulması tespit edildi");
                totalCost += 750m;
            }

            if (findings.Count == 0)
            {
                return ($"{deviceLabel} bildirilen '{faultDescription}' şikayeti doğrultusunda anakart besleme hatları ve çevre birimleri osiloskop ile test edilmelidir.", 650m);
            }

            string combinedDiagnosis = $"{deviceLabel} {string.Join("; ayrıca ", findings)}. İlgili donanım modülünün onarımı/değişimi önerilir.";
            return (combinedDiagnosis, totalCost);
        }
    }
}