using BobelsBeauty.Application;
using BobelsBeauty.Application.Common.Interfaces;
using BobelsBeauty.Application.Common.Settings;
using BobelsBeauty.Domain.Entities;
using BobelsBeauty.Infrastructure.Data;
using BobelsBeauty.Infrastructure.Repositories;
using BobelsBeauty.Infrastructure.Seed;
using BobelsBeauty.Infrastructure.Services;
using BobelsBeauty.WebApi.Middlewares;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

// === Secrets requis (fail-fast) ===
// Fournis via User Secrets (dev) ou variables d'environnement (prod). Jamais committés.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException(
        "ConnectionStrings:DefaultConnection manquant. Configurez-le via User Secrets ou variable d'environnement.");

var jwtKey = builder.Configuration["JwtSettings:Key"]
    ?? throw new InvalidOperationException(
        "JwtSettings:Key manquant. Configurez-le via User Secrets ou variable d'environnement.");

if (Encoding.UTF8.GetByteCount(jwtKey) < 32)
    throw new InvalidOperationException("JwtSettings:Key doit faire au moins 32 octets (256 bits).");

// === Reverse proxy (nginx en frontal) ===
// Sans cela, UseHttpsRedirection ne voit que le http interne du conteneur et
// renvoie une redirection permanente vers https -> boucle infinie côté client.
// X-Forwarded-Proto restaure le schéma d'origine, X-Forwarded-For l'IP client
// (utilisée par le rate limiter ci-dessous).
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    // Le proxy est un conteneur du réseau Docker : son IP est attribuée
    // dynamiquement et ne peut pas être déclarée à l'avance.
    options.KnownNetworks.Clear();
    options.KnownProxies.Clear();
});

// === EF Core + Identity ===
builder.Services.AddDbContext<BobelsBeautyDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

builder.Services.Configure<StripeSetting>(builder.Configuration.GetSection("Stripe"));
builder.Services.Configure<ShippingSettings>(builder.Configuration.GetSection(ShippingSettings.SectionName));

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequiredLength = 8;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = false;

    // Verrouillage anti-brute-force
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
    options.Lockout.MaxFailedAccessAttempts = 5;
    options.Lockout.AllowedForNewUsers = true;
})
.AddEntityFrameworkStores<BobelsBeautyDbContext>()
.AddDefaultTokenProviders();

// === JWT Authentication ===
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ClockSkew = TimeSpan.FromMinutes(1),
        ValidIssuer = builder.Configuration["JwtSettings:ValidIssuer"] ?? "BobelsBeautyApi",
        ValidAudience = builder.Configuration["JwtSettings:ValidAudience"] ?? "BobelsBeautyApp",
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
    };
});

// === Repositories DI ===
builder.Services.AddScoped<IServiceCategoryRepository, ServiceCategoryRepository>();
builder.Services.AddScoped<IServiceRepository, ServiceRepository>();
builder.Services.AddScoped<IAppointmentRepository, AppointmentRepository>();
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IProductCategoryRepository, ProductCategoryRepository>();
builder.Services.AddScoped<IGiftCardRepository, GiftCardRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IPaymentAttemptRepository, PaymentAttemptRepository>();
builder.Services.AddScoped<ITrainingRepository, TrainingRepository>();
builder.Services.AddScoped<ITrainingRequestRepository, TrainingRequestRepository>();
builder.Services.AddScoped<IReviewRepository, ReviewRepository>();
builder.Services.AddScoped<INotificationRepository, NotificationRepository>();
builder.Services.AddScoped<IOpeningHourRepository, OpeningHourRepository>();
builder.Services.AddScoped<IBlockedSlotRepository, BlockedSlotRepository>();
builder.Services.AddScoped<IContactRequestRepository, ContactRequestRepository>();
builder.Services.AddScoped<INotificationSettingsRepository, NotificationSettingsRepository>();
builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();

// === Infrastructure Services DI ===
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
builder.Services.AddScoped<IFileStorageService, LocalFileStorageService>();
builder.Services.AddScoped<IPaymentService, StripePaymentService>();
builder.Services.AddHttpContextAccessor();

// === Application Layer (MediatR, AutoMapper, FluentValidation) ===
builder.Services.AddApplication();

// === CORS (origines lues depuis la configuration) ===
var allowedOrigins = builder.Configuration
    .GetSection("CorsSettings:AllowedOrigins").Get<string[]>()
    ?? new[] { "http://localhost:4200", "https://localhost:4200" };

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        policy.WithOrigins(allowedOrigins)
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials();
    });
});

// === Rate limiting (anti-brute-force sur l'authentification) ===
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("auth", httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 5,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0
            }));
});

// === Controllers + Swagger ===
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddHealthChecks();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Bobel's Beauty API",
        Version = "v1",
        Description = "API REST pour l'institut de beauté Bobel's Beauty"
    });
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "Entrez votre JWT token: Bearer {token}",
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
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

// === Seed data ===
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<BobelsBeautyDbContext>();
    var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
    var configuration = services.GetRequiredService<IConfiguration>();
    var logger = services.GetRequiredService<ILogger<Program>>();

    try
    {
        await context.Database.MigrateAsync();
        await DataSeeder.SeedAsync(context, userManager, roleManager, configuration, logger);
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Erreur lors du seed de la base de données.");
        throw;
    }
}

// === Middleware Pipeline ===
// UseForwardedHeaders doit rester en tête : tout ce qui suit (redirection HTTPS,
// rate limiting par IP, génération d'URLs) dépend du schéma et de l'IP réels.
app.UseForwardedHeaders();

app.UseMiddleware<ExceptionHandlingMiddleware>();

// Swagger en développement et en préproduction : c'est là qu'on explore l'API
// et qu'on rejoue des requêtes. Jamais en production.
if (!app.Environment.IsProduction())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Bobel's Beauty API v1"));
}

// Durcissement HTTPS partout sauf en développement (le front dev utilise http).
if (!app.Environment.IsDevelopment())
{
    app.UseHsts();
    app.UseHttpsRedirection();
}

// === Fichiers statiques (images uploadées) ===
var uploadsPath = Path.Combine(app.Environment.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot"), "uploads");
Directory.CreateDirectory(uploadsPath);
app.UseStaticFiles();

app.UseCors("AllowAngular");
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

// Sonde utilisée par le HEALTHCHECK Docker et par le déploiement (smoke test).
// Anonyme et hors rate limiting : elle doit répondre même sous charge.
app.MapHealthChecks("/health").AllowAnonymous();

app.Run();
