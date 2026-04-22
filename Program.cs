using Microsoft.EntityFrameworkCore;
using Village_Information_System.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Database Connection this Sql 

builder.Services.AddDbContext<DatabaseConnection>(
    x => x.UseSqlServer(builder.Configuration.GetConnectionString("villageconnection"))
    );

// Session add 

builder.Services.AddSession(
    x => x.IdleTimeout = TimeSpan.FromMinutes(5)
    );

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseRouting();

// session add
app.UseSession();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
