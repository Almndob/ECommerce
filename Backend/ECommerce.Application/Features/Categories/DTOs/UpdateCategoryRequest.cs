using System.ComponentModel.DataAnnotations;


namespace ECommerce.Application.Features.Categories.DTOs
{
    public class UpdateCategoryRequest
    {
        [Required]
        [StringLength(100, MinimumLength = 3)]
        public string Name { get; set; } = null!;
        [StringLength(500)]
        public string? Description { get; set; }

        public bool IsActive { get; set; }
    }
}
