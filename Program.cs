using Microsoft.EntityFrameworkCore;
using GES_APPRO.Data;

var builder = WebApplication.CreateBuilder(args);

// Configure DB (SQLite for simplicity)
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllersWithViews();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseStaticFiles();
app.UseRouting();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Approvisionnements}/{action=Index}/{id?}");
app.Run();
