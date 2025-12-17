using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class ProductImage
    {
        public int ProductImageId { get; set; }

        [Required]
        public int ProductId { get; set; }

        [Required]
        [StringLength(500)]
        public string ImageUrl { get; set; }

        public int DisplayOrder { get; set; }

        // Navigation Property
        public virtual Product Product { get; set; }
    }
}
