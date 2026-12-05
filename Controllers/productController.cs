using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SeduhPos.Models;

namespace SeduhPos.Controllers
{
    [Route("api")]
    [ApiController]
    [Authorize]
    public class ProductController(CashierDbContext _context) : Controller
    {
        [HttpGet("categories")]
        public IActionResult GetCategories()
        {
            var categories = _context.Categories
                .OrderBy(c => c.SortOrder)
                .Select(c => new { id = c.Id, name = c.Name })
                .ToList();

            return Ok(new { message = "Success", data = categories });
        }

        [HttpGet("products")]
        public IActionResult GetProducts([FromQuery] string? search, [FromQuery] int? categoryId)
        {
            var query = _context.Products
                .Include(p => p.Category)
                .Where(p => p.IsActive);

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(p => p.Name.Contains(search) || (p.Description != null && p.Description.Contains(search)));
            }

            if (categoryId.HasValue)
            {
                query = query.Where(p => p.CategoryId == categoryId.Value);
            }

            var products = query.Select(p => new
            {
                id = p.Id,
                name = p.Name,
                description = p.Description,
                price = p.Price,
                stock = p.Stock,
                imageUrl = p.ImageFile,
                category = new { id = p.Category.Id, name = p.Category.Name }
            }).ToList();

            return Ok(new { message = "Success", data = products });
        }

        [HttpGet("products/{id}")]
        public IActionResult GetProductDetail(int id)
        {
            var product = _context.Products
                .Include(p => p.Category)
                .FirstOrDefault(p => p.Id == id && p.IsActive);

            if (product == null)
            {
                return NotFound(new { message = "Product not found", data = (object)null });
            }

            return Ok(new
            {
                message = "Success",
                data = new
                {
                    id = product.Id,
                    name = product.Name,
                    description = product.Description,
                    price = product.Price,
                    stock = product.Stock,
                    imageUrl = product.ImageFile,
                    category = new { id = product.Category.Id, name = product.Category.Name }
                }
            });
        }
    }
}