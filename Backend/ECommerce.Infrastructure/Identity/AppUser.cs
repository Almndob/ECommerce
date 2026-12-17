
using ECommerce.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
namespace ECommerce.Infrastructure.Identity
{
    public class AppUser: IdentityUser
    {
        [Required]
        [MaxLength(250)]
        public string FullName { get; set; } = string.Empty;
        public DateTime CreatedAtUtc { get; set; }
        public bool IsActive { get; set; }= true;
        public ICollection<Order> Orders { get; set; } = null!;
    }
}
