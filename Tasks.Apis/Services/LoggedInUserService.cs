using System.Security.Claims;
using Tasks.Application.Abstraction;

namespace Tasks.Apis.Services
{
	public class LoggedInUserService : ILoggedInUserService
	{
		private readonly IHttpContextAccessor? _httpcontextAccessor;
		public string? UserId { get; set; }

		public LoggedInUserService(IHttpContextAccessor? contextAccessor)
		{
			_httpcontextAccessor = contextAccessor;


			UserId = _httpcontextAccessor?.HttpContext?.User.FindFirstValue(ClaimTypes.PrimarySid);
		}

	}
}
