using Floral_Wisdom.Models.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Floral_Wisdom.Data.Data
{
	public class FloralWisdomDbContext : IdentityDbContext<User>
	{
		public FloralWisdomDbContext(
			DbContextOptions<FloralWisdomDbContext> options)
			: base(options)
		{
		}

		public DbSet<Plant> Plants { get; set; }

		public DbSet<UserPlant> UserPlants { get; set; }

		public DbSet<DiseaseReport> DiseaseReports { get; set; }

		public DbSet<UserRequest> UserRequests { get; set; }

		public DbSet<CareReminder> CareReminders { get; set; }


		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			base.OnModelCreating(modelBuilder);

			// UserPlant many-to-many
			modelBuilder.Entity<UserPlant>()
				.HasKey(up => new { up.UserId, up.PlantId });


			modelBuilder.Entity<UserPlant>()
				.HasOne(up => up.User)
				.WithMany()
				.HasForeignKey(up => up.UserId)
				.OnDelete(DeleteBehavior.Restrict);


			modelBuilder.Entity<UserPlant>()
				.HasOne(up => up.Plant)
				.WithMany()
				.HasForeignKey(up => up.PlantId)
				.OnDelete(DeleteBehavior.Cascade);


			// Plants → User (IMPORTANT FIX)
			modelBuilder.Entity<Plant>()
				.HasOne(p => p.User)
				.WithMany()
				.HasForeignKey(p => p.UserId)
				.OnDelete(DeleteBehavior.Restrict);


			modelBuilder.Entity<DiseaseReport>()
				.HasOne(d => d.User)
				.WithMany()
				.HasForeignKey(d => d.UserId)
				.OnDelete(DeleteBehavior.Restrict);


			modelBuilder.Entity<CareReminder>()
				.HasOne(c => c.User)
				.WithMany()
				.HasForeignKey(c => c.UserId)
				.OnDelete(DeleteBehavior.Restrict);


			modelBuilder.Entity<UserRequest>()
				.HasOne(r => r.User)
				.WithMany()
				.HasForeignKey(r => r.UserId)
				.OnDelete(DeleteBehavior.Restrict);
		}
	}
}