using Application.Abstractions;
using Application.DependencyInjection;
using DataAccessLayer.Data;
using Domain.Models;
using Infrastructure.Auth;
using Infrastructure.DependencyInjection;
using Infrastructure.Interceptor;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using WebAPI.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

#region MVC Identity
builder.Services.AddDbContext<MvcIDbContext>(o =>
{
    var connectionString = builder.Configuration.GetConnectionString("IdentityDbConnection") ?? throw new Exception("IdentityDbConnection not set");
    connectionString = connectionString.Replace("{AppRoot}", builder.Environment.ContentRootPath);
    
    o.UseSqlite(connectionString,
        x => x.MigrationsAssembly("DAL.MVC.Migrations.Sqlite"))
        .UseLazyLoadingProxies();
});

builder.Services.AddIdentity<LocalIdentityUser, IdentityRole>()
    .AddEntityFrameworkStores<MvcIDbContext>()
    .AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(o => { o.LoginPath = "/Account/Login"; });
#endregion


#region API initialization
builder.Services.AddDbContext<MusicoDbContext>((sp, options) =>
{
    var connectionString = builder.Configuration.GetConnectionString("ApiDbConnection") ?? throw new Exception("ApiDbConnection not set");
    connectionString = connectionString.Replace("{AppRoot}", builder.Environment.ContentRootPath);
    
    var interceptor = sp.GetRequiredService<AuditInterceptor>();

    options
        .UseSqlite(connectionString,
            x => x.MigrationsAssembly("DAL.Migrations.Sqlite"))
        .UseLazyLoadingProxies()
        .AddInterceptors(interceptor)
        .LogTo(s => System.Diagnostics.Debug.WriteLine(s));
});

builder.Services.AddRepositories();
builder.Services.AddServices();
builder.Services.AddScoped<AuditInterceptor>();
builder.Services.AddScoped<IUserContext, UserContext>();
#endregion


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

app.UseStaticFiles(new StaticFileOptions()
{
    FileProvider = new PhysicalFileProvider(
        Path.Combine(builder.Environment.ContentRootPath, 
            builder.Configuration["ProductImagesDirectory"] ?? "../DataAccessLayer/ImageStorage")),
    
    RequestPath = new PathString("/product-images")
});

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();
app.UseMiddleware<RequestLoggingMiddleware>();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
