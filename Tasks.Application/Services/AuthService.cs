using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Tasks.Application.Abstraction.Models;
using Tasks.Application.Abstraction.Services;
using Tasks.Domain.Identity;
using Tasks.Shared.AppSettings;
using Tasks.Shared.ErrorModoule.Exeptions;

namespace Tasks.Application.Services
{
	internal class AuthService(IOptions<JwtSettings> jwtSettings,
		UserManager<ApplicationUser> userManager,
		SignInManager<ApplicationUser> signInManager) : IAuthService
	{
		private readonly JwtSettings _jwtSettings = jwtSettings.Value;

		public async Task<string> LoginAsync(LoginDto loginDto)
		{
			var user = await userManager.Users.Where(u => u.Email == loginDto.Email).FirstOrDefaultAsync();
			if (user == null)
				throw new UnAuthorizedExeption("Invalid Login");

			var result = await signInManager.CheckPasswordSignInAsync(user, loginDto.Password, lockoutOnFailure: true);

			//if (!user.EmailConfirmed)
			//	throw new UnAuthorizedExeption("Email is not Confirmed");

			if (result.IsLockedOut)
				throw new UnAuthorizedExeption("Email is Locked Out");

			if (!result.Succeeded)
				throw new UnAuthorizedExeption("Invalid Login");


			var response = await GenerateTokenAsync(user);

			return response;

		}

		public async Task<ReturnUserDto> RegisterAsync(RegisterDto registerDto)
		{
			var existingEmail = await userManager.Users
				.FirstOrDefaultAsync(u => u.Email == registerDto.Email);

			if (existingEmail != null)
				throw new BadRequestExeption("Email is Already Registered");

			var user = new ApplicationUser
			{
				FullName = registerDto.FullName,
				Email = registerDto.Email,
				UserName = registerDto.Email,
				PhoneNumber = registerDto.PhoneNumber
			};
			var result = await userManager.CreateAsync(user, registerDto.Password);
			if (!result.Succeeded)
			{
				var errors = string.Join(", ", result.Errors.Select(e => e.Description));
				throw new BadRequestExeption($"Registration failed: {errors}");
			}
			await userManager.AddToRoleAsync(user, "User");

			await userManager.UpdateAsync(user);

			var response = new ReturnUserDto
			{
				Id = user.Id,
				FullName = user.FullName,
				PhoneNumber = user.PhoneNumber!,
				Email = user.Email!
			};

			return response;


		}

		private async Task<string> GenerateTokenAsync(ApplicationUser user)
		{
			var userClaims = await userManager.GetClaimsAsync(user);
			var rolesAsClaims = new List<Claim>();

			var roles = await userManager.GetRolesAsync(user);


			foreach (var role in roles)
				rolesAsClaims.Add(new Claim(ClaimTypes.Role, role.ToString()));

			IEnumerable<Claim> claims;


			claims = new List<Claim>()
				{
				new Claim(ClaimTypes.PrimarySid,user.Id),
				new Claim(ClaimTypes.Email,user.Email!),
				new Claim(ClaimTypes.MobilePhone,user.PhoneNumber!)
				}
		   .Union(userClaims)
		   .Union(rolesAsClaims);

			var symmetricSecurityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Key));
			var signingCredentials = new SigningCredentials(symmetricSecurityKey, SecurityAlgorithms.HmacSha256);

			var tokenObj = new JwtSecurityToken(

				issuer: _jwtSettings.Issuer,
				audience: _jwtSettings.Audience,
				expires: DateTime.UtcNow.AddDays(_jwtSettings.DurationInDays),
				claims: claims,
				signingCredentials: signingCredentials
				);


			return new JwtSecurityTokenHandler().WriteToken(tokenObj);
		}

	}
}
