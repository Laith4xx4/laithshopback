// ✅ اختر الـ using الصحيح بناءً على مكان AppDbContext الفعلي
// using BlogsApi.Data;
using WebApplication1.Data;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using System.Text.Json.Serialization;
using WebApplication1.Services;

var builder = WebApplication.CreateBuilder(args);

// ======================================================
// 🔐 إعدادات JWT من appsettings.json
// ======================================================
var jwtSettings = builder.Configuration.GetSection("Jwt");
var key = Encoding.UTF8.GetBytes(jwtSettings["Key"]!);

// ======================================================
// 🧩 إعداد قاعدة البيانات (SQL Server)
// ======================================================
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ======================================================
// 👥 إعداد الهوية (Identity)
// ======================================================
builder.Services.AddIdentity<IdentityUser, IdentityRole>(options =>
{
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireDigit = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireLowercase = false;
})
.AddEntityFrameworkStores<AppDbContext>()
.AddDefaultTokenProviders();

// ======================================================
// 🔑 إعداد المصادقة باستخدام JWT
// ======================================================
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false; // ✅ لتجنب رفض HTTP أثناء التطوير فقط
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ClockSkew = TimeSpan.Zero // ✅ يمنع التأخير الزمني في انتهاء صلاحية التوكن
    };
});

builder.Services.AddAuthorization();

// ======================================================
// 🌍 تفعيل CORS للسماح بالاتصال من Flutter / React.js
// ======================================================
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy
            .AllowAnyOrigin()   // 🔒 مبدئيًا لأي مصدر، غيّرها لاحقًا لعنوان موقعك فقط
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});

// ======================================================
// 📦 إعداد Controllers + JSON + Swagger
// ======================================================
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // ✅ لتفادي أخطاء التكرار في العلاقات بين الجداول (مثل Category -> Products)
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "BlogsApi",
        Version = "v1",
        Description = "🚀 API للتكامل مع تطبيق Flutter وواجهة React.js"
    });

    // 🔐 تعريف مخطط أمان JWT في Swagger
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "أدخل التوكن بهذا الشكل: Bearer {your token}"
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
            Array.Empty<string>()
        }
    });
});

// ======================================================
// 🧰 تسجيل الخدمات (Dependency Injection)
// ======================================================
builder.Services.AddScoped<IFileService, FileService>();
builder.Services.AddScoped<IProductImageService, ProductImageService>();

// ======================================================
// 🚀 بناء التطبيق
// ======================================================
var app = builder.Build();

// ======================================================
// 🧭 Middleware
// ======================================================
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.UseDeveloperExceptionPage();
    // ✅ تعطيل HTTPS redirection في بيئة التطوير للسماح بـ HTTP فقط
}
else
{
    // ✅ يمكن تفعيل HSTS في بيئة الإنتاج
    app.UseHsts();
    app.UseHttpsRedirection();
}
app.UseStaticFiles();

// ✅ تفعيل CORS قبل Authentication
app.UseCors("AllowFrontend");

// 🔐 مصادقة وتفويض المستخدمين
app.UseAuthentication();
app.UseAuthorization();

// ✅ ربط الـ Controllers
app.MapControllers();

// ✅ تشغيل التطبيق
app.Run();
