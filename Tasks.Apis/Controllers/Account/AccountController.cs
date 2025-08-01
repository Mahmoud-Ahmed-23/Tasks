using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Tasks.Apis.Controllers.Controllers.Base;
using Tasks.Application.Abstraction.Models;
using Tasks.Application.Abstraction.Services;

namespace Tasks.Apis.Controllers.Account
{
	public class AccountController(IAuthService authService) : BaseApiController
	{
		[HttpPost("login")]
		public async Task<ActionResult<string>> Login(LoginDto loginDto)
		{
			var result = await authService.LoginAsync(loginDto);
			return Ok(result);
		}


		[HttpPost("register")]
		public async Task<ActionResult<ReturnUserDto>> Register(RegisterDto registerDto)
		{
			var result = await authService.RegisterAsync(registerDto);
			return Ok(result);
		}
	}
}
