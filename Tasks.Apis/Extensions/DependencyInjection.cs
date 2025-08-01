
using Microsoft.AspNetCore.Mvc;
using Tasks.Apis.Services;
using Tasks.Application.Abstraction;
using Tasks.Shared.ErrorModoule.Errors;

namespace Tasks.Apis.Extensions
{
    public static class DependencyInjection
    {

        public static IServiceCollection RegesteredPresestantLayer(this IServiceCollection services)
        {
            services.AddScoped(typeof(ILoggedInUserService), typeof(LoggedInUserService));


            #region Swagger
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen();

            #endregion

            services.AddHttpContextAccessor();


            services.AddControllers().ConfigureApiBehaviorOptions(options =>
            {
                options.SuppressModelStateInvalidFilter = false;
                options.InvalidModelStateResponseFactory = (actionContext =>
                {
                    var Errors = actionContext.ModelState.Where(e => e.Value!.Errors.Count() > 0)
                                                .SelectMany(e => e.Value!.Errors).Select(e => e.ErrorMessage);

                    return new BadRequestObjectResult(new ApiValidationErrorResponse() { Errors = Errors });

                });
            }
            );


            #region CORS
            // To Do Allow SpecificOrigins
            services.AddCors(corsOptions =>
              {
                  corsOptions.AddPolicy("TasksPolicy", policyBuilder =>
                  {
                      policyBuilder.AllowAnyHeader()
                                   .AllowAnyMethod()
                                   .AllowAnyOrigin(); // Allow all domains
                  });
              });

            #endregion

            return services;
        }

    }
}
