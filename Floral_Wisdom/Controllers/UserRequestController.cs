using Floral_Wisdom.Models.Entities;
using Floral_Wisdom.Services.Implementations;
using Floral_Wisdom.Services.Interfaces;
using Floral_Wisdom.Services.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;

namespace Floral_Wisdom.Controllers
{
	public class UserRequestController : Controller
	{
		private readonly IUserRequestService _userRequestService;
		private readonly IUserService _userService;

		public UserRequestController(
			IUserRequestService userRequestService,
			IUserService userService)
		{
			_userRequestService = userRequestService;
			_userService = userService;
		}

		// GET: UserRequest
		public async Task<IActionResult> Index()
		{
			var requests = await _userRequestService.GetAllAsync();

			var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
			var isAdmin = User.IsInRole("Admin");

			if (!isAdmin)
				requests = requests.Where(r => r.UserId == userId).ToList();

			return View(requests);
		}

		// GET: UserRequest/Create
		public IActionResult Create()
		{
			return View();
		}

		// POST: UserRequest/Create
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Create(UserRequestViewModel model)
		{
			var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
			if (string.IsNullOrEmpty(userId))
				return Unauthorized();

			model.UserId = userId;

			if (string.IsNullOrEmpty(model.Id))
				model.Id = Guid.NewGuid().ToString();

			if (!ModelState.IsValid)
			{
				return View(model);
			}

			var userRequest = new UserRequest
			{
				Id = model.Id,
				Name = model.Name,
				WorkHours = model.WorkHours,
				PlantType = model.PlantType,
				Colour = model.Colour,
				UserId = model.UserId
			};

			await _userRequestService.CreateUserRequestAsync(userRequest);

			return RedirectToAction(nameof(Index));
		}

		// GET: UserRequest/Edit/5
		public async Task<IActionResult> Edit(string id)
		{
			if (string.IsNullOrEmpty(id))
				return NotFound();

			var request = await _userRequestService.GetByIdAsync(id);
			if (request == null)
				return NotFound();

			var model = new UserRequestViewModel
			{
				Id = request.Id,
				Name = request.Name,
				WorkHours = request.WorkHours,
				PlantType = request.PlantType,
				Colour = request.Colour,
				UserId = request.UserId
			};

			await PopulateUsersDropdown(model.UserId);

			return View(model);
		}

		// POST: UserRequest/Edit/5
		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> Edit(string id, UserRequestViewModel model)
		{
			if (id != model.Id)
				return NotFound();

			if (!ModelState.IsValid)
			{
				await PopulateUsersDropdown(model.UserId);
				return View(model);
			}

			var existingRequest = await _userRequestService.GetByIdAsync(id);

			if (existingRequest == null)
				return NotFound();

			existingRequest.Name = model.Name;
			existingRequest.WorkHours = model.WorkHours;
			existingRequest.PlantType = model.PlantType;
			existingRequest.Colour = model.Colour;
			existingRequest.UserId = model.UserId;

			await _userRequestService.UpdateUserRequestAsync(existingRequest);

			return RedirectToAction(nameof(Index));
		}

		// GET: UserRequest/Delete/5
		public async Task<IActionResult> Delete(string id)
		{
			if (string.IsNullOrEmpty(id)) return NotFound();

			var request = await _userRequestService.GetByIdAsync(id);
			if (request == null) return NotFound();

			return View(request);
		}

		// POST: UserRequest/Delete/5
		[HttpPost, ActionName("Delete")]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> DeleteConfirmed(string id)
		{
			await _userRequestService.DeleteUserRequestAsync(id);
			return RedirectToAction(nameof(Index));
		}

		public async Task<IActionResult> Details(string id)
		{
			if (string.IsNullOrEmpty(id))
				return NotFound();

			var request = await _userRequestService.GetByIdAsync(id);

			if (request == null)
				return NotFound();

			var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
			var isAdmin = User.IsInRole("Admin");

			if (!isAdmin && request.UserId != userId)
				return Unauthorized();

			return View(request);
		}

		private async Task PopulateUsersDropdown(string? selectedUserId = null)
		{
			var users = await _userService.GetAllAsync();

			ViewData["UserId"] = users
				.Select(u => new SelectListItem
				{
					Value = u.Id,
					Text = u.UserName,
					Selected = u.Id == selectedUserId
				})
				.ToList();
		}
	}
}