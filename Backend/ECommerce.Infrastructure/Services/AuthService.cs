
using ECommerce.Application.Features.Auth.DTOs;
using ECommerce.Application.Features.Auth.Interfaces;
using ECommerce.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;

namespace ECommerce.Infrastructure.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly TokenService _tokenService;

        public AuthService(
            UserManager<AppUser> userManager,
            TokenService tokenService)
        {
            _userManager = userManager;
            _tokenService = tokenService;
        }

        public async Task<AuthModel> RegisterAsync(RegisterRequest request)
        {
            if (await _userManager.FindByEmailAsync(request.Email) is not null ||
                await _userManager.FindByNameAsync(request.UserName) is not null)
            {
                return new AuthModel
                {
                    Message = "Email or UserName is Already Registered!"
                };
            }

            var user = new AppUser
            {
                UserName = request.UserName,
                Email = request.Email,
                FullName = request.FullName
            };

            var result = await _userManager.CreateAsync(user, request.Password);

            if (!result.Succeeded)
            {
                var errors = string.Join(", ",
                    result.Errors.Select(e => e.Description));

                return new AuthModel { Message = errors };
            }

            var roleResult = await _userManager.AddToRoleAsync(user, "Customer");

            if (!roleResult.Succeeded)
            {
                var errors = string.Join(", ",
                    roleResult.Errors.Select(e => e.Description));

                return new AuthModel { Message = errors };
            }

            var tokenResult = await _tokenService.CreateToken(user);

            return new AuthModel
            {
                Message = "Registration completed successfully",
                IsAuthenticated = true,
                UserName = user.UserName ?? string.Empty,
                Email = user.Email ?? string.Empty,
                Roles = new List<string> { "Customer" },
                Token = tokenResult.Token,
                ExpiresOn = tokenResult.ExpiresOn
            };
        }

        public async Task<AuthModel> LoginAsync(LoginRequest request)
        {
            var authModel = new AuthModel();

            var user = await _userManager.FindByEmailAsync(request.Email);

            if (user is null ||
                !await _userManager.CheckPasswordAsync(user, request.Password))
            {
                authModel.Message = "Email or Password is incorrect!";
                return authModel;
            }

            var tokenResult = await _tokenService.CreateToken(user);

            var roles = await _userManager.GetRolesAsync(user);

            authModel.IsAuthenticated = true;
            authModel.Message = "Login completed successfully";
            authModel.Token = tokenResult.Token;
            authModel.ExpiresOn = tokenResult.ExpiresOn;
            authModel.Email = user.Email ?? string.Empty;
            authModel.UserName = user.UserName ?? string.Empty;
            authModel.Roles = roles.ToList();

            return authModel;
        }
    }
}
