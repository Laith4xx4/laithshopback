using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace WebApplication1.Services
{
    public interface IProductImageService
    {
        Task<string> SaveMainImageAsync(IFormFile file);
        Task<List<string>> SaveGalleryImagesAsync(List<IFormFile> files);
        void DeleteProductImage(string imagePath);
        string GetProductImageUrl(string imagePath);
    }
}
