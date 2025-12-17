using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Zupio.Models;

namespace Zupio.Controllers
{
    public class ProductController : Controller
    {
        private readonly AppDbContext _db;
        private readonly IWebHostEnvironment _env;

        public ProductController(AppDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        // Index now accepts optional categoryId to filter products
        public IActionResult Index(int? categoryId)
        {
            // Query products and include category navigation
            var query = _db.Products
                .Include(p => p.Category)
                .AsQueryable();

            if (categoryId.HasValue)
            {
                query = query.Where(p => p.CategoryId == categoryId.Value);
            }

            var products = query.ToList();

            // Populate categories (concrete list + counts) for the dropdown / UI
            PopulateCategories(categoryId);

            return View(products);
        }

        public IActionResult Details(int id)
        {
            var product = _db.Products.FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }

        // helper to populate categories for dropdowns
        private void PopulateCategories(int? selectedId)
        {
            // Project into concrete DTO `CategorySummary` (avoid anonymous types)
            var categories = _db.Categories
                .Select(c => new CategorySummary
                {
                    Id = c.Id,
                    Name = c.Name,
                    ProductCount = _db.Products.Count(p => p.CategoryId == c.Id)
                })
                .ToList();

            // Keep the existing ViewBag property name
            ViewBag.Categories = new SelectList(categories, "Id", "Name", selectedId);
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var userId = context.HttpContext.Request.Cookies["userId"];

            if (!string.IsNullOrEmpty(userId) && int.TryParse(userId, out var parsedUserId))
            {
                var user = _db.Users.FirstOrDefault(u => u.Id == parsedUserId);

                if (user != null)
                {
                    var role = _db.Roles.FirstOrDefault(r => r.Id == user.RoleId);

                    ViewBag.IsAdmin = (role?.RoleName == "Admin");
                    ViewBag.UserId = user.Id;
                }
            }

            base.OnActionExecuting(context);
        }

    }
}