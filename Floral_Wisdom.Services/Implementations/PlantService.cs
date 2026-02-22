using Floral_Wisdom.Data.Data;
using Floral_Wisdom.Models.Entities;
using Floral_Wisdom.Services.Interfaces;
using Floral_Wisdom.Services.ViewModels;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Floral_Wisdom.Services.Implementations
{
	public class PlantService : IPlantService
	{
		private readonly FloralWisdomDbContext _context;

		public PlantService(FloralWisdomDbContext context)
		{
			_context = context;
		}

		public async Task<List<Plant>> GetAllAsync()
		{
			return await _context.Plants.ToListAsync();
		}

		public async Task<Plant?> GetByIdAsync(string id)
		{
			return await _context.Plants.FindAsync(id);
		}

		public async Task CreatePlantAsync(Plant plant)
		{
			plant.Id = Guid.NewGuid().ToString();

			await _context.Plants.AddAsync(plant);
			await _context.SaveChangesAsync();
		}

		public async Task UpdatePlantAsync(Plant plant)
		{
			_context.Plants.Update(plant);
			await _context.SaveChangesAsync();
		}

		public async Task DeletePlantAsync(string id)
		{
			var plant = await _context.Plants.FindAsync(id);
			if (plant == null) return;

			_context.Plants.Remove(plant);
			await _context.SaveChangesAsync();
		}
	}
}
