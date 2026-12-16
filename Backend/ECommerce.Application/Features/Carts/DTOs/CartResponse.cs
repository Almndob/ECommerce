using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Application.Features.Carts.DTOs
{
    public class CartResponse
    {
        public int Id { get; set; }
        public IReadOnlyList<CartItemResponse> Items { get; set; }= new List<CartItemResponse>();
        public decimal EstimatedTotal { get; set; }
    }
}
