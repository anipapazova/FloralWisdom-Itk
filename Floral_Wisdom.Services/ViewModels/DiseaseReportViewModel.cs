using Floral_Wisdom.Models.Entities;

namespace Floral_Wisdom.Services.ViewModels
{
	public class DiseaseReportViewModel
	{
		public string? Id { get; set; }

		public string? Diagnosis { get; set; }

		public string? Description { get; set; }

		public string? RecommendedTreatment { get; set; }

		public string? PlantId { get; set; }

		public virtual Plant? Plant { get; set; }
	}
}
