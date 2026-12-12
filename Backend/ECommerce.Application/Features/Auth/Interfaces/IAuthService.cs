using ECommerce.Application.Features.Auth.DTOs;


namespace ECommerce.Application.Features.Auth.Interfaces
{
    public interface IAuthService
    {
        Task<AuthModel> RegisterAsync(RegisterRequest request);

        Task<AuthModel> LoginAsync(LoginRequest request);
    }
}
