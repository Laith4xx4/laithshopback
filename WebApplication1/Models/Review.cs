using System;
using System.ComponentModel.DataAnnotations;
namespace WebApplication1.Models
{

    public class Review
    {
        public int ReviewId { get; set; }
        public int UserId { get; set; }
        public int ProductId { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public bool IsApproved { get; set; } = false;

        // Navigation Properties
        public virtual UserProfile User { get; set; }
        public virtual Product Product { get; set; }
    }
}