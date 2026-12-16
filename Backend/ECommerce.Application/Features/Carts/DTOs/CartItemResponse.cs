using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.Features.Carts.DTOs
{
    public class CartItemResponse
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = null!;
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public decimal SubTatol { get; set; }
        public int AvailableStock { get; set; }
    }
}
