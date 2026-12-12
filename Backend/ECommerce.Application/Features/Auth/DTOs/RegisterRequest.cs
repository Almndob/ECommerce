
using System.ComponentModel.DataAnnotations;

namespace ECommerce.Application.Features.Auth.DTOs
{
    public class RegisterRequest
    {
        [Required]
        [MaxLength(250)]
        public string FullName { get; set; } = string.Empty;

        //[Required]
        //[MaxLength(100)]
        //public string LastName { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string UserName { get; set; } = string.Empty;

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
