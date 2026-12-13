using ECommerce.Application.Common.Security;
using System.Security.Claims;

namespace ECommerce.API.Security
{
    /// <summary>
    /// Provides access to the current authenticated user's information
    /// from the HTTP context.
    /// </summary>
    public class CurrentUserService : IcurrentUserService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
         public CurrentUserService(IHttpContextAccessor contextAccessor)
        {
            _httpContextAccessor = contextAccessor;
        }

        /// <summary>
        /// Gets the ID of the current user from the authentication claims.
        /// </summary>
        /// <remarks>
        /// Returns null if no authenticated user is available.
        /// </remarks>
        public string? UserId => 
            _httpContextAccessor.HttpContext?
            .User.
            FindFirstValue(ClaimTypes.NameIdentifier);

        /// <summary>
        /// Indicates whether the current user is authenticated.
        /// </summary>
        public bool IsAuthenticated => 
            _httpContextAccessor.HttpContext?
            .User
            .Identity?
            .IsAuthenticated == true;
    }
}
