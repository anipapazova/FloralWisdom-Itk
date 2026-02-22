using Floral_Wisdom.Data.Data;
using Floral_Wisdom.Models.Entities;
using Floral_Wisdom.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Floral_Wisdom.Services.Implementations
{
	public class DiseaseReportService : IDiseaseReportService
	{
		private readonly FloralWisdomDbContext _context;

		public DiseaseReportService(FloralWisdomDbContext context)
		{
			_context = context;
		}

		public async Task<List<DiseaseReport>> GetAllAsync()
		{
			return await _context.DiseaseReports
								 .Include(d => d.Plant)
								 .ToListAsync();
		}

		public async Task<DiseaseReport?> GetByIdAsync(string id)
		{
			return await _context.DiseaseReports
								 .Include(d => d.Plant)
								 .FirstOrDefaultAsync(d => d.Id == id);
		}

		public async Task CreateDiseaseReportAsync(DiseaseReport diseaseReport)
		{
			diseaseReport.Id = Guid.NewGuid().ToString();

			await _context.DiseaseReports.AddAsync(diseaseReport);
			await _context.SaveChangesAsync();
		}

		public async Task UpdateDiseaseReportAsync(DiseaseReport diseaseReport)
		{
			var existingReport = await _context.DiseaseReports.FindAsync(diseaseReport.Id);
			if (existingReport == null) return;

			existingReport.Description = diseaseReport.Description;
			existingReport.Diagnosis = diseaseReport.Diagnosis;
			existingReport.RecommendedTreatment = diseaseReport.RecommendedTreatment;
			existingReport.PlantId = diseaseReport.PlantId;

			_context.DiseaseReports.Update(existingReport);
			await _context.SaveChangesAsync();
		}

		public async Task DeleteDiseaseReportAsync(string id)
		{
			var report = await _context.DiseaseReports.FindAsync(id);
			if (report == null) return;

			_context.DiseaseReports.Remove(report);
			await _context.SaveChangesAsync();
		}
	}
}
