using System.Text;
using FluentValidation;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using StudioWeddingServer.DTOs.UserPageDTOs.AuthDTOs;
using StudioWeddingServer.Filters;
using StudioWeddingServer.Hubs;
using StudioWeddingServer.Middlewares;
using StudioWeddingServer.Models;
using StudioWeddingServer.Services.AdminPageServices;
using StudioWeddingServer.Services.AdminPageServices.AdminAuthServices;
using StudioWeddingServer.Services.AdminPageServices.AdminBannerServices;
using StudioWeddingServer.Services.AdminPageServices.AdminBookingServices;
using StudioWeddingServer.Services.AdminPageServices.AdminCatalogServices;
using StudioWeddingServer.Services.AdminPageServices.AdminChatBotServices;
using StudioWeddingServer.Services.AdminPageServices.AdminCustomerContactServices;
using StudioWeddingServer.Services.AdminPageServices.AdminPaymentServices;
using StudioWeddingServer.Services.AdminPageServices.AdminPortfolioServices;
using StudioWeddingServer.Services.AdminPageServices.AdminReviewServices;
using StudioWeddingServer.Services.AdminPageServices.AdminUserRoleServices;
using StudioWeddingServer.Services.AdminPageServices.AdminWeddingTemplateServices;
using StudioWeddingServer.Services.AdminPageServices.AdminWeddingVideoServices;
using StudioWeddingServer.Services.NotificationServices;
using StudioWeddingServer.Tools.AdminPage;
using StudioWeddingServer.Services.AuthServices.LoginServices;
using StudioWeddingServer.Services.AuthServices.RegisterServices;
using StudioWeddingServer.Services.EmailServices;
using StudioWeddingServer.Services.ForgotServices;
using StudioWeddingServer.Services.UserPageServices.AboutServices;
using StudioWeddingServer.Services.UserPageServices.AlbumServices;
using Google.GenAI;
using StudioWeddingServer.Services.UserPageServices.BookingServices;
using StudioWeddingServer.Services.UserPageServices.ChatbotServices;
using StudioWeddingServer.Tools.UserPage;
using StudioWeddingServer.Services.UserPageServices.EmailServices;
using StudioWeddingServer.Services.UserPageServices.HomeServices;
using StudioWeddingServer.Services.UserPageServices.PackageServices;
using StudioWeddingServer.Services.UserPageServices.PaymentServices;
using StudioWeddingServer.Services.UserPageServices.ProfileServices;
using StudioWeddingServer.Services.UserPageServices.ReviewServices;
using StudioWeddingServer.Services.UserPageServices.SendEmailServices;
using StudioWeddingServer.Services.UserPageServices.ServiceServices;
using StudioWeddingServer.Services.UserPageServices.VideoServices;
using StudioWeddingServer.Services.UserPageServices.WeddingTemplateServices;

var builder = WebApplication.CreateBuilder(args);

// Add services + Global FluentValidation Action Filter
builder.Services.AddControllers(options =>
{
    options.Filters.Add<FluentValidationActionFilter>();
});
builder.Services.AddValidatorsFromAssemblyContaining<Program>();
builder.Services.AddSignalR();

// Đăng ký MemoryCache (dùng để lưu OTP tạm thời)
builder.Services.AddMemoryCache();

// Sign In Dependency Inject for HomePage 
builder.Services.AddScoped<IHomeService, HomeService>();
// Sign in Dependency Inject for AuthService
builder.Services.AddScoped<ILoginService, LoginService>();
builder.Services.AddScoped<IRegisterService, RegisterService>();
// Sign in JWT service for function login 
// Sign in AlbumService 
builder.Services.AddScoped<IAlbumService, AlbumService>();
// Sign in Configution EmailSettings from appsettings.json
builder.Services.Configure<EmailSettingDto>(builder.Configuration.GetSection("EmailSettings"));
// Sign in Configution EmailService & ForgotService
builder.Services.AddScoped<ISendEmailService, SendEmailService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<IForgotService, ForgotService>();
// Sign in Configution Service Service 
builder.Services.AddScoped<IServiceService, ServiceService>();
// Sign in  PackageService
builder.Services.AddScoped<IPackageService, StudioWeddingServer.Services.UserPageServices.PackageServices.PackageService>();
builder.Services.AddScoped<IAboutService, AboutService>();
builder.Services.AddScoped<IProfileService, ProfileService>();
builder.Services.AddScoped<IBookingService, BookingService>();
builder.Services.AddScoped<IPaymentService, PaymentService>();
builder.Services.AddScoped<IReviewService, ReviewService>();
builder.Services.AddScoped<IWeddingTemplateService, WeddingTemplateService>();
builder.Services.AddScoped<IWeddingVideoService, WeddingVideoService>();
builder.Services.AddScoped<INotificationService, NotificationService>();

// Admin Page Services (tách Service layer đồng bộ như UserPageServices)
builder.Services.AddScoped<IAdminDashboardService, AdminDashboardService>();
builder.Services.AddScoped<IAdminAuthService, AdminAuthService>();
builder.Services.AddScoped<IAdminPortfolioService, AdminPortfolioService>();
builder.Services.AddScoped<IAdminCatalogService, AdminCatalogService>();
builder.Services.AddScoped<IAdminWeddingVideoService, AdminWeddingVideoService>();
builder.Services.AddScoped<IAdminWeddingTemplateService, AdminWeddingTemplateService>();
builder.Services.AddScoped<IAdminBannerService, AdminBannerService>();
builder.Services.AddScoped<IAdminBookingService, AdminBookingService>();
builder.Services.AddScoped<IAdminPaymentService, AdminPaymentService>();
builder.Services.AddScoped<IAdminReviewService, AdminReviewService>();
builder.Services.AddScoped<IAdminCustomerContactService, AdminCustomerContactService>();
builder.Services.AddScoped<IAdminUserRoleService, AdminUserRoleService>();
builder.Services.AddScoped<JwtService>();

// Gemini AI Client & Chatbot User (dùng trực tiếp Gemini API Key từ appsettings.json)
builder.Services.AddSingleton(_ =>
{
    var apiKey = builder.Configuration["Gemini:ApiKey"]?.Trim() ?? string.Empty;
    return new Client(apiKey: apiKey);
});
builder.Services.AddSingleton<ChatBotUserRuleLoader>();
builder.Services.AddScoped<ChatBotUserTools>();
builder.Services.AddScoped<IChatBotUserService, ChatBotUserService>();

// Chatbot Admin (tách riêng hoàn toàn khỏi Chatbot User)
builder.Services.AddSingleton<AdminChatBotRuleLoader>();
builder.Services.AddScoped<AdminChatBotTools>();
builder.Services.AddScoped<IAdminChatBotService, AdminChatBotService>();
// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
var connectionString =
    builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy
            .SetIsOriginAllowed(_ => true)
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

builder.Services.AddDbContext<StudioWeddingDbContext>(options =>
    options.UseNpgsql(connectionString)
);

// JWT
var jwtSettings = builder.Configuration.GetSection("Jwt");

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer = jwtSettings["Issuer"],
            ValidAudience = jwtSettings["Audience"],

            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtSettings["Key"]!)
            )
        };

        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                var accessToken = context.Request.Query["access_token"];
                var path = context.HttpContext.Request.Path;
                if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/hubs/notifications"))
                {
                    context.Token = accessToken;
                }
                return Task.CompletedTask;
            }
        };
    });


builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Description = "Nhập JWT token. Ví dụ: Bearer {token}"
    });

    options.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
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

builder.Services.AddAuthorization();
var app = builder.Build();

// Configure the HTTP request pipeline
app.UseMiddleware<GlobalExceptionMiddleware>();

if (app.Environment.IsDevelopment() || app.Environment.IsProduction())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowFrontend");
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapHub<NotificationHub>("/hubs/notifications");
app.MapGet("/", () => Results.Redirect("/swagger"));
app.Run();