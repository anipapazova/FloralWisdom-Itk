using Floral_Wisdom.Models.Entities;
using Floral_Wisdom.Services.Interfaces;
using Floral_Wisdom.Services.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Floral_Wisdom.Controllers
{
	[Authorize]
	public class PlantController : Controller
	{
		private readonly IPlantService _plantService;

		public PlantController(IPlantService plantService)
		{
			_plantService = plantService;
		}

		// GET: Plant
		public async Task<IActionResult> Index()
		{
			var plants = await _plantService.GetAllAsync();

			var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
			var isAdmin = User.IsInRole("Admin");

			if (!isAdmin)
				plants = plants.Where(p => p.UserId == userId).ToList();

			var viewModel = plants.Select(p => new PlantViewModel
			{
				Id = p.Id!,
				Name = p.Name,
				ScientificName = p.ScientificName!,
				Description = p.Description!,
				WateringFrequency = p.WateringFrequency,
				SunlightRequirement = p.SunlightRequirement!
			}).ToList();

			return View(viewModel);
		}

		// GET: Plant/Details/5
		public async Task<IActionResult> Details(string id)
		{
			if (string.IsNullOrEmpty(id)) return NotFound();

			var plant = await _plantService.GetByIdAsync(id);
			if (plant == null) return NotFound();

			var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
			var isAdmin = User.IsInRole("Admin");
			if (!isAdmin && plant.UserId != userId) return Forbid();

			return View(plant);
		}

		// GET: Plant/Create
		public IActionResult Create()
		{
			return View();
		}

		// POST: Plant/Create
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Create(PlantViewModel model)
		{
			if (!ModelState.IsValid) return View(model);

			var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

			var plant = new Plant
			{
				Name = model.Name,
				ScientificName = model.ScientificName,
				Description = model.Description,
				WateringFrequency = model.WateringFrequency,
				SunlightRequirement = model.SunlightRequirement,
				UserId = userId
			};

			await _plantService.CreatePlantAsync(plant);
			return RedirectToAction(nameof(Index));
		}

		// GET: Plant/Edit/5
		public async Task<IActionResult> Edit(string id)
		{
			if (string.IsNullOrEmpty(id)) return NotFound();

			var plant = await _plantService.GetByIdAsync(id);
			if (plant == null) return NotFound();

			var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
			var isAdmin = User.IsInRole("Admin");
			if (!isAdmin && plant.UserId != userId) return Forbid();

			return View(new PlantViewModel
			{
				Id = plant.Id!,
				Name = plant.Name,
				ScientificName = plant.ScientificName!,
				Description = plant.Description!,
				WateringFrequency = plant.WateringFrequency,
				SunlightRequirement = plant.SunlightRequirement!
			});
		}

		// POST: Plant/Edit/5
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Edit(string id, PlantViewModel model)
		{
			if (id != model.Id) return NotFound();

			var existingPlant = await _plantService.GetByIdAsync(id);
			if (existingPlant == null) return NotFound();

			var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
			var isAdmin = User.IsInRole("Admin");
			if (!isAdmin && existingPlant.UserId != userId) return Forbid();

			if (ModelState.IsValid)
			{
				existingPlant.Name = model.Name;
				existingPlant.ScientificName = model.ScientificName!;
				existingPlant.Description = model.Description!;
				existingPlant.WateringFrequency = model.WateringFrequency;
				existingPlant.SunlightRequirement = model.SunlightRequirement!;

				await _plantService.UpdatePlantAsync(existingPlant);
				return RedirectToAction(nameof(Index));
			}

			return View(model);
		}

		// GET: Plant/Delete/5
		public async Task<IActionResult> Delete(string id)
		{
			if (string.IsNullOrEmpty(id)) return NotFound();

			var plant = await _plantService.GetByIdAsync(id);
			if (plant == null) return NotFound();

			var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
			var isAdmin = User.IsInRole("Admin");
			if (!isAdmin && plant.UserId != userId) return Forbid();

			return View(plant);
		}

		// POST: Plant/Delete/5
		[HttpPost, ActionName("Delete")]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> DeleteConfirmed(string id)
		{
			var plant = await _plantService.GetByIdAsync(id);
			if (plant == null) return NotFound();

			var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
			var isAdmin = User.IsInRole("Admin");
			if (!isAdmin && plant.UserId != userId) return Forbid();

			await _plantService.DeletePlantAsync(id);
			return RedirectToAction(nameof(Index));
		}
	}
}