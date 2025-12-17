using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using Zupio.Models;

namespace Zupio.Controllers
{
    public class OrderController : Controller
    {

        public readonly AppDbContext _db;
        public OrderController(AppDbContext db)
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
            var orders = _db.Orders
                .Where(o => o.UserId == user.Id && o.Status == OrderModel.StatusList.Pending)
                .ToList();
            return View(orders);
        }
        public IActionResult Details(int id)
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
            var order = _db.Orders
                .Include(o => o.User)
                .FirstOrDefault(o => o.Id == id);
            if (order == null)
            {
                return NotFound();
            }

            // load order items with product details and expose to the view
            var items = _db.OrderItems
                .Include(oi => oi.Product)
                .Where(oi => oi.OrderId == id)
                .ToList();

            ViewBag.OrderItems = items;

            return View(order);
        }
        public IActionResult Delete(int id)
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
            var order = _db.Orders
                .FirstOrDefault(o => o.Id == id);
            if (order == null)
            {
                return NotFound();
            }

            // Load related order items with product details so we can restore stock
            var orderItems = _db.OrderItems
                .Include(oi => oi.Product)
                .Where(oi => oi.OrderId == id)
                .ToList();

            // Restore product stock based on ordered quantities
            foreach (var item in orderItems)
            {
                if (item.Product != null)
                {
                    item.Product.Stock += item.Quantity;
                }
            }

            // Remove order items, then order
            _db.OrderItems.RemoveRange(orderItems);
            _db.Orders.Remove(order);
            _db.SaveChanges();

            return RedirectToAction(nameof(Index));
        }
        

        // GET: show order/checkout page (pre-filled from user's cart)
        [HttpGet]
        public IActionResult MakeOrder()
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
var cart = _db.Carts
                .Include(c => c.CartItems)
                .ThenInclude(ci => ci.Product)
                .FirstOrDefault(c => c.UserId == user.Id);

            if (cart == null || cart.CartItems == null || !cart.CartItems.Any())
            {
                // No items to order — redirect to cart
                return RedirectToAction("Index", "Cart");
            }

            // build a lightweight OrderModel to show on the page (not yet saved)
            var order = new OrderModel
            {
                UserId = user.Id,
                OrderDate = DateTime.UtcNow,
                TotalAmount = cart.CartItems.Sum(ci => ci.Quantity * ci.Product.Price),
                Status = OrderModel.StatusList.Pending
            };

            // expose cart items to the view for rendering
            ViewBag.CartItems = cart.CartItems;

            return View(order);
        }

        // POST: save the order (create Order and OrderItems, then hand off checkout clean-up to CartController)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult MakeOrder(OrderModel postedOrder)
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
            // reload cart and items
            var cart = _db.Carts
                .Include(c => c.CartItems)
                .ThenInclude(ci => ci.Product)
                .FirstOrDefault(c => c.UserId == user.Id);

            if (cart == null || cart.CartItems == null || !cart.CartItems.Any())
            {
                ModelState.AddModelError(string.Empty, "Your cart is empty.");
                return RedirectToAction("Index", "Cart");
            }

            // calculate total server-side to avoid tampering
            var total = cart.CartItems.Sum(ci => ci.Quantity * ci.Product.Price);

            // create and save order
            var order = new OrderModel
            {
                UserId = user.Id,
                OrderDate = DateTime.UtcNow,
                TotalAmount = total,
                Status = OrderModel.StatusList.Pending
            };

            _db.Orders.Add(order);
            _db.SaveChanges(); // save to get order.Id

            // create order items
            foreach (var ci in cart.CartItems)
            {
                var oi = new OrderItemsModel
                {
                    OrderId = order.Id,
                    ProductId = ci.ProductId,
                    Quantity = ci.Quantity,
                    Price = ci.Product.Price
                };
                _db.OrderItems.Add(oi);
            }

            _db.SaveChanges();

            // redirect to Cart.CheckOut to remove cart and items and show confirmation
            return RedirectToAction("CheckOut", "Cart", new { id = cart.Id });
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
