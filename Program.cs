using Microsoft.EntityFrameworkCore;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

using OnlineShop.Endpoints;
using OnlineShop.Models;
using OnlineShop.Validators;
using OnlineShop.Data;
using OnlineShop.Implementations;


using System.Text;
using FluentValidation;
using OnlineShop.Infrastructure.Auth;
using OnlineShop.Infrastructure.Middleware;


using OnlineShop.Implementations.IAuth;
using OnlineShop.Implementations.ICategory;
using OnlineShop.Implementations.IProduct;
using OnlineShop.Implementations.IOrder;

using OnlineShop.Implementations.Cache;
using OnlineShop.Implementations.ICache;
using Microsoft.Extensions.Diagnostics.HealthChecks;


using OnlineShop.Endpoints.Category;
using OnlineShop.Validators.AuthValidator;


using HealthChecks.UI.Client;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using OnlineShop.Implementations.IRefreshService;
using System.Data;
using OnlineShop.Implementations.IReportService; // для получения JSON ответа на "здоровье" приложения

using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;


var builder = WebApplication.CreateBuilder(args);


builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IRefreshTokenService, RefresTokenService>();


builder.Services.AddDistributedMemoryCache();
builder.Services.AddScoped<ICacheService, RedisCacheService>();


builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default"));
});

// одно подключене для даппер на хттп запрос
builder.Services.AddScoped<IDbConnection>(_ =>
    new SqlConnection(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddScoped<IReportService, ReportService>();


builder.Services.AddAuthorization(o =>
{
    o.AddPolicy("AdminOnly", p => p.RequireRole(Roles.Admin));
});


JwtOptions options = new JwtOptions();
builder.Services.AddOptions<JwtOptions>()
    .Bind(builder.Configuration.GetSection(options.SectionName))
    .ValidateDataAnnotations()
    .ValidateOnStart();


var jwtOptions = builder.Configuration.GetSection(options.SectionName).Get<JwtOptions>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o =>
    {
        o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtOptions!.Issuer,
            ValidateAudience = true,
            ValidAudience = jwtOptions.Audience,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.Secret)),
            ClockSkew = TimeSpan.FromSeconds(30)
        };
    });


builder.Services.AddAuthorization();
builder.Services.AddScoped<JwtTokenGenerator>();
builder.Services.AddScoped<IAuthService, AuthService>();

builder.Services.AddValidatorsFromAssemblyContaining<RegisterRequestValidator>();


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(o =>
{
    o.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Введи: Bearer {токен}"
    });
});


// Rate limiting
builder.Services.AddRateLimiter(options =>
{
    // 5 попыток в минуту с одного IP
    options.AddFixedWindowLimiter("login", opt =>
    {
        opt.PermitLimit = 5; // кол-во запросов для установленного времени
        opt.Window = TimeSpan.FromMinutes(1); // ыремя для кол-во запросов
        opt.QueueLimit = 0; // без ожидания
    });

    // Кастомный ответ при превышении
    options.OnRejected = async (context, ct) =>
    {
        context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
        context.HttpContext.Response.ContentType = "application/json";

        if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
        {
            context.HttpContext.Response.Headers.RetryAfter =
                ((int)Math.Ceiling(retryAfter.TotalSeconds)).ToString();
        }

        await context.HttpContext.Response.WriteAsync(
            "{\"error\":\"Слишком много попыток. Попробуйте позже.\"}", ct);
    };
});


// CORS механизм
builder.Services.AddCors(o => o.AddPolicy("frontend", p => 
    p.WithOrigins("http://localhost:5105", "http://127.0.0.1:5105")
    .AllowAnyHeader()
    .AllowAnyMethod()
));



builder.Services.AddHealthChecks()
    .AddDbContextCheck<AppDbContext>("database"); // подключение health тестов для приложения

var app = builder.Build();

app.UseCors("frontend");
app.UseMiddleware<ExceptionMiddleware>();


if (app.Environment.IsDevelopment())
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    
    var config = scope.ServiceProvider.GetRequiredService<IConfiguration>();
    await DbSeeder.SeedAsync(db, logger, config);
}



if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();

app.MapAuthEndpoints();
app.MapCategoryEndpoints();
app.MapProductEndpoints();
app.MapOrderEndpoints();
app.MapReportEndpoints();

app.MapGet("/", async () => "OnlineShop API working!");

app.MapHealthChecks("/health", new HealthCheckOptions
{
    ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse // проверка на работоспособность приложения
                                                                 // с json ответом
});

app.Run();