using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Tasks.Application.Abstraction.Models;

namespace Tasks.Application.Abstraction.Services
{
	public interface IAuthService
	{
		Task<string> LoginAsync(LoginDto loginDto);
		Task<ReturnUserDto> RegisterAsync(RegisterDto registerDto);

	}
}
