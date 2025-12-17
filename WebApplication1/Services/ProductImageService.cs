using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace WebApplication1.Services
{
    public class ProductImageService : IProductImageService
    {
        private readonly IFileService _fileService;

        public ProductImageService(IFileService fileService)
        {
            _fileService = fileService;
        }

        public async Task<string> SaveMainImageAsync(IFormFile file)
        {
            return await _fileService.SaveFileAsync(file, "products/main");
        }

        public async Task<List<string>> SaveGalleryImagesAsync(List<IFormFile> files)
        {
            return await _fileService.SaveFilesAsync(files, "products/gallery");
        }

        public void DeleteProductImage(string imagePath)
        {
            _fileService.DeleteFile(imagePath);
        }

        public string GetProductImageUrl(string imagePath)
        {
            return _fileService.GetFileUrl(imagePath);
        }
    }
}
