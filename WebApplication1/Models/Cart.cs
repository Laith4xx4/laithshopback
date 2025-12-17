using System;
using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{

    public class Cart
    {
        public int CartId { get; set; }
        public int UserId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public DateTime AddedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        // Navigation Properties
        public virtual UserProfile?  User { get; set; }
        public virtual Product? Product { get; set; }
    }
}