using Floral_Wisdom.Data.Constants;
using Floral_Wisdom.Models.Entities;
using Microsoft.AspNetCore.Identity;

namespace Floral_Wisdom.Data.Seed;
public static class IdentitySeeder
{
	public static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
	{
		if (!await roleManager.RoleExistsAsync("Admin"))
			await roleManager.CreateAsync(new IdentityRole("Admin"));

		if (!await roleManager.RoleExistsAsync("User"))
			await roleManager.CreateAsync(new IdentityRole("User"));
	}

	public static async Task SeedAdminAsync(
		UserManager<User> userManager)
	{
		string email = "admin@floral.com";
		string password = "Admin123!";

		var user = await userManager.FindByEmailAsync(email);

		if (user == null)
		{
			user = new User
			{
				UserName = email,
				Email = email,
				FullName = "Administrator"
			};

			await userManager.CreateAsync(user, password);

			await userManager.AddToRoleAsync(user, "Admin");
		}
	}
}

