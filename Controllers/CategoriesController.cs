using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization; // Add this using directive
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CRUD.Models;

namespace CRUD.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        private readonly FPTULibContext _context;

        public CategoriesController(FPTULibContext context)
        {
            _context = context;
        }

        // GET: api/Categories
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CategoryDTO>>> GetCategories()
        {
            if (_context.Categories == null)
            {
                return NotFound();
            }
            var categories = await _context.Categories
                                          .Select(c => new CategoryDTO { CategoryId = c.CategoryId, CategoryName = c.CategoryName })
                                          .ToListAsync();
            return categories;
        }

        // GET: api/Categories/5
        [HttpGet("{id}")]
        public async Task<ActionResult<CategoryDTO>> GetCategory(int id)
        {
            if (_context.Categories == null)
            {
                return NotFound();
            }
            var category = await _context.Categories
                                         .Where(c => c.CategoryId == id)
                                         .Select(c => new CategoryDTO { CategoryId = c.CategoryId, CategoryName = c.CategoryName })
                                         .FirstOrDefaultAsync();

            if (category == null)
            {
                return NotFound();
            }

            return category;
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutCategory(int id, Category category)
        {
            if (_context.Categories == null)
            {
                return Problem("Entity set 'FPTULibContext.Categories' is null.");
            }

            // Kiểm tra dữ liệu đầu vào
            if (category == null)
            {
                return BadRequest("Dữ liệu đầu vào không được để trống.");
            }

            if (id != category.CategoryId)
            {
                return BadRequest("Id không khớp với CategoryId trong dữ liệu đầu vào.");
            }

            if (string.IsNullOrEmpty(category.CategoryName))
            {
                return BadRequest("CategoryName không được để trống.");
            }

            // Kiểm tra trùng CategoryName
            var existingCategory = await _context.Categories
                .FirstOrDefaultAsync(c => c.CategoryName == category.CategoryName && c.CategoryId != id);
            if (existingCategory != null)
            {
                return Conflict("CategoryName đã tồn tại. Vui lòng chọn tên khác.");
            }

            _context.Entry(category).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CategoryExists(id))
                {
                    return NotFound("Không tìm thấy Category để cập nhật.");
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }


        [HttpPost]
        public async Task<ActionResult<CategoryDTO>> PostCategory(Category category)
        {
            if (_context.Categories == null)
            {
                return Problem("Entity set 'FPTULibContext.Categories' is null.");
            }

            // Kiểm tra dữ liệu đầu vào
            if (category == null)
            {
                return BadRequest("Dữ liệu đầu vào không được để trống.");
            }

            if (string.IsNullOrEmpty(category.CategoryName))
            {
                return BadRequest("CategoryName không được để trống.");
            }

            // Kiểm tra trùng CategoryName
            var existingCategory = await _context.Categories
                .FirstOrDefaultAsync(c => c.CategoryName == category.CategoryName);
            if (existingCategory != null)
            {
                return Conflict("CategoryName đã tồn tại. Vui lòng chọn tên khác.");
            }

            _context.Categories.Add(category);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                if (CategoryExists(category.CategoryId))
                {
                    return Conflict();
                }
                else
                {
                    throw;
                }
            }

            var categoryDTO = new CategoryDTO
            {
                CategoryId = category.CategoryId,
                CategoryName = category.CategoryName
            };

            return CreatedAtAction("GetCategory", new { id = category.CategoryId }, categoryDTO);
        }
        // DELETE: api/Categories/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            if (_context.Categories == null)
            {
                return NotFound();
            }
            var category = await _context.Categories.FindAsync(id);
            if (category == null)
            {
                return NotFound();
            }

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();

            return NoContent();
        }
        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<CategoryDTO>>> SearchCategories([FromQuery] int? id, [FromQuery] string name)
        {
            IQueryable<Category> query = _context.Categories;

            if (id.HasValue)
            {
                query = query.Where(c => c.CategoryId == id.Value);
            }

            if (!string.IsNullOrEmpty(name))
            {
                // Trim only leading and trailing spaces
                name = name.Trim();

                // Apply the trimmed name in the query
                query = query.Where(c => c.CategoryName.Contains(name));
            }

            var categories = await query
                                        .Select(c => new CategoryDTO { CategoryId = c.CategoryId, CategoryName = c.CategoryName })
                                        .ToListAsync();

            return categories;
        }



        private bool CategoryExists(int id)
        {
            return _context.Categories?.Any(e => e.CategoryId == id) ?? false;
        }

    }
}
