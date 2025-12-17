using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Zupio.Models;

namespace Zupio.Controllers
{
    public class AdminController : Controller
    {
        private readonly AppDbContext _db;
        private readonly IWebHostEnvironment _env;

        public AdminController(AppDbContext db, IWebHostEnvironment env)
        {
            _db = db;
            _env = env;
        }

        public IActionResult Index()
        {
            var user = _db.Users.FirstOrDefault(u => u.Id == Convert.ToInt32(Request.Cookies["userId"]));
            if (user == null)
            {
                return Forbid();
            }
            var role = _db.Roles.FirstOrDefault(r => r.Id == user.RoleId);
            if (role != null)
            {
                if (role.RoleName == "Admin")
                {
                    var totalProducts = _db.Products.Count();
                    var totalCategories = _db.Categories.Count();
                    var totalUsers = _db.Users.Count();
                    var totalOrders = _db.Orders.Count();

                    ViewData["TotalProducts"] = totalProducts;
                    ViewData["TotalCategories"] = totalCategories;
                    ViewData["TotalUsers"] = totalUsers;
                    ViewData["TotalOrders"] = totalOrders;

                    return View();
                }
            }
            return Forbid();
        }
        public IActionResult Products()
        {
            var user = _db.Users.FirstOrDefault(u => u.Id == Convert.ToInt32(Request.Cookies["userId"]));
            if (user == null)
            {
                return Forbid();
            }
            var role = _db.Roles.FirstOrDefault(r => r.Id == user.RoleId);
            if (role != null)
            {
                if (role.RoleName == "Admin")
                {
                    return View(_db.Products.ToList());
                }
            }
            return Forbid();
        }
        public IActionResult Categories()
        {
            var user = _db.Users.FirstOrDefault(u => u.Id == Convert.ToInt32(Request.Cookies["userId"]));
            if (user == null)
            {
                return Forbid();
            }
            var role = _db.Roles.FirstOrDefault(r => r.Id == user.RoleId);
            if (role != null)
            {
                if (role.RoleName == "Admin")
                {
                    var categories = _db.Categories.ToList();
                    var catSize = categories.Count();
                    var productsInCategory = new Dictionary<int, int>();
                    for (int i = 0; i < catSize; i++)
                    {
                        productsInCategory[categories[i].Id] = _db.Products.Count(p => p.CategoryId == categories[i].Id);
                    }
                    ViewData["productsInCategory"] = productsInCategory;
                    return View(categories.ToList());
                }
            }
            return Forbid();
        }
        public IActionResult Users()
        {
            var user = _db.Users.FirstOrDefault(u => u.Id == Convert.ToInt32(Request.Cookies["userId"]));
            if (user == null)
            {
                return Forbid();
            }
            var role = _db.Roles.FirstOrDefault(r => r.Id == user.RoleId);
            if (role != null)
            {
                if (role.RoleName == "Admin")
                {
                    return View(_db.Users.ToList());
                }
            }
            return Forbid();
        }
        public IActionResult Orders()
        {
            var user = _db.Users.FirstOrDefault(u => u.Id == Convert.ToInt32(Request.Cookies["userId"]));
            if (user == null)
            {
                return Forbid();
            }
            var role = _db.Roles.FirstOrDefault(r => r.Id == user.RoleId);
            if (role != null)
            {
                if (role.RoleName == "Admin")
                {
                    return View(_db.Orders.Include(o => o.User).ToList());
                }
            }
            return Forbid();
        }
        [HttpGet]
        public IActionResult CreateProduct()
        {
            var user = _db.Users.FirstOrDefault(u => u.Id == Convert.ToInt32(Request.Cookies["userId"]));
            if (user == null)
            {
                return Forbid();
            }
            var role = _db.Roles.FirstOrDefault(r => r.Id == user.RoleId);
            if (role != null)
            {
                if (role.RoleName == "Admin")
                {
                    PopulateCategories(null);
                    return View(new ProductModel());
                }
            }
            return Forbid();
        }

        [HttpPost]
        public IActionResult CreateProduct(ProductModel p, IFormFile image)
        {
            var user = _db.Users.FirstOrDefault(u => u.Id == Convert.ToInt32(Request.Cookies["userId"]));
            if (user == null)
            {
                return Forbid();
            }
            var role = _db.Roles.FirstOrDefault(r => r.Id == user.RoleId);
            if (role != null)
            {
                if (role.RoleName == "Admin")
                {

                    // handle file upload first, so ImagePath is set for validation
                    if (image != null && image.Length > 0)
                    {
                        var uploads = Path.Combine(_env.WebRootPath, "images", "products");
                        Directory.CreateDirectory(uploads);

                        var fileName = $"{Guid.NewGuid()}{Path.GetExtension(image.FileName)}";
                        var filePath = Path.Combine(uploads, fileName);

                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            image.CopyTo(stream);
                        }

                        // store the relative path that can be used in <img src="...">
                        p.ImagePath = $"/images/products/{fileName}";

                        // remove any ModelState entry for ImagePath so validation reflects the newly set value
                        ModelState.Remove(nameof(p.ImagePath));

                    }
                    else
                    {
                        ModelState.AddModelError("ImagePath", "Image is required");
                    }

                    // If model binder left CategoryId null, try to read explicit form value and clear ModelState
                    if (!p.CategoryId.HasValue)
                    {
                        var formValue = Request.Form["CategoryId"].FirstOrDefault();
                        if (!string.IsNullOrEmpty(formValue) && int.TryParse(formValue, out var parsedId))
                        {
                            p.CategoryId = parsedId;
                            ModelState.Remove(nameof(p.CategoryId));
                        }
                    }

                    p.Category = _db.Categories.FirstOrDefault(c => c.Id == p.CategoryId);

                    ModelState.Remove(nameof(p.Category));

                    if (ModelState.IsValid)
                    {
                        _db.Products.Add(p);
                        _db.SaveChanges();
                        return RedirectToAction("Index");
                    }
                }
                return View(p);
            }
            return Forbid();
        }

        [HttpGet]
        public IActionResult EditProduct(int id)
        {
            var user = _db.Users.FirstOrDefault(u => u.Id == Convert.ToInt32(Request.Cookies["userId"]));
            if (user == null)
            {
                return Forbid();
            }
            var role = _db.Roles.FirstOrDefault(r => r.Id == user.RoleId);
            if (role != null)
            {
                if (role.RoleName == "Admin")
                {
                    var product = _db.Products.FirstOrDefault(p => p.Id == id);
                    if (product == null)
                    {
                        return NotFound();
                    }

                    PopulateCategories(product.CategoryId);
                    return View(product);
                }
            }
            return Forbid();
        }

        [HttpPost]
        public async Task<IActionResult> EditProduct(ProductModel p, IFormFile image)
        {
            var user = _db.Users.FirstOrDefault(u => u.Id == Convert.ToInt32(Request.Cookies["userId"]));
            if (user == null)
            {
                return Forbid();
            }
            var role = _db.Roles.FirstOrDefault(r => r.Id == user.RoleId);
            if (role != null)
            {
                if (role.RoleName == "Admin")
                {
                    ModelState.Remove(nameof(p.ImagePath));
                    var usr = _db.Users.FirstOrDefault(u => u.Id == Convert.ToInt32(Request.Cookies["userId"]));
                    if (image != null && image.Length > 0)
                    {
                        var uploads = Path.Combine(_env.WebRootPath, "images", "products");
                        Directory.CreateDirectory(uploads);

                        var fileName = $"{Guid.NewGuid()}{Path.GetExtension(image.FileName)}";
                        var filePath = Path.Combine(uploads, fileName);

                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await image.CopyToAsync(stream);
                        }

                        // Optionally delete old file if exists
                        var existing = _db.Products.FirstOrDefault(prod => prod.Id == p.Id);
                        if (existing != null && !string.IsNullOrEmpty(existing.ImagePath))
                        {
                            var oldFile = Path.Combine(_env.WebRootPath, existing.ImagePath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
                            if (System.IO.File.Exists(oldFile))
                            {
                                try { System.IO.File.Delete(oldFile); } catch { /* log if needed */ }
                            }
                        }

                        p.ImagePath = $"/images/products/{fileName}";

                        ModelState.Remove(nameof(p.ImagePath));
                    }
                    else
                    {
                        p.ImagePath = p.ImagePath;
                        ModelState.Remove(nameof(p.ImagePath));
                        ModelState.Remove(nameof(image));
                    }
                    if (!p.CategoryId.HasValue)
                    {
                        var formValue = Request.Form["CategoryId"].FirstOrDefault();
                        if (!string.IsNullOrEmpty(formValue) && int.TryParse(formValue, out var parsedId))
                        {
                            p.CategoryId = parsedId;
                            ModelState.Remove(nameof(p.CategoryId));
                        }
                    }
                    if (ModelState.IsValid)
                    {
                        var product = _db.Products.FirstOrDefault(prod => prod.Id == p.Id);
                        if (product == null)
                        {
                            return NotFound();
                        }
                        product.Name = p.Name;
                        product.Description = p.Description;
                        product.Price = p.Price;
                        product.CategoryId = p.CategoryId ?? product.CategoryId;
                        product.Stock = p.Stock;
                        // update image only if new path set
                        if (!string.IsNullOrEmpty(p.ImagePath))
                        {
                            product.ImagePath = p.ImagePath;
                        }
                        else
                        {
                            product.ImagePath = product.ImagePath;
                        }

                        _db.SaveChanges();
                        return RedirectToAction("Index");
                    }
                    PopulateCategories(p?.CategoryId);
                    return View(p);
                }
            }
            return Forbid();
        }

        public IActionResult DeleteProduct(int id)
        {
            var user = _db.Users.FirstOrDefault(u => u.Id == Convert.ToInt32(Request.Cookies["userId"]));
            if (user == null)
            {
                return Forbid();
            }
            var role = _db.Roles.FirstOrDefault(r => r.Id == user.RoleId);
            if (role != null)
            {
                if (role.RoleName == "Admin")
                {
                    var product = _db.Products.FirstOrDefault(p => p.Id == id);
                    if (product == null)
                    {
                        return NotFound();
                    }
                    _db.Products.Remove(product);
                    _db.SaveChanges();
                    return RedirectToAction("Index");
                }
            }
            return Forbid();
        }

        // helper to populate categories for dropdowns
        private void PopulateCategories(int? selectedId)
        {
            var categories = _db.Categories.ToList();
            ViewBag.Categories = new SelectList(categories, "Id", "Name", selectedId);
        }

        [HttpGet]
        public IActionResult CreateCategory()
        {
            var user = _db.Users.FirstOrDefault(u => u.Id == Convert.ToInt32(Request.Cookies["userId"]));
            if (user == null)
            {
                return Forbid();
            }
            var role = _db.Roles.FirstOrDefault(r => r.Id == user.RoleId);
            if (role != null)
            {
                if (role.RoleName == "Admin")
                {
                    var model = new CategoryModel();
                    return View(model);
                }
            }
            return Forbid();
        }
        [HttpPost]
        public IActionResult CreateCategory(CategoryModel c)
        {
            var user = _db.Users.FirstOrDefault(u => u.Id == Convert.ToInt32(Request.Cookies["userId"]));
            if (user == null)
            {
                return Forbid();
            }
            var role = _db.Roles.FirstOrDefault(r => r.Id == user.RoleId);
            if (role != null)
            {
                if (role.RoleName == "Admin")
                {
                    if (ModelState.IsValid)
                    {
                        _db.Categories.Add(c);
                        _db.SaveChanges();
                        return RedirectToAction("Index");
                    }
                    return View(c);
                }
            }
            return Forbid();
        }
        [HttpGet]
        public IActionResult EditCategory(int id)
        {
            var user = _db.Users.FirstOrDefault(u => u.Id == Convert.ToInt32(Request.Cookies["userId"]));
            if (user == null)
            {
                return Forbid();
            }
            var role = _db.Roles.FirstOrDefault(r => r.Id == user.RoleId);
            if (role != null)
            {
                if (role.RoleName == "Admin")
                {
                    var category = _db.Categories.FirstOrDefault(c => c.Id == id);
                    if (category == null)
                    {
                        return NotFound();
                    }
                    return View(category);
                }
            }
            return Forbid();
        }
        [HttpPost]
        public IActionResult EditCategory(CategoryModel c)
        {
            var user = _db.Users.FirstOrDefault(u => u.Id == Convert.ToInt32(Request.Cookies["userId"]));
            if (user == null)
            {
                return Forbid();
            }
            var role = _db.Roles.FirstOrDefault(r => r.Id == user.RoleId);
            if (role != null)
            {
                if (role.RoleName == "Admin")
                {
                    if (ModelState.IsValid)
                    {
                        _db.Categories.Update(c);
                        _db.SaveChanges();
                        return RedirectToAction("Index");
                    }
                    return View(c);
                }
            }
            return Forbid();
        }

        public IActionResult DeleteCategory(int id)
        {
            var user = _db.Users.FirstOrDefault(u => u.Id == Convert.ToInt32(Request.Cookies["userId"]));
            if (user == null)
            {
                return Forbid();
            }
            var role = _db.Roles.FirstOrDefault(r => r.Id == user.RoleId);
            if (role != null)
            {
                if (role.RoleName == "Admin")
                {
                    var category = _db.Categories.FirstOrDefault(c => c.Id == id);
                    if (category == null)
                    {
                        return NotFound();
                    }
                    _db.Categories.Remove(category);
                    _db.SaveChanges();
                    return RedirectToAction("Index");
                }
            }
            return Forbid();
        }
        public IActionResult MarkAsPaid(int id)
        {
            var user = _db.Users.FirstOrDefault(u => u.Id == Convert.ToInt32(Request.Cookies["userId"]));
            if (user == null)
            {
                return Forbid();
            }
            var role = _db.Roles.FirstOrDefault(r => r.Id == user.RoleId);
            if (role != null)
            {
                if (role.RoleName == "Admin")
                {
                    var order = _db.Orders
                .FirstOrDefault(o => o.Id == id);
                    if (order == null)
                    {
                        return NotFound();
                    }
                    order.Status = OrderModel.StatusList.Paid;
                    _db.SaveChanges();
                    return RedirectToAction("Orders");
                }
            }
            return Forbid();
        }
        public IActionResult MarkAsUnpaid(int id)
        {
            var user = _db.Users.FirstOrDefault(u => u.Id == Convert.ToInt32(Request.Cookies["userId"]));
            if (user == null)
            {
                return Forbid();
            }
            var role = _db.Roles.FirstOrDefault(r => r.Id == user.RoleId);
            if (role != null)
            {
                if (role.RoleName == "Admin")
                {
                    var order = _db.Orders
                .FirstOrDefault(o => o.Id == id);
                    if (order == null)
                    {
                        return NotFound();
                    }
                    order.Status = OrderModel.StatusList.Unpaid;
                    _db.SaveChanges();
                    return RedirectToAction("Orders");
                }
            }
            return Forbid();
        }
        public IActionResult MakeAdmin(int Id)
        {
            var user = _db.Users.FirstOrDefault(u => u.Id == Convert.ToInt32(Request.Cookies["userId"]));
            if (user == null)
            {
                return Forbid();
            }
            var role = _db.Roles.FirstOrDefault(r => r.Id == user.RoleId);
            if (role != null)
            {
                if (role.RoleName == "Admin")
                {
                    var usr = _db.Users.FirstOrDefault(u => u.Id == Id);
                    usr.RoleId = 2;
                    usr.Role = role;
                    _db.SaveChanges();
                    return RedirectToAction("Users");
                }
            }
            return Forbid();
        }
        public IActionResult DeleteUser(int Id)
        {
            var user = _db.Users.FirstOrDefault(u => u.Id == Convert.ToInt32(Request.Cookies["userId"]));
            if (user == null)
            {
                return Forbid();
            }
            var role = _db.Roles.FirstOrDefault(r => r.Id == user.RoleId);
            if (role != null)
            {
                if (role.RoleName == "Admin")
                {
                    var usr = _db.Users.FirstOrDefault(u => u.Id == Id);
                    _db.Users.Remove(usr);
                    _db.SaveChanges();
                    return RedirectToAction("Users");
                }
            }
            return Forbid();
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
