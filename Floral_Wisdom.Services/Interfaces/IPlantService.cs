using Floral_Wisdom.Models.Entities;
using Floral_Wisdom.Services.ViewModels;

namespace Floral_Wisdom.Services.Interfaces
{
	public interface IPlantService
    {
		Task<List<Plant>> GetAllAsync();
		Task<Plant?> GetByIdAsync(string id);
		Task CreatePlantAsync(Plant plant);
		Task UpdatePlantAsync(Plant plant);
		Task DeletePlantAsync(string id);
	}
}
