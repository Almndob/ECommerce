using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.Features.Products.DTOs
{
    //used for display a product in details
    public class ProductResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }

        public decimal Price { get; set; }

        public int StockQuantity { get; set; }

        public bool IsActive { get; set; }

        public DateTime CreatedAtUtc { get; set; }
        public DateTime? UpdatedAtUtc { get; set; }

        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;

    }
}
