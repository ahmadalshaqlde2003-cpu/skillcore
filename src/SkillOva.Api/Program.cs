using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SkillOva.Api.Data;
using SkillOva.Api.Services;
using SkillOva.Core.Entities;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// ===========================
// 🔹 0. CORS Policy
// ===========================
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173") // رابط React
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials(); // ⬅ يسمح بالكوكيز + Authorization headers
    });
});

// ===========================
// 🔹 1. Database Context
// ===========================
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);

// ===========================
// 🔹 2. Identity & Password Policy
// ===========================
builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

builder.Services.Configure<IdentityOptions>(options =>
{
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = true;
    options.Password.RequiredLength = 8;
});

// ===========================
// 🔹 3. JWT Authentication
// ===========================
var jwtKey = builder.Configuration["Jwt:Key"];
var jwtIssuer = builder.Configuration["Jwt:Issuer"];
var jwtAudience = builder.Configuration["Jwt:Audience"];

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false; // ⬅ يخلي السيرفر يقبل HTTP
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtIssuer,
        ValidAudience = jwtAudience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey!))
    };
});

// ===========================
// 🔹 4. Application Services
// ===========================
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<AuditLogService>();
builder.Services.AddScoped<EmailService>();
builder.Services.AddHostedService<SubscriptionCleanerService>();
builder.Services.AddSingleton<GoogleDriveService>();
builder.Services.AddHttpContextAccessor();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ===========================
// 🔹 5. Build App
// ===========================
var app = builder.Build();

// ✅ Seed Roles & Super Admin
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
    await DbSeeder.SeedRolesAndSuperAdmin(userManager, roleManager);
}

// ===========================
// 🔹 6. Middleware Pipeline
// ===========================
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// ❌ لا تعمل Redirect للـ HTTPS عشان ما يعمل مشاكل مع CORS
// app.UseHttpsRedirection();

app.UseRouting();

// ✅ CORS لازم يجي قبل Authentication
app.UseCors("AllowFrontend");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// ✅ Log عند التشغيل
Console.WriteLine($"🚀 SkillOva API is running on: {DateTime.Now}");

app.Run();
