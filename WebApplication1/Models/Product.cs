using System.ComponentModel.DataAnnotations.Schema;
using System;
using System.Collections.Generic;

namespace WebApplication1.Models
{
    public class Product
    {
        public int ProductId { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public decimal? DiscountPrice { get; set; }
        public int StockQuantity { get; set; }
        
      
        public int CategoryId { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public decimal? AverageRating { get; set; }

        // Navigation Properties
        public virtual Category? Category { get; set; }
        public virtual ICollection<ProductImage> ProductImages { get; set; } = new List<ProductImage>();
        public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();
        public virtual ICollection<Cart> Carts { get; set; } = new List<Cart>();
        public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();

        // خاصية ليست في قاعدة البيانات - لاستقبال الملفات من النموذج
        [NotMapped]
        public IFormFile? MainImageFile { get; set; }
        
        [NotMapped]
        public List<IFormFile>? GalleryImageFiles { get; set; }
    }
}
