using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ECommerce.Application.Features.Products.DTOs
{
    public class UpdateProductRequest
    {
        [Required]
        [StringLength(225, MinimumLength = 2)]
        public string Name { get; set; } = string.Empty;

        [StringLength(100)]
        public string? Description { get; set; }

        [Range(0.01, double.MaxValue)]
        public decimal Price { get; set; }

        [Range(0, int.MaxValue)]
        public int StockQuantity { get; set; }
        [Range(1, int.MaxValue)]
        public int CategoryId { get; set; }
        public bool IsActive { get; set; }
    }
}
