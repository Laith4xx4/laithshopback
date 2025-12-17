using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WebApplication1.ViewModels
{
    public class ProductViewModel
    {
        public int ProductId { get; set; }

        [Required(ErrorMessage = "اسم المنتج مطلوب")]
        [StringLength(200, ErrorMessage = "اسم المنتج يجب ألا يتجاوز 200 حرف")]
        public string Name { get; set; }

        [StringLength(1000, ErrorMessage = "الوصف يجب ألا يتجاوز 1000 حرف")]
        public string Description { get; set; }

        [Required(ErrorMessage = "السعر مطلوب")]
        [Range(0.01, double.MaxValue, ErrorMessage = "السعر يجب أن يكون أكبر من الصفر")]
        public decimal Price { get; set; }

        [Range(0, double.MaxValue, ErrorMessage = "سعر الخصم يجب أن يكون أكبر من أو يساوي الصفر")]
        public decimal? DiscountPrice { get; set; }

        [Required(ErrorMessage = "الكمية المتاحة مطلوبة")]
        [Range(0, int.MaxValue, ErrorMessage = "الكمية يجب أن تكون أكبر من أو تساوي الصفر")]
        public int StockQuantity { get; set; }

        [Required(ErrorMessage = "الفئة مطلوبة")]
        public int CategoryId { get; set; }

        // ملفات الصور
        public List<IFormFile> GalleryImageFiles { get; set; } = new List<IFormFile>();

        // مسارات الصور الحالية (للعرض)
        public List<string> GalleryImageUrls { get; set; } = new List<string>();
    }
}
