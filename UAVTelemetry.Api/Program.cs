using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using UAVTelemetry.Application.Abstractions;
using UAVTelemetry.Domain;
using UAVTelemetry.Infrastructure.Data;
using UAVTelemetry.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

// ============================================================
// 1. База данных (SQLite)
// ============================================================
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("Default") ?? "Data Source=upet_telemetry.db"));

// ============================================================
// 2. Identity (аутентификация пользователей)
// ============================================================
builder.Services.AddIdentity<ApplicationUser, IdentityRole<Guid>>(options =>
{
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireDigit = false;
    options.Password.RequireUppercase = false;
})
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders();

// ============================================================
// 3. JWT аутентификация
// ============================================================
var jwtKey = builder.Configuration["Jwt:Key"] ?? "your-super-secret-key-min-32-chars-long-and-strong!!";
var key = Encoding.UTF8.GetBytes(jwtKey);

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
        ValidIssuer = builder.Configuration["Jwt:Issuer"] ?? "UAVTelemetry",
        ValidAudience = builder.Configuration["Jwt:Audience"] ?? "UAVTelemetryClient",
        IssuerSigningKey = new SymmetricSecurityKey(key)
    };

    // Для WebSocket - токен из query-параметра
    options.Events = new JwtBearerEvents
    {
        OnMessageReceived = context =>
        {
            if (context.HttpContext.Request.Path.StartsWithSegments("/ws"))
            {
                context.Token = context.Request.Query["access_token"];
            }
            return Task.CompletedTask;
        }
    };
});

builder.Services.AddAuthorization();

// ============================================================
// 4. Контроллеры и Swagger
// ============================================================
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Description = "Введите токен: Bearer {ваш_токен}"
    });
    c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

// ============================================================
// 5. Регистрация сервисов DI
// ============================================================
builder.Services.AddScoped<IJwtTokenService, JwtTokenService>();
builder.Services.AddScoped<IAuthService, AuthService>();

// ============================================================
// 6. CORS для Blazor клиента
// ============================================================
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowBlazor", policy =>
    {
        policy.WithOrigins("https://localhost:7208", "http://localhost:7208", "https://localhost:7002", "http://localhost:7002")
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials();
    });
});

var app = builder.Build();

// ============================================================
// 7. Middleware pipeline
// ============================================================
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowBlazor");
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

// ============================================================
// 8. Инициализация базы данных: миграции + seed данных
// ============================================================
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<Guid>>>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

    // Применяем миграции при необходимости
    // await db.Database.MigrateAsync(); // Раскомментировать для автоматических миграций

    // Создаём базу, если её нет
    db.Database.EnsureCreated();

    // Создаём роли
    foreach (var roleName in new[] { "Administrator", "Technician", "Pilot" })
    {
        if (!await roleManager.RoleExistsAsync(roleName))
            await roleManager.CreateAsync(new IdentityRole<Guid>(roleName));
    }

    // Создаём администратора по умолчанию
    var adminUser = await userManager.FindByNameAsync("admin");
    if (adminUser == null)
    {
        adminUser = new ApplicationUser
        {
            UserName = "admin",
            Email = "admin@uavtelemetry.com",
            FullName = "Администратор системы",
            Role = UserRole.Administrator,
            IsActive = true
        };
        await userManager.CreateAsync(adminUser, "Admin12345!");
        await userManager.AddToRoleAsync(adminUser, "Administrator");
    }

    // Создаём техника по умолчанию
    var techUser = await userManager.FindByNameAsync("technician");
    if (techUser == null)
    {
        techUser = new ApplicationUser
        {
            UserName = "technician",
            Email = "tech@uavtelemetry.com",
            FullName = "Техник системы",
            Role = UserRole.Technician,
            IsActive = true
        };
        await userManager.CreateAsync(techUser, "Tech12345!");
        await userManager.AddToRoleAsync(techUser, "Technician");
    }

    // Создаём пилота по умолчанию
    var pilotUser = await userManager.FindByNameAsync("pilot");
    if (pilotUser == null)
    {
        pilotUser = new ApplicationUser
        {
            UserName = "pilot",
            Email = "pilot@uavtelemetry.com",
            FullName = "Пилот БПЛА",
            Role = UserRole.Pilot,
            IsActive = true
        };
        await userManager.CreateAsync(pilotUser, "Pilot12345!");
        await userManager.AddToRoleAsync(pilotUser, "Pilot");
    }

    // Создаём настройки порта (SIMULATOR по умолчанию)
    if (!db.PortConfigurations.Any())
    {
        db.PortConfigurations.Add(new PortConfiguration
        {
            Id = 1,
            PortName = "SIMULATOR",
            BaudRate = 400000,
            AutoConnect = true,
            UpdatedAt = DateTime.UtcNow
        });
        await db.SaveChangesAsync();
    }
}

app.Run();