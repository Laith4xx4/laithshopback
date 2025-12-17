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
    public class CategoriesController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IFileService _fileService;

        public CategoriesController(AppDbContext context, IFileService fileService)
        {
            _context = context;
            _fileService = fileService;
        }

        // GET: api/Categories
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Category>>> GetCategories()
        {
            return await _context.Categories
                .Include(c => c.SubCategories)
                .Include(c => c.Products)
                .ToListAsync();
        }

        // GET: api/Categories/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Category>> GetCategory(int id)
        {
            var category = await _context.Categories
                .Include(c => c.SubCategories)
                .Include(c => c.Products)
                .FirstOrDefaultAsync(c => c.CategoryId == id);

            if (category == null)
                return NotFound();

            return category;
        }

        // POST: api/Categories
        [HttpPost]
        public async Task<ActionResult<Category>> PostCategory([FromForm] CategoryViewModel categoryViewModel)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var category = new Category
            {
                Name = categoryViewModel.Name,
                Description = categoryViewModel.Description,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            // Validate ParentCategoryId
            if (categoryViewModel.ParentCategoryId.HasValue && categoryViewModel.ParentCategoryId.Value != 0)
            {
                var parentExists = await _context.Categories.AnyAsync(c => c.CategoryId == categoryViewModel.ParentCategoryId.Value);
                if (!parentExists)
                {
                    ModelState.AddModelError("ParentCategoryId", "The specified ParentCategory does not exist.");
                    return BadRequest(ModelState);
                }
                category.ParentCategoryId = categoryViewModel.ParentCategoryId;
            }

            // Handle image file and save URL
            if (categoryViewModel.Image != null)
            {
                var imageUrl = await _fileService.SaveFileAsync(categoryViewModel.Image, "categories");
                category.ImageUrl = imageUrl;
            }

            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetCategory), new { id = category.CategoryId }, category);
        }

        // PUT: api/Categories/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCategory(int id, [FromForm] CategoryViewModel categoryViewModel)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var category = await _context.Categories.FindAsync(id);
            if (category == null)
                return NotFound();

            category.Name = categoryViewModel.Name;
            category.Description = categoryViewModel.Description;

            // Validate ParentCategoryId
            if (categoryViewModel.ParentCategoryId.HasValue && categoryViewModel.ParentCategoryId.Value != 0)
            {
                var parentExists = await _context.Categories.AnyAsync(c => c.CategoryId == categoryViewModel.ParentCategoryId.Value);
                if (!parentExists)
                {
                    ModelState.AddModelError("ParentCategoryId", "The specified ParentCategory does not exist.");
                    return BadRequest(ModelState);
                }
                category.ParentCategoryId = categoryViewModel.ParentCategoryId;
            }
            else
            {
                category.ParentCategoryId = null;
            }

            // Handle image file (replace if needed)
            if (categoryViewModel.Image != null)
            {
                var imageUrl = await _fileService.SaveFileAsync(categoryViewModel.Image, "categories");
                category.ImageUrl = imageUrl;
            }

            _context.Entry(category).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/Categories/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null)
                return NotFound();

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool CategoryExists(int id)
        {
            return _context.Categories.Any(e => e.CategoryId == id);
        }
    }
}
