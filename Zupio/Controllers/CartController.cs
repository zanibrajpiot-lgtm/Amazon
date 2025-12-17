using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using Zupio.Models;

namespace Zupio.Controllers
{
    public class CartController : Controller
    {
        public readonly AppDbContext _db;
        public CartController(AppDbContext db)
        {
            _db = db;
        }
        public IActionResult Index()
        {
            if (Request.Cookies["userId"] == null)
            {
                return RedirectToAction("Login", "Auth");
            }
            var user = _db.Users.FirstOrDefault(u => u.Id == Convert.ToInt32(Request.Cookies["userId"]));
            if (user == null)
            {
                return RedirectToAction("Login", "Auth");
            }
            var cart = _db.Carts.FirstOrDefault(c => c.UserId == user.Id);
            if (cart == null)
            {
                _db.Carts.Add(new CartModel
                {
                    UserId = Convert.ToInt32(Request.Cookies["userId"])
                });
            }
            cart = _db.Carts.Include(c => c.CartItems)
            .ThenInclude(ci => ci.Product)
            .FirstOrDefault(c => c.UserId == Convert.ToInt32(Request.Cookies["userId"]));
            return View(cart);
        }
        [HttpGet]
        public IActionResult AddToCart(int productId)
        {
            if (Request.Cookies["userId"] == null)
            {
                return RedirectToAction("Login", "Auth");
            }
            var user = _db.Users.FirstOrDefault(u => u.Id == Convert.ToInt32(Request.Cookies["userId"]));
            if (user == null)
            {
                return RedirectToAction("Login", "Auth");
            }
            var product = _db.Products.FirstOrDefault(p => p.Id == productId);
            if (product == null) return NotFound();

            return View(product); // Pass product to view
        }
        [HttpPost]
        public IActionResult AddToCart(int productId, int quantity)
        {
            if (Request.Cookies["userId"] == null)
            {
                return RedirectToAction("Login", "Auth");
            }
            var user = _db.Users.FirstOrDefault(u => u.Id == Convert.ToInt32(Request.Cookies["userId"]));
            if (user == null)
            {
                return RedirectToAction("Login", "Auth");
            }
            var product = _db.Products.FirstOrDefault(p => p.Id == productId);
            if (product == null) return NotFound();

            var cart = _db.Carts.FirstOrDefault(c => c.UserId == user.Id);

            if (quantity <= 0)
                return BadRequest("Quantity must be greater than zero.");


            if (cart == null)
            {
                cart = new CartModel { UserId = user.Id};
                _db.Carts.Add(cart);
                _db.SaveChanges();
            }

            var cartItem = _db.CartItems.FirstOrDefault(ci => ci.CartId == cart.Id && ci.ProductId == productId);

            if (cartItem != null)
                cartItem.Quantity += quantity;
            else
                _db.CartItems.Add(new CartItemsModel
                {
                    CartId = cart.Id,
                    ProductId = productId,
                    Quantity = quantity
                });
            product.Stock -= quantity;
            _db.SaveChanges();
            return RedirectToAction("Index");
        }


        public IActionResult Remove(int id)
        {
            if (Request.Cookies["userId"] == null)
            {
                return RedirectToAction("Login", "Auth");
            }
            var user = _db.Users.FirstOrDefault(u => u.Id == Convert.ToInt32(Request.Cookies["userId"]));
            if (user == null)
            {
                return RedirectToAction("Login", "Auth");
            }
            var cartItem = _db.CartItems.FirstOrDefault(ci => ci.Id == id);
            if (cartItem != null)
            {
                var product = _db.Products.FirstOrDefault(p => p.Id == cartItem.ProductId);
                product.Stock += cartItem.Quantity;
                _db.CartItems.Remove(cartItem);
                _db.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        public IActionResult CheckOut(int id)
        {
            // Ensure user is authenticated
            if (Request.Cookies["userId"] == null)
            {
                return RedirectToAction("Login", "Auth");
            }
            var user = _db.Users.FirstOrDefault(u => u.Id == Convert.ToInt32(Request.Cookies["userId"]));
            if (user == null)
            {
                return RedirectToAction("Login", "Auth");
            }

            // Load cart with items and product details
            var cart = _db.Carts
                .Include(c => c.CartItems)
                .ThenInclude(ci => ci.Product)
                .FirstOrDefault(c => c.Id == id && c.UserId == user.Id);

            if (cart == null || cart.CartItems == null || !cart.CartItems.Any())
            {
                TempData["Message"] = "Your cart is empty.";
                return RedirectToAction("Index", "Home");
            }

            // Calculate total
            decimal total = cart.CartItems.Sum(ci => ci.Quantity * (ci.Product?.Price ?? 0m));

            // Create order
            var order = new OrderModel
            {
                UserId = user.Id,
                OrderDate = DateTime.UtcNow,
                TotalAmount = total,
                // Choose appropriate status: Pending if payment not processed here.
                Status = OrderModel.StatusList.Pending
            };

            _db.Orders.Add(order);
            _db.SaveChanges(); // persist to get order.Id

            // Create order items
            foreach (var ci in cart.CartItems)
            {
                // Guard product null case
                var productPrice = ci.Product?.Price ?? 0m;

                var orderItem = new OrderItemsModel
                {
                    OrderId = order.Id,
                    ProductId = ci.ProductId,
                    Quantity = ci.Quantity,
                    Price = productPrice
                };
                _db.OrderItems.Add(orderItem);
            }

            // Remove cart and its items
            _db.CartItems.RemoveRange(cart.CartItems);
            _db.Carts.Remove(cart);

            _db.SaveChanges();

            TempData["Message"] = "Order placed successfully.";

            return RedirectToAction("Index", "Home");
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            if (Request.Cookies["userId"] == null)
            {
                return RedirectToAction("Login", "Auth");
            }
            var user = _db.Users.FirstOrDefault(u => u.Id == Convert.ToInt32(Request.Cookies["userId"]));
            if (user == null)
            {
                return RedirectToAction("Login", "Auth");
            }
            var cartItem = _db.CartItems
                .Include(ci => ci.Product)
                .FirstOrDefault(ci => ci.Id == id);

            if (cartItem == null)
                return NotFound();

            
            return View(cartItem);
        }
        [HttpPost]
        public IActionResult Edit(int id, int quantity)
        {
            if (Request.Cookies["userId"] == null)
            {
                return RedirectToAction("Login", "Auth");
            }
            var user = _db.Users.FirstOrDefault(u => u.Id == Convert.ToInt32(Request.Cookies["userId"]));
            if (user == null)
            {
                return RedirectToAction("Login", "Auth");
            }
            var cartItem = _db.CartItems.FirstOrDefault(ci => ci.Id == id);

            if (cartItem == null)
                return NotFound();

            // Validate quantity
            if (quantity <= 0)
                return BadRequest("Quantity must be greater than zero.");

            var product = _db.Products.FirstOrDefault(p => p.Id == cartItem.ProductId);
            product.Stock += cartItem.Quantity;


            cartItem.Quantity = quantity;
            product.Stock -= cartItem.Quantity;
            _db.SaveChanges();

            return RedirectToAction("Index");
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
