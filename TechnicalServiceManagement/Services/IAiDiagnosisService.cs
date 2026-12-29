using System.Threading.Tasks;

namespace TechnicalServiceManagement.Services
{
    public interface IAiDiagnosisService
    {
        Task<(string Diagnosis, decimal SuggestedCost)> AnalyzeFaultAsync(string deviceName, string faultDescription);
    }
}