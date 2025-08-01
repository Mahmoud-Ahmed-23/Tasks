using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tasks.Application.Abstraction.Models
{
	public class RegisterDto
	{
		public required string FullName { get; set; }
		public required string Email { get; set; }
		public required string Password { get; set; }
		public string? PhoneNumber { get; set; }

	}
}
