using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.Services;
using WebApplication1.ViewModels;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IProductImageService _productImageService;
        private readonly IFileService _fileService;

        public ProductsController(AppDbContext context, IProductImageService productImageService, IFileService fileService)
        {
            _context = context;
            _productImageService = productImageService;
            _fileService = fileService;
        }

        // GET: api/Products
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
        {
            var products = await _context.Products
                .Include(p => p.ProductImages)
                .ToListAsync();

            return products;
        }

        // GET: api/Products/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Product>> GetProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
            {
                return NotFound();
            }

            return product;
        }

        // PUT: api/Products/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutProduct(int id, Product product)
        {
            if (id != product.ProductId)
            {
                return BadRequest();
            }

            _context.Entry(product).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ProductExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/Products
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Product>> PostProduct([FromForm] ProductViewModel productViewModel)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState
                    .Where(x => x.Value != null && x.Value.Errors.Count > 0)
                    .Select(x => new { Field = x.Key, Errors = x.Value.Errors.Select(e => e.ErrorMessage) })
                    .ToList();

                return BadRequest(errors);
            }

            List<string> galleryImageUrls = new List<string>();

            try
            {
                // Save main image

                // Save gallery images
                if (productViewModel.GalleryImageFiles != null && productViewModel.GalleryImageFiles.Any())
                {
                    galleryImageUrls = await _productImageService.SaveGalleryImagesAsync(productViewModel.GalleryImageFiles);
                }

                var product = new Product
                {
                    Name = productViewModel.Name,
                    Description = productViewModel.Description,
                    Price = productViewModel.Price,
                    DiscountPrice = productViewModel.DiscountPrice,
                    StockQuantity = productViewModel.StockQuantity,
                    CategoryId = productViewModel.CategoryId,
                    IsActive = true, // Default to true for new products
                    CreatedAt = DateTime.UtcNow
                };

                _context.Products.Add(product);
                await _context.SaveChangesAsync();

                // Add gallery images to the product
                if (galleryImageUrls.Any())
                {
                    foreach (var url in galleryImageUrls)
                    {
                        product.ProductImages.Add(new ProductImage { ImageUrl = url, ProductId = product.ProductId });
                    }
                    await _context.SaveChangesAsync();
                }

                return CreatedAtAction("GetProduct", new { id = product.ProductId }, product);
            }
            catch (Exception ex)
            {
                // Rollback any saved files if an error occurs
                // if (!string.IsNullOrEmpty(mainImageUrl)) // This line is removed
                // {
                //     _fileService.DeleteFile(mainImageUrl);
                // }
                foreach (var url in galleryImageUrls)
                {
                    _fileService.DeleteFile(url);
                }
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        // DELETE: api/Products/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ProductExists(int id)
        {
            return _context.Products.Any(e => e.ProductId == id);
        }
    }
}
