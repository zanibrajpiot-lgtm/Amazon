using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Zupio.Models;

namespace Zupio.Controllers
{
    public class CategoryController : Controller
    {
        public readonly AppDbContext _db;
        public CategoryController(AppDbContext db)
        {
            _db = db;
        }
        public IActionResult Index()
        {
            var categories = _db.Categories.ToList();
            var catSize = categories.Count();
            var productsInCategory = new Dictionary<int, int>();
            for (int i = 0; i < catSize; i++)
            {
                productsInCategory[categories[i].Id] = _db.Products.Count(p => p.CategoryId == categories[i].Id);
            }
            ViewData["productsInCategory"] = productsInCategory;
            return View(categories);
        }
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var userId = context.HttpContext.Request.Cookies["userId"];

            if (!string.IsNullOrEmpty(userId))
            {
                var user = _db.Users.FirstOrDefault(u => u.Id == int.Parse(userId));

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