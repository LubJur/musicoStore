using Application.Abstractions;
using Application.DependencyInjection;
using DataAccessLayer.Data;
using Infrastructure.Auth;
using Infrastructure.DependencyInjection;
using Infrastructure.Interceptor;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using WebAPI.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddInterceptors();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IUserContext, UserContext>();
builder.Services.AddDbContext<MusicoDbContext>((sp, options) =>
{
    var connectionString = builder.Configuration.GetConnectionString("ApiDbConnection");
    if (connectionString == null)
        throw new Exception("ApiDbConnection not set");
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

app.UseMiddleware<RequestLoggingMiddleware>();
app.UseMiddleware<TokenAuthenticationMiddleware>();
app.UseMiddleware<RequestTimingMiddleware>();
app.UseMiddleware<ResponseTypeMiddleware>();

app.MapControllers();

app.Run();