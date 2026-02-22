using Floral_Wisdom.Models.Entities;
using Floral_Wisdom.Services.ViewModels;

namespace Floral_Wisdom.Services.Interfaces
{
	public interface IUserRequestService
    {
		Task<List<UserRequest>> GetAllAsync();
		Task<UserRequest?> GetByIdAsync(string id);
		Task CreateUserRequestAsync(UserRequest userRequestViewModel);
		Task UpdateUserRequestAsync(UserRequest userRequestViewModel);
		Task DeleteUserRequestAsync(string id);
	}
}
