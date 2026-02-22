using Floral_Wisdom.Data.Data;
using Floral_Wisdom.Models.Entities;
using Floral_Wisdom.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Floral_Wisdom.Services.Implementations
{
	public class CareReminderService : ICareReminderService
	{
		private readonly FloralWisdomDbContext _context;

		public CareReminderService(FloralWisdomDbContext context)
		{
			_context = context;
		}

		public async Task<List<CareReminder>> GetAllAsync()
		{
			return await _context.CareReminders
								 .Include(c => c.Plant)
								 .Include(c => c.User)
								 .ToListAsync();
		}

		public async Task<List<CareReminder>> GetAllByUserIdAsync(string userId)
		{
			return await _context.CareReminders
								 .Include(c => c.Plant)
								 .Where(c => c.UserId == userId)
								 .ToListAsync();
		}

		public async Task<CareReminder?> GetByIdAsync(string id)
		{
			return await _context.CareReminders
								 .Include(c => c.Plant)
								 .Include(c => c.User)
								 .FirstOrDefaultAsync(c => c.Id == id);
		}

		public async Task CreateCareReminderAsync(CareReminder reminder)
		{
			_context.CareReminders.Add(reminder);
			await _context.SaveChangesAsync();
		}

		public async Task UpdateCareReminderAsync(CareReminder reminder)
		{
			_context.CareReminders.Update(reminder);
			await _context.SaveChangesAsync();
		}

		public async Task DeleteCareReminderAsync(string id)
		{
			var reminder = await _context.CareReminders.FindAsync(id);
			if (reminder != null)
			{
				_context.CareReminders.Remove(reminder);
				await _context.SaveChangesAsync();
			}
		}
	}
}