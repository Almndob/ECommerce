

using System.ComponentModel.DataAnnotations;

namespace ECommerce.Application.Features.Auth.DTOs
{
    public class LoginRequest
    {
        [Required]
        [EmailAddress]
        [MaxLength(128)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MinLength(8)]
        [MaxLength(256)]
        public string Password { get; set; } = string.Empty;
    }
}
