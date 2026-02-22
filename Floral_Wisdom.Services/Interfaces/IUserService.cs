using Floral_Wisdom.Models.Entities;
using Floral_Wisdom.Services.ViewModels;

namespace Floral_Wisdom.Services.Interfaces
{
	public interface IUserService
    {
		Task<List<User>> GetAllAsync();
		Task<User?> GetByIdAsync(string id);
		Task CreateUserAsync(User userViewModel, string password);
		Task UpdateUserAsync(User userViewModel);
		Task DeleteUserAsync(string id);
	}
}
