using Floral_Wisdom.Data.Data;
using Floral_Wisdom.Models.Entities;
using Floral_Wisdom.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Floral_Wisdom.Services.Implementations
{
	public class UserRequestService : IUserRequestService
	{
		private readonly FloralWisdomDbContext _context;

		public UserRequestService(FloralWisdomDbContext context)
		{
			_context = context;
		}

		public async Task<List<UserRequest>> GetAllAsync()
		{
			return await _context.UserRequests
								 .Include(ur => ur.User)
								 .Include(ur => ur.Plant)
								 .ToListAsync();
		}

		public async Task<UserRequest?> GetByIdAsync(string id)
		{
			return await _context.UserRequests
								 .Include(ur => ur.User)
								 .Include(ur => ur.Plant)
								 .FirstOrDefaultAsync(ur => ur.Id == id);
		}

		public async Task CreateUserRequestAsync(UserRequest userRequest)
		{
			userRequest.Id = Guid.NewGuid().ToString();

			await _context.UserRequests.AddAsync(userRequest);
			await _context.SaveChangesAsync();
		}

		public async Task UpdateUserRequestAsync(UserRequest userRequest)
		{
			_context.UserRequests.Update(userRequest);
			await _context.SaveChangesAsync();
		}

		public async Task DeleteUserRequestAsync(string id)
		{
			var userRequest = await _context.UserRequests.FindAsync(id);
			if (userRequest == null) return;

			_context.UserRequests.Remove(userRequest);
			await _context.SaveChangesAsync();
		}
	}
}
