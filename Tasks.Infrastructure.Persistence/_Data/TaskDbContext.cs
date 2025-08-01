using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tasks.Domain.Identity;

namespace Tasks.Infrastructure.Persistence._Data
{
	public class TaskDbContext : IdentityDbContext
	{
		public TaskDbContext(DbContextOptions<TaskDbContext> options) : base(options)
		{
		}

		protected override void OnModelCreating(ModelBuilder builder)
		{
			base.OnModelCreating(builder);

			builder.Entity<ApplicationUser>().Property(a => a.FullName).IsRequired();
		}

	}
}
