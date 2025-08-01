using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tasks.Domain.Contracts.Persistence;
using Tasks.Domain.Identity;
using Tasks.Infrastructure.Persistence._Data;

namespace Tasks.Infrastructure.Persistence._Data
{
	internal class TasksIdentityDbInitializer(TaskDbContext dbContext, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager) : ITasksIdentityDbInitializer
	{
		public async Task InitializeAsync()
		{
			var penddingMigrations = await dbContext.Database.GetPendingMigrationsAsync();

			if (penddingMigrations.Any())
			{
				await dbContext.Database.MigrateAsync();
			}
		}

		public async Task SeedAsync()
		{
			await roleManager.CreateAsync(new IdentityRole("User"));
			await roleManager.CreateAsync(new IdentityRole("Admin"));
		}
	}
}
