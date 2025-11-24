using Application.Mappers;
using DataAccessLayer.Data;
using Domain.Models;
using Mapster;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<MvcIDbContext>(o =>
{
    var dbPath = builder.Configuration["DatabasePath"];
    
    o.UseSqlite(builder.Configuration.GetConnectionString("Identity") ?? $"Data Source={dbPath}",
        x => x.MigrationsAssembly("DAL.MVC.Migrations.Sqlite"));
});

builder.Services.AddIdentity<LocalIdentityUser, IdentityRole>()
    .AddEntityFrameworkStores<MvcIDbContext>()
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(o => { o.LoginPath = "/Account/Login"; });

builder.Services.AddControllersWithViews();

// MAPPING
TypeAdapterConfig.GlobalSettings.Scan(typeof(ProductInCategoryMapper).Assembly);

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<MvcIDbContext>();
    db.Database.Migrate();
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
