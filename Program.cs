using System.Reflection;
using System.Text;
using API_AIDI.Data;
using API_AIDI.Middleware;
using API_AIDI.Repositories.Implementations;
using API_AIDI.Repositories.Interfaces;
using API_AIDI.Security;
using API_AIDI.Services.Implementations;
using API_AIDI.Services.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// =========================================================================
// 1. Cấu hình Dịch vụ (Dependency Injection)
// =========================================================================

// Đăng ký Controllers với thiết lập JSON chuẩn camelCase
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
        options.JsonSerializerOptions.DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull;
    });

// Cấu hình CORS để cho phép các client frontend/mobile/desktop kết nối
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Đăng ký Data Factory
builder.Services.AddSingleton<IDbConnectionFactory, SqlConnectionFactory>();

// Đăng ký Security & Password Hasher & JWT Token Generator
builder.Services.AddSingleton<IPasswordHasher, PasswordHasher>();
builder.Services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();

// Đăng ký Real-time API Monitor (In-Memory Ring Buffer + SSE + SQL Server Background Writer)
builder.Services.AddSingleton<ApiMonitorStore>();
builder.Services.AddHostedService<ApiLogBackgroundService>();

// Đăng ký Repositories & Services theo vòng đời Scoped
builder.Services.AddScoped<ITaiKhoanApiRepository, TaiKhoanApiRepository>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ICostingSheetRepository, CostingSheetRepository>();
builder.Services.AddScoped<ICostingSheetService, CostingSheetService>();
builder.Services.AddScoped<IApprovalRepository, ApprovalRepository>();
builder.Services.AddScoped<IApprovalService, ApprovalService>();
builder.Services.AddScoped<IPdxRepository, PdxRepository>();
builder.Services.AddScoped<IPdxService, PdxService>();
builder.Services.AddScoped<ILcpRepository, LcpRepository>();
builder.Services.AddScoped<ILcpService, LcpService>();
builder.Services.AddScoped<ILthRepository, LthRepository>();
builder.Services.AddScoped<ILthService, LthService>();
builder.Services.AddScoped<IBomRepository, BomRepository>();
builder.Services.AddScoped<IBomService, BomService>();

// =========================================================================
// 2. Cấu hình Xác thực JWT Bearer Token (Authentication & Authorization)
// =========================================================================
var jwtKey = builder.Configuration["Jwt:Key"] ?? "AIDI_SUPER_SECRET_SECURITY_KEY_2026_VERY_SECURE_KEY_128_BITS!";
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "AIDI_API";
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? "AIDI_Clients";

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
        ValidateIssuer = true,
        ValidIssuer = jwtIssuer,
        ValidateAudience = true,
        ValidAudience = jwtAudience,
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero // Hết hạn chính xác, không tính thời gian chênh lệch mặc định
    };
});

builder.Services.AddAuthorization();

// =========================================================================
// 3. Cấu hình Swagger / OpenAPI Documentation kèm nút Authorize
// =========================================================================
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "AIDI Enterprise Web API",
        Version = "v1",
        Description = "Hệ thống Web API cung cấp các dịch vụ dữ liệu và giám định."
    });

    // Cấu hình Nút Authorize bảo mật JWT Bearer trên giao diện Swagger UI
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Nhập chuỗi JWT Access Token (nhận từ API /api/auth/login). Ví dụ: eyJhbGciOi..."
    });

    // Cấu hình xác thực qua Header X-API-KEY (dành cho Client phần mềm/Cron/WinForms)
    options.AddSecurityDefinition("ApiKey", new OpenApiSecurityScheme
    {
        Name = "X-API-KEY",
        Type = SecuritySchemeType.ApiKey,
        In = ParameterLocation.Header,
        Description = "Nhập khóa API Key hợp lệ được cấp bởi quản trị viên."
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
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
        },
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "ApiKey"
                }
            },
            Array.Empty<string>()
        }
    });

    // Đọc file XML Documentation tự sinh từ source code
    var xmlFilename = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFilename);
    if (File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath);
    }

    options.EnableAnnotations();
});

var app = builder.Build();

// =========================================================================
// 4. Cấu hình HTTP Request Pipeline (Middleware)
// =========================================================================

// Middleware xử lý lỗi tập trung toàn hệ thống (Đặt ở đầu pipeline để bắt trọn ngoại lệ)
app.UseMiddleware<GlobalExceptionMiddleware>();

// Chặn truy cập từ ngoài mạng LAN đối với trang /monitor và API /api/monitor/*
app.Use(async (context, next) =>
{
    var path = context.Request.Path.Value ?? string.Empty;
    if (path.StartsWith("/monitor", StringComparison.OrdinalIgnoreCase) ||
        path.StartsWith("/api/monitor", StringComparison.OrdinalIgnoreCase))
    {
        if (!LanAccessHelper.IsLanAddress(context.Connection.RemoteIpAddress))
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            context.Response.ContentType = "text/plain; charset=utf-8";
            await context.Response.WriteAsync("Truy cập bị từ chối: Trang giám sát chỉ cho phép từ mạng LAN nội bộ.");
            return;
        }
        if (path.Equals("/monitor", StringComparison.OrdinalIgnoreCase))
        {
            context.Response.Redirect("/monitor/index.html");
            return;
        }
    }
    await next();
});

// Phục vụ giao diện web tĩnh (wwwroot/monitor/index.html)
app.UseStaticFiles();

// Middleware ghi nhận mọi request /api/* theo thời gian thực (bỏ qua /api/monitor/*)
app.UseMiddleware<ApiRequestMonitorMiddleware>();

// Middleware xác thực qua Header X-API-KEY (cho phép xác thực song song cả Bearer Token và API Key)
app.UseMiddleware<ApiKeyMiddleware>();

// Cấu hình hiển thị Swagger UI
var isSwaggerEnabled = app.Configuration.GetValue<bool>("Swagger:Enabled", true);
if (app.Environment.IsDevelopment() || isSwaggerEnabled)
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "AIDI Enterprise Web API v1");
        c.RoutePrefix = "swagger"; // Truy cập Swagger qua: http://localhost:port/swagger
        c.DocumentTitle = "AIDI API Documentation";
        c.DisplayRequestDuration(); // Hiển thị thời gian thực thi của mỗi request
        c.DefaultModelsExpandDepth(-1); // Ẩn hoàn toàn mục Schemas ở cuối trang Swagger UI
    });
}

app.UseHttpsRedirection();

app.UseCors("AllowAll");

// Kích hoạt Xác thực danh tính & Phân quyền truy cập
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
