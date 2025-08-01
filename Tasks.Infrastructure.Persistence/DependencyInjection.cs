using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tasks.Domain.Contracts.Persistence;
using Tasks.Infrastructure.Persistence._Data;

namespace Tasks.Infrastructure.Persistence
{
	public static class DependencyInjection
	{
		public static IServiceCollection AddPersistenceServices(this IServiceCollection services, IConfiguration configuration)
		{

			services.AddDbContext<TaskDbContext>(options =>
			{
				options
				.UseLazyLoadingProxies()
				.UseSqlServer(configuration.GetConnectionString("TaskContext"));
			});

			services.AddScoped<ITasksIdentityDbInitializer, TasksIdentityDbInitializer>();
			return services;
		}
	}
}
