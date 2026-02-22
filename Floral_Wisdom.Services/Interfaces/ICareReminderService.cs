using Floral_Wisdom.Models.Entities;
using Floral_Wisdom.Services.ViewModels;

namespace Floral_Wisdom.Services.Interfaces
{
    public interface ICareReminderService
    {
        Task<List<CareReminder>> GetAllAsync();
        Task<CareReminder?> GetByIdAsync(string id);
        Task CreateCareReminderAsync(CareReminder careReminder);
        Task UpdateCareReminderAsync(CareReminder careReminder);
        Task DeleteCareReminderAsync(string id);
		Task<List<CareReminder>> GetAllByUserIdAsync(string userId);
	}
}
