using System.Linq;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;
using Zupio.Models;

namespace Zupio.Controllers
{
    public class AuthController : Controller
    {
        public readonly AppDbContext _db;
        private readonly IPasswordHasher<UserModel> _hasher;
        private readonly ILogger<AuthController> _logger;

        public AuthController(AppDbContext db, IPasswordHasher<UserModel> hasher, ILogger<AuthController> logger)
        {
            _db = db;
            _hasher = hasher;
            _logger = logger;
            _logger = logger;
            _logger = logger;
            _logger = logger;
            _logger = logger;
                }
        [HttpGet]
        public IActionResult Register()
        {
            var model = new UserModel();
            return View(model);
        }
        [HttpPost]
        public IActionResult Register(string name, string email, string password, int roleId = 1)
        { 
            var passwordPattern = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[!@#$%^&*()_+\-=\[\]{};':""\\|,.<>\/?]).{8,}$";
            if (!Regex.IsMatch(password, passwordPattern))
            {
                ModelState.AddModelError(string.Empty, "Password must be at least 8 characters long and contain upper, lower, digit, and special character.");
                return View(new UserModel { FullName = name, Email = email });
            }

            // Use Any() to check existence (avoids First throwing when no match)
            if (_db.Users.Any(u => u.Email == email))
            {
                ModelState.AddModelError(string.Empty, "Email already in use.");
                return View(new UserModel { FullName = name, Email = email });
            }

            var user = new UserModel()
            {
                FullName = name,
                Email = email,
                RoleId = roleId
            };

            // Pass the user instance (non-null) to HashPassword to satisfy nullable reference contract
            user.PasswordHash = _hasher.HashPassword(user, password);

            _db.Users.Add(user);
            _db.SaveChanges();

            // Redirect to Login (no need to pass the user object)
            return RedirectToAction("Login");
        }
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            var user = _db.Users.FirstOrDefault(u => u.Email == email);

            // Preserve submitted email so view can repopulate the form
            ViewData["Email"] = email;

                if (user == null)
            {
                ModelState.AddModelError(string.Empty, "Invalid email or password.");
                return View();
            }
            var verificationResult = _hasher.VerifyHashedPassword(user, user.PasswordHash, password);
            if (verificationResult == PasswordVerificationResult.Success)
            {
                var cookieOptions = new CookieOptions
                {
                    Path = "/",
                    HttpOnly = true,
                    Secure = Request.IsHttps,
                    SameSite = SameSiteMode.Lax,
                    Expires = DateTimeOffset.UtcNow.AddDays(7)
                };

                Response.Cookies.Append("userId", user.Id.ToString(), cookieOptions);

                if (user.RoleId == 1)
                {
                   
                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    Response.Cookies.Append("isAdmin", "true", cookieOptions);
                    return RedirectToAction("Index", "Admin");
                }
            }

            ModelState.AddModelError(string.Empty, "Invalid email or password.");
            return View();
        }
        public IActionResult Logout()
        {
            var cookieOptions = new CookieOptions
            {
                Path = "/",
                HttpOnly = false,
                Secure = Request.IsHttps,
                SameSite = SameSiteMode.Lax,
                Expires = DateTimeOffset.UtcNow.AddDays(-1),
            };

            Response.Cookies.Delete("userId", cookieOptions);
            Response.Cookies.Delete("isAdmin", cookieOptions);

            return RedirectToAction("Index", "Home");
        }

        public IActionResult Delete(int Id)
        {
            var usr = _db.Users.FirstOrDefault(u => u.Id == Id);
            if (usr == null)
            {
                return NotFound();
            }

            _db.Users.Remove(usr);
            _db.SaveChanges();
            var cookieOptions = new CookieOptions
            {
                Path = "/",
                HttpOnly = true,
                Secure = Request.IsHttps,
                SameSite = SameSiteMode.Lax,
                Expires = DateTimeOffset.UtcNow.AddDays(-1),
            };

            Response.Cookies.Delete("userId", cookieOptions);
            Response.Cookies.Delete("isAdmin", cookieOptions);
            return RedirectToAction("Index", "Home");
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var userId = context.HttpContext.Request.Cookies["userId"];

            if (!string.IsNullOrEmpty(userId))
            {
                if (int.TryParse(userId, out var parsedId))
                {
                    var user = _db.Users.FirstOrDefault(u => u.Id == parsedId);

                    if (user != null)
                    {
                        var role = _db.Roles.FirstOrDefault(r => r.Id == user.RoleId);

                        ViewBag.IsAdmin = (role?.RoleName == "Admin");
                        ViewBag.UserId = user.Id;
                    }
                }
            }

            base.OnActionExecuting(context);
        }

    }
}
