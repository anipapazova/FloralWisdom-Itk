using Floral_Wisdom.Data.Data;
using Floral_Wisdom.Models.Entities;
using Floral_Wisdom.Services.Interfaces;
using Floral_Wisdom.Services.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Floral_Wisdom.Controllers
{
	[Authorize]
	public class CareReminderController : Controller
	{
		private readonly ICareReminderService _careReminderService;
		private readonly IPlantService _plantService;
		private readonly FloralWisdomDbContext _context;

		public CareReminderController(ICareReminderService careReminderService,
									  IPlantService plantService,
									  FloralWisdomDbContext context)
		{
			_careReminderService = careReminderService;
			_plantService = plantService;
			_context = context;
		}

		public async Task<IActionResult> Index()
		{
			var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
			var reminders = await _careReminderService.GetAllByUserIdAsync(userId);
			return View(reminders);
		}

		public async Task<IActionResult> Details(string id)
		{
			if (id == null) return NotFound();

			var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
			if (userId == null) return Unauthorized();

			var reminder = await _careReminderService.GetByIdAsync(id);

			if (reminder == null || reminder.UserId != userId)
			{
				return NotFound();
			}

			return View(reminder);
		}

		public async Task<IActionResult> Create()
		{
			await PopulatePlantsDropdown();
			return View();
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Create(CareReminderViewModel model)
		{
			if (!ModelState.IsValid)
			{
				await PopulatePlantsDropdown(model.PlantId);
				return View(model);
			}

			var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
			if (string.IsNullOrEmpty(userId))
				return Unauthorized();

			var careReminder = new CareReminder
			{
				Id = Guid.NewGuid().ToString(),
				ReminderType = model.Remindertype,
				NextDueDate = model.NextDueDate,
				PlantId = model.PlantId,
				UserId = userId
			};

			await _careReminderService.CreateCareReminderAsync(careReminder);

			return RedirectToAction(nameof(Index));
		}

		public async Task<IActionResult> Edit(string id)
		{
			if (id == null) return NotFound();

			var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
			if (userId == null) return Unauthorized();

			var reminder = await _careReminderService.GetByIdAsync(id);

			if (reminder == null || reminder.UserId != userId)
			{
				return NotFound();
			}

			var model = new CareReminderViewModel
			{
				Id = reminder.Id,
				Remindertype = reminder.ReminderType,
				NextDueDate = reminder.NextDueDate,
				PlantId = reminder.PlantId
			};

			await PopulatePlantsDropdown(model.PlantId);
			return View(model);
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Edit(string id, CareReminderViewModel model)
		{
			if (id != model.Id) return NotFound();

			var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
			if (userId == null) return Unauthorized();

			if (!ModelState.IsValid)
			{
				await PopulatePlantsDropdown(model.PlantId);
				return View(model);
			}

			var existingReminder = await _careReminderService.GetByIdAsync(id);
			if (existingReminder == null || existingReminder.UserId != userId)
			{
				return NotFound();
			}

			existingReminder.ReminderType = model.Remindertype;
			existingReminder.NextDueDate = model.NextDueDate;
			existingReminder.PlantId = model.PlantId;

			await _careReminderService.UpdateCareReminderAsync(existingReminder);

			return RedirectToAction(nameof(Index));
		}

		public async Task<IActionResult> Delete(string id)
		{
			if (id == null)
				return NotFound();

			var reminder = await _careReminderService.GetByIdAsync(id);
			if (reminder == null)
				return NotFound();

			var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
			if (reminder.UserId != userId)
				return Forbid();

			return View(reminder);
		}

		[HttpPost, ActionName("Delete")]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> DeleteConfirmed(string id)
		{
			var reminder = await _careReminderService.GetByIdAsync(id);
			if (reminder == null)
				return NotFound();

			var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
			if (reminder.UserId != userId)
				return Forbid();

			await _careReminderService.DeleteCareReminderAsync(id);

			return RedirectToAction(nameof(Index));
		}

		private async Task PopulatePlantsDropdown(string? selectedPlantId = null)
		{
			var plants = await _plantService.GetAllAsync();
			ViewData["PlantId"] = plants
				.Select(p => new SelectListItem
				{
					Value = p.Id!,
					Text = p.Name,
					Selected = p.Id == selectedPlantId
				})
				.ToList();
		}
	}
}