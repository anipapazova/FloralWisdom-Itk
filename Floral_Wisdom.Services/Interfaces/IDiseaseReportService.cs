using Floral_Wisdom.Models.Entities;

namespace Floral_Wisdom.Services.Interfaces
{
	public interface IDiseaseReportService
    {
        Task<List<DiseaseReport>> GetAllAsync();
        Task<DiseaseReport?> GetByIdAsync(string id);
        Task CreateDiseaseReportAsync(DiseaseReport diseaseReport);
        Task UpdateDiseaseReportAsync(DiseaseReport diseaseReport);
        Task DeleteDiseaseReportAsync(string id);
	}
}
