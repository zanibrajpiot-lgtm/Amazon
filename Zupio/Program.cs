using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Zupio.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("dbConnection")));

builder.Services.AddScoped<IPasswordHasher<UserModel>, PasswordHasher<UserModel>>();

var app = builder.Build();

// Optional: apply migrations / ensure DB created (comment/uncomment as needed)
// using (var scope = app.Services.CreateScope())
// {
//     var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
//     db.Database.Migrate();
// }

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var db = services.GetRequiredService<AppDbContext>();
    var hasher = services.GetRequiredService<IPasswordHasher<Zupio.Models.UserModel>>();

    db.Database.Migrate();

    if (!db.Roles.Any(r => r.RoleName == "Admin"))
    {
        db.Roles.Add(new Zupio.Models.RoleModel { RoleName = "Admin" });
        db.Roles.Add(new Zupio.Models.RoleModel { RoleName = "User" });
        db.SaveChanges();
    }

    var adminEmail = "admin@amazon.com";
    if (!db.Users.Any(u => u.Email == adminEmail))
    {
        var adminRoleId = db.Roles.First(r => r.RoleName == "Admin").Id;
        var admin = new Zupio.Models.UserModel
        {
            FullName = "Site Admin",
            Email = adminEmail,
            RoleId = adminRoleId
        };
        admin.PasswordHash = hasher.HashPassword(admin, "Admin@123");
        db.Users.Add(admin);
        db.SaveChanges();
    }
}

app.Run();
