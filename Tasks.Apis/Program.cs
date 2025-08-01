using System.Threading.Tasks;
using Tasks.Apis.Extensions;
using Tasks.Apis.Middlewares;
using Tasks.Application;
using Tasks.Infrastructure.Persistence;

namespace Tasks.Apis
{
	public class Program
	{
		public static async Task Main(string[] args)
		{
			var builder = WebApplication.CreateBuilder(args);

			// Add services to the container.

			builder.Services.AddControllers();
			// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
			builder.Services.AddOpenApi();

			builder.Services.AddPersistenceServices(builder.Configuration);
			builder.Services.AddApplicationServices();
			builder.Services.RegesteredPresestantLayer();
			builder.Services.AddIdentityServices(builder.Configuration);


			var app = builder.Build();

			await app.InitializerCarCareIdentityContextAsync();

			app.UseMiddleware<ExeptionHandlerMiddleware>();

			// Configure the HTTP request pipeline.
			if (app.Environment.IsDevelopment())
			{
				app.MapOpenApi();
				app.UseSwagger();
				app.UseSwaggerUI();
			}

			app.UseHttpsRedirection();

			app.UseStatusCodePagesWithReExecute("/Errors/{0}");

			app.UseStaticFiles();

			app.UseCors("TasksPolicy");

			app.UseAuthentication();

			app.UseAuthorization();


			app.MapControllers();

			app.Run();
		}
	}
}
