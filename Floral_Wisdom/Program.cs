using Floral_Wisdom.Data;
using Floral_Wisdom.Data.Data;
using Floral_Wisdom.Data.Seed;
using Floral_Wisdom.Models.Entities;
using Floral_Wisdom.Services.Implementations;
using Floral_Wisdom.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;


namespace Floral_Wisdom
{
	public class Program
	{
		public static async Task Main(string[] args)
		{
			var builder = WebApplication.CreateBuilder(args);

			// DbContext
			var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
								   ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
			builder.Services.AddDbContext<FloralWisdomDbContext>(options =>
				options.UseSqlServer(connectionString));

			// Identity
			builder.Services.AddDefaultIdentity<User>(options => options.SignIn.RequireConfirmedAccount = false)
				.AddRoles<IdentityRole>()
				.AddEntityFrameworkStores<FloralWisdomDbContext>();

			// Register all your services BEFORE building the app
			builder.Services.AddScoped<IPlantService, PlantService>();
			builder.Services.AddScoped<ICareReminderService, CareReminderService>();
			builder.Services.AddScoped<IUserService, UserService>();
			builder.Services.AddScoped<IDiseaseReportService, DiseaseReportService>();
			builder.Services.AddScoped<IUserRequestService, UserRequestService>();

			// MVC
			builder.Services.AddControllersWithViews();
			builder.Services.AddRazorPages();

			var app = builder.Build();

			// Seed roles etc.
			using (var scope = app.Services.CreateScope())
			{
				var services = scope.ServiceProvider;

				var roleManager =
					services.GetRequiredService<RoleManager<IdentityRole>>();

				var userManager =
					services.GetRequiredService<UserManager<User>>();

				await IdentitySeeder.SeedRolesAsync(roleManager);
				await IdentitySeeder.SeedAdminAsync(userManager);
			}

			// Middleware
			if (app.Environment.IsDevelopment())
			{
				app.UseMigrationsEndPoint();
			}
			else
			{
				app.UseExceptionHandler("/Home/Error");
				app.UseHsts();
			}

			app.UseHttpsRedirection();
			app.UseStaticFiles();
			app.UseRouting();
			app.UseAuthentication();
			app.UseAuthorization();

			app.MapControllerRoute(
				name: "default",
				pattern: "{controller=Home}/{action=Index}/{id?}");
			app.MapRazorPages();

			app.Run();
		}
	}
}