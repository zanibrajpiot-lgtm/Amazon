using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Diagnostics;
using Zupio.Models;

namespace Zupio.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly AppDbContext _db;

    public HomeController(ILogger<HomeController> logger,AppDbContext db)
    {
        _logger = logger;
        _db = db;
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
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
