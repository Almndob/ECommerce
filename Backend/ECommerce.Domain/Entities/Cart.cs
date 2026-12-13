using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Domain.Entities
{
    public class Cart
    {
        public int Id { get; set; }
        
        public string UserId { get; set; } = string.Empty;
        public DateTime CreatedUtc { get; set; }
        public DateTime? UpdatedUtc { get; set; }
        public ICollection<CartItem> Items { get; set; } = new List<CartItem>();
    }
}
