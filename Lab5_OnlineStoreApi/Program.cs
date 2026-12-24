using System.Text;
using Lab5_OnlineStoreApi.Data;
using Lab5_OnlineStoreApi.Endpoints;
using Lab5_OnlineStoreApi.Middleware;
using Lab5_OnlineStoreApi.Options;
using Lab5_OnlineStoreApi.Repositories;
using Lab5_OnlineStoreApi.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection(JwtOptions.SectionName));
builder.Services.Configure<StoreSettingsOptions>(builder.Configuration.GetSection(StoreSettingsOptions.SectionName));

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Data Source=online_store.db";

// Создаём каталог для файла SQLite (важно при монтировании Docker volume /app/data)
var csBuilder = new SqliteConnectionStringBuilder(connectionString);
if (!string.IsNullOrWhiteSpace(csBuilder.DataSource) && csBuilder.DataSource != ":memory:")
{
    var dir = Path.GetDirectoryName(Path.GetFullPath(csBuilder.DataSource));
    if (!string.IsNullOrWhiteSpace(dir))
        Directory.CreateDirectory(dir);
}

builder.Services.AddDbContext<StoreDbContext>(options => options.UseSqlite(connectionString));

builder.Services.AddSingleton<JwtTokenService>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<CategoryService>();
builder.Services.AddScoped<ProductService>();
builder.Services.AddScoped<OrderService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendPolicy", policy =>
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader());
});

var jwtSection = builder.Configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>() ?? new JwtOptions();
var secretKey = jwtSection.SecretKey;

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtSection.Issuer,
            ValidAudience = jwtSection.Audience,
            IssuerSigningKey = string.IsNullOrWhiteSpace(secretKey)
                ? new SymmetricSecurityKey(Encoding.UTF8.GetBytes("FALLBACK_DEV_KEY_REPLACE_VIA_USER_SECRETS_32_CHARS"))
                : new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey))
        };
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin"));
    options.AddPolicy("ClientOrAdmin", policy => policy.RequireRole("Client", "Admin"));
});

builder.Services.AddProblemDetails();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Интернет-магазин API (ЛР №5–6)",
        Version = "v1",
        Description = "REST API интернет-магазина (Minimal APIs, EF Core, JWT, роли Admin и Client)"
    });

    var securityScheme = new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Description = "Введите JWT-токен (без слова Bearer — Swagger подставит его сам)",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Reference = new OpenApiReference
        {
            Type = ReferenceType.SecurityScheme,
            Id = JwtBearerDefaults.AuthenticationScheme
        }
    };

    options.AddSecurityDefinition(JwtBearerDefaults.AuthenticationScheme, securityScheme);
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        { securityScheme, Array.Empty<string>() }
    });
});

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<StoreDbContext>();
    DbInitializer.Seed(db);
}

app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("FrontendPolicy");
app.UseAuthentication();
app.UseAuthorization();

app.MapStoreEndpoints();

app.Run();

// Необходимо для интеграционных тестов через WebApplicationFactory<Program>
public partial class Program { }
