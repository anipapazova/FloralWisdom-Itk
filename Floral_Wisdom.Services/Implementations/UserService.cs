using Floral_Wisdom.Models.Entities;
using Floral_Wisdom.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Floral_Wisdom.Services.Implementations
{
	public class UserService : IUserService
	{
		private readonly UserManager<User> _userManager;

		public UserService(UserManager<User> userManager)
		{
			_userManager = userManager;
		}

		public async Task<List<User>> GetAllAsync()	
		{
			return await _userManager.Users.ToListAsync();
		}

		public async Task<User?> GetByIdAsync(string id)
		{
			return await _userManager.FindByIdAsync(id);
		}

		public async Task CreateUserAsync(User user, string password)
		{
			if (user == null) throw new ArgumentNullException(nameof(user));

			user.Id = Guid.NewGuid().ToString();

			var result = await _userManager.CreateAsync(user, password);
			if (!result.Succeeded)
			{
				var errors = string.Join(", ", result.Errors);
				throw new Exception($"Failed to create user: {errors}");
			}
		}

		public async Task UpdateUserAsync(User user)
		{
			if (user == null) throw new ArgumentNullException(nameof(user));

			var existingUser = await _userManager.FindByIdAsync(user.Id);
			if (existingUser == null) throw new Exception("User not found");

			existingUser.FullName = user.FullName;
			existingUser.Email = user.Email;
			existingUser.UserName = user.UserName;

			var result = await _userManager.UpdateAsync(existingUser);
			if (!result.Succeeded)
			{
				var errors = string.Join(", ", result.Errors);
				throw new Exception($"Failed to update user: {errors}");
			}
		}

		public async Task DeleteUserAsync(string id)
		{
			var user = await _userManager.FindByIdAsync(id);
			if (user == null) return;

			var result = await _userManager.DeleteAsync(user);
			if (!result.Succeeded)
			{
				var errors = string.Join(", ", result.Errors);
				throw new Exception($"Failed to delete user: {errors}");
			}
		}
	}
}
