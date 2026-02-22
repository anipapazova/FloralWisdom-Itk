using Floral_Wisdom.Models.Entities;
using Floral_Wisdom.Services.Implementations;
using Floral_Wisdom.Services.Interfaces;
using Floral_Wisdom.Services.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;

namespace Floral_Wisdom.Controllers
{
	public class DiseaseReportsController : Controller
	{
		private readonly IDiseaseReportService _diseaseReportService;
		private readonly IPlantService _plantService;

		public DiseaseReportsController(IDiseaseReportService diseaseReportService, IPlantService plantService)
		{
			_diseaseReportService = diseaseReportService;
			_plantService = plantService;
		}

		public async Task<IActionResult> Index()
		{
			var reports = await _diseaseReportService.GetAllAsync();
			var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
			var isAdmin = User.IsInRole("Admin");

			if (!isAdmin)
				reports = reports.Where(r => r.UserId == userId).ToList();

			return View(reports);
		}

		public async Task<IActionResult> Create()
		{
			await PopulatePlantsDropdown();
			return View();
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Create(DiseaseReportViewModel model)
		{
			if (!ModelState.IsValid)
			{
				await PopulatePlantsDropdown(model.PlantId);
				return View(model);
			}

			var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
			if (string.IsNullOrEmpty(userId))
				return Unauthorized();

			var diseaseReport = new DiseaseReport
			{
				Id = Guid.NewGuid().ToString(),
				Description = model.Description,
				Diagnosis = model.Diagnosis,
				RecommendedTreatment = model.RecommendedTreatment,
				PlantId = model.PlantId,
				UserId = userId
			};

			await _diseaseReportService.CreateDiseaseReportAsync(diseaseReport);

			return RedirectToAction(nameof(Index));
		}

		public async Task<IActionResult> Edit(string id)
		{
			if (id == null) return NotFound();

			var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
			if (userId == null) return Unauthorized();

			var report = await _diseaseReportService.GetByIdAsync(id);

			if (report == null || report.UserId != userId)
			{
				return NotFound();
			}

			var model = new DiseaseReportViewModel
			{
				Id = report.Id,
				Description = report.Description,
				Diagnosis = report.Diagnosis,
				RecommendedTreatment = report.RecommendedTreatment,
				PlantId = report.PlantId
			};

			await PopulatePlantsDropdown(model.PlantId);

			return View(model);
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Edit(string id, DiseaseReportViewModel model)
		{
			if (id != model.Id) return NotFound();

			var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
			if (userId == null) return Unauthorized();

			if (!ModelState.IsValid)
			{
				await PopulatePlantsDropdown(model.PlantId);
				return View(model);
			}

			var existingReport = await _diseaseReportService.GetByIdAsync(id);

			if (existingReport == null || existingReport.UserId != userId)
			{
				return NotFound();
			}

			existingReport.Description = model.Description;
			existingReport.Diagnosis = model.Diagnosis;
			existingReport.RecommendedTreatment = model.RecommendedTreatment;
			existingReport.PlantId = model.PlantId;

			await _diseaseReportService.UpdateDiseaseReportAsync(existingReport);

			return RedirectToAction(nameof(Index));
		}

		public async Task<IActionResult> Delete(string id)
		{
			var report = await _diseaseReportService.GetByIdAsync(id);
			if (report == null) return NotFound();

			return View(report);
		}

		[HttpPost, ActionName("Delete")]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> DeleteConfirmed(string id)
		{
			await _diseaseReportService.DeleteDiseaseReportAsync(id);
			return RedirectToAction(nameof(Index));
		}

		public async Task<IActionResult> Details(string id)
		{
			if (string.IsNullOrEmpty(id))
				return NotFound();

			var request = await _diseaseReportService.GetByIdAsync(id);

			if (request == null)
				return NotFound();

			var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
			var isAdmin = User.IsInRole("Admin");

			if (!isAdmin && request.UserId != userId)
				return Unauthorized();

			return View(request);
		}

		private async Task PopulatePlantsDropdown(string? selectedPlantId = null)
		{
			var plants = await _plantService.GetAllAsync();
			var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
			var isAdmin = User.IsInRole("Admin");

			if (!isAdmin)
				plants = plants.Where(p => p.UserId == userId).ToList();

			ViewData["PlantId"] = plants
				.Select(p => new SelectListItem
				{
					Value = p.Id,
					Text = p.Name,
					Selected = p.Id == selectedPlantId
				}).ToList();
		}
	}
}