using Floral_Wisdom.Models.Entities;

namespace Floral_Wisdom.Services.ViewModels
{
	public class CareReminderViewModel
	{
		public string? Id { get; set; }

		public string? Remindertype { get; set; }

		public DateTime NextDueDate { get; set; }

		public string? PlantId { get; set; }

		public virtual Plant? Plant { get; set; }

		public string? UserId { get; set; }
	}
}
