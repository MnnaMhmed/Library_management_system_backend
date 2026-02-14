using Library.Application.Common.Settings;
using Library.Infrastructure.DependencyInjection;
using Microsoft.OpenApi.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Library.Application.Interfaces;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using Library.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Library.Application.Interfaces.Library.Application.Interfaces;
using Library.Infrastructure.Authentication;
using Library.Application.Interfaces;
using Library.Infrastructure.Authentication;
using Library.Infrastructure;
using Library.Infrastructure.Hubs;
using Library.Infrastructure.Hubs;
using Library.Infrastructure.Hubs;
using Library.Application.Services;

var builder = WebApplication.CreateBuilder(args);

// Add controllers
builder.Services.AddControllers();
builder.Services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();
builder.Services.AddSignalR();
// Add custom services
builder.Services.AddInfrastructureServices(builder.Configuration);
builder.Services.AddDbContext<LibraryDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));// Swagger
builder.Services.AddEndpointsApiExplorer();


// JWT Settings
var jwtSettings = new JwtSettings();
builder.Configuration.Bind(nameof(JwtSettings), jwtSettings);
builder.Services.Configure<JwtSettings>(builder.Configuration.GetSection(nameof(JwtSettings)));

// Add JWT Token Generator to DI
builder.Services.AddSingleton<IJwtTokenGenerator, JwtTokenGenerator>();

// JWT Authentication
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtSettings.Issuer,
            ValidAudience = jwtSettings.Audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Key))
        };
    });
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Library Management API",
        Version = "v1",
        Description = "An API for managing library system using Clean Architecture"
    });

    // إضافة إعدادات JWT
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "أدخل 'Bearer' ثم مسافة ثم التوكن"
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
            new string[] {}
        }
    });
});
builder.Services.AddSignalR();
////builder.Services.AddHostedService<RabbitMqConsumer>();
////builder.Services.AddSingleton<RabbitMqProducer>();
builder.Services.AddScoped<NotificationService>();

// Authorization & CORS
builder.Services.AddAuthorization();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        builder => builder.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
});

var app = builder.Build();
app.MapControllers();

// Map SignalR Hub

app.MapHub<NotificationHub>("/notifications");
// Swagger UI
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Middlewares
app.UseCors("AllowAll");
app.UseHttpsRedirection();

app.UseAuthentication(); // مهم قبل UseAuthorization
app.UseAuthorization();

app.MapControllers();

app.Run();
