using Application.Abstractions;
using Application.Services;
using Application.Services.Interfaces;
using Application.Mappers;
using DataAccessLayer.Data;
using Domain.Models;
using Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;
using Mapster;
using Microsoft.OpenApi.Models;
using WebAPI.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddDbContext<MusicoDbContext>(options =>
{
    var folder = Environment.SpecialFolder.LocalApplicationData;
    var dbPath = builder.Configuration.GetValue<string>("AppSettings:DatabasePath");
    var path = Path.Combine(Environment.GetFolderPath(folder), dbPath ?? "Database.db");

    options
        .UseSqlite($"Data Source={path}",
            x => x.MigrationsAssembly("DAL.Migrations.Sqlite"))
        .LogTo(s => System.Diagnostics.Debug.WriteLine(s))
        .UseLazyLoadingProxies();
});


// Register Repositories
builder.Services.AddScoped<IRepository<User>, BaseRepository<User>>();
builder.Services.AddScoped<IRepository<Category>, BaseRepository<Category>>();
builder.Services.AddScoped<IRepository<Manufacturer>, BaseRepository<Manufacturer>>();
builder.Services.AddScoped<IRepository<Product>, BaseRepository<Product>>();
builder.Services.AddScoped<IRepository<Cart>, BaseRepository<Cart>>();
builder.Services.AddScoped<IRepository<Order>, BaseRepository<Order>>();

// Register Services
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ICartService, CartService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IManufacturerService, ManufacturerService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IOrderService, OrderService>();


builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(
            new System.Text.Json.Serialization.JsonStringEnumConverter());
    });
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.UseInlineDefinitionsForEnums();
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "Your API", Version = "v1" });

    // Configure Swagger to accept a static token
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "Enter the API key as follows: Bearer YourHardcodedToken",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            []
        }
    });
});

TypeAdapterConfig.GlobalSettings.Scan(typeof(ProductMapping).Assembly);
TypeAdapterConfig.GlobalSettings.Scan(typeof(CartMapping).Assembly);
TypeAdapterConfig.GlobalSettings.Scan(typeof(OrderMapping).Assembly);
TypeAdapterConfig.GlobalSettings.Scan(typeof(ProductItemMapping).Assembly);

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<MusicoDbContext>();
    db.Database.Migrate();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.UseMiddleware<TokenAuthenticationMiddleware>();
app.UseMiddleware<RequestLoggingMiddleware>();
app.UseMiddleware<RequestTimingMiddleware>();

app.MapControllers();

app.Run();