using System.Text;
using System.Security.Claims;  // ADD THIS - Required for ClaimTypes
using LeaveManagement.API.Middleware;
using LeaveManagement.Application.DTOs.Requests.Auth;
using LeaveManagement.Application.DTOs.Requests.Leave;
using LeaveManagement.Application.Services;
using LeaveManagement.Application.Services.Interface;
using LeaveManagement.Application.Validators.FluentValidation;
using LeaveManagement.Application.Validators.Interface;
using LeaveManagement.Infrastructure.Caching;
using LeaveManagement.Infrastructure.Data;
using LeaveManagement.Infrastructure.Data.Interfaces;
using LeaveManagement.Infrastructure.Data.Repositories;
using LeaveManagement.Infrastructure.Security;
using LeaveManagement.Infrastructure.Security.Interfaces;
using LeaveManagement.Shared.Constants;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

namespace LeaveManagement.API.Extensions
{
    public static class ServiceExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
        {
            // Database
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"),
                    sqlOptions => sqlOptions.MigrationsAssembly("LeaveManagement.Infrastructure")));

            // Memory Cache
            services.AddMemoryCache();
            services.AddScoped<ICacheService, MemoryCacheService>();

            // Repositories
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<ILeaveRepository, LeaveRepository>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            // Security
            services.AddScoped<IPasswordHasher, PasswordHasher>();
            services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();
            services.AddScoped<IEncryptionHelper, EncryptionHelper>();
            services.AddScoped<IConnectionStringEncryptor, ConnectionStringEncryptor>();

            // Application Services
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<ILeaveService, LeaveService>();

            // Validators - Register with adapter pattern to avoid interface conflicts
            services.AddScoped<FluentValidation.IValidator<LoginRequest>, LoginRequestValidator>();
            services.AddScoped<FluentValidation.IValidator<RegisterRequest>, RegisterRequestValidator>();
            services.AddScoped<FluentValidation.IValidator<ApplyLeaveRequest>, ApplyLeaveRequestValidator>();
            services.AddScoped<FluentValidation.IValidator<ChangePasswordRequest>, ChangePasswordRequestValidator>();

            // Register your custom IValidator interface using the adapter
            services.AddScoped<IValidator<LoginRequest>>(sp =>
                new FluentValidationAdapter<LoginRequest>(
                    sp.GetRequiredService<FluentValidation.IValidator<LoginRequest>>()
                ));
            services.AddScoped<IValidator<RegisterRequest>>(sp =>
                new FluentValidationAdapter<RegisterRequest>(
                    sp.GetRequiredService<FluentValidation.IValidator<RegisterRequest>>()
                ));
            services.AddScoped<IValidator<ApplyLeaveRequest>>(sp =>
                new FluentValidationAdapter<ApplyLeaveRequest>(
                    sp.GetRequiredService<FluentValidation.IValidator<ApplyLeaveRequest>>()
                ));
            services.AddScoped<IValidator<ChangePasswordRequest>>(sp =>
                new FluentValidationAdapter<ChangePasswordRequest>(
                    sp.GetRequiredService<FluentValidation.IValidator<ChangePasswordRequest>>()
                ));

            return services;
        }

        public static IServiceCollection AddJwtAuthentication(this IServiceCollection services, IConfiguration configuration)
        {
            var key = Encoding.ASCII.GetBytes(configuration["Jwt:Key"]!);

            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.SaveToken = true;
                options.RequireHttpsMetadata = false; // Set to true in production

                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = configuration["Jwt:Issuer"],
                    ValidAudience = configuration["Jwt:Audience"],
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ClockSkew = TimeSpan.Zero,
                    RoleClaimType = ClaimTypes.Role,           // Now works with System.Security.Claims
                    NameClaimType = ClaimTypes.NameIdentifier   // Now works with System.Security.Claims
                };

                options.Events = new JwtBearerEvents
                {
                    OnAuthenticationFailed = context =>
                    {
                        if (context.Exception.GetType() == typeof(SecurityTokenExpiredException))
                        {
                            context.Response.Headers.Add("Token-Expired", "true");
                        }
                        return Task.CompletedTask;
                    }
                };
            });

            services.AddAuthorization(options =>
            {
                options.AddPolicy(AppConstants.Policies.RequireAdmin,
                    policy => policy.RequireRole(AppConstants.Roles.Admin));

                options.AddPolicy(AppConstants.Policies.RequireManager,
                    policy => policy.RequireRole(AppConstants.Roles.Manager));

                options.AddPolicy(AppConstants.Policies.RequireEmployee,
                    policy => policy.RequireRole(AppConstants.Roles.Employee));

                options.AddPolicy(AppConstants.Policies.RequireAdminOrManager,
                    policy => policy.RequireRole(AppConstants.Roles.Admin, AppConstants.Roles.Manager));
            });

            return services;
        }

        public static IServiceCollection AddSwaggerWithJwt(this IServiceCollection services)
        {
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "Leave Management API",
                    Version = "v1",
                    Description = "A Clean Architecture Leave Management System with JWT Authentication",
                    Contact = new OpenApiContact
                    {
                        Name = "Your Name",
                        Email = "your.email@example.com"
                    }
                });

                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    //Description = "JWT Authorization header using the Bearer scheme. Enter 'Bearer' [space] and then your token",
                    //Name = "Authorization",
                    //In = ParameterLocation.Header,
                    //Type = SecuritySchemeType.ApiKey,
                    //Scheme = "Bearer"
                    
                    Name = "Authorization",
                    
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat="JWT",
                    In = ParameterLocation.Header,
                    Description = "JWT Authorization header using the Bearer scheme. Enter 'Bearer' [space] and then your token",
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

                // Include XML comments
                var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
                var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
                if (File.Exists(xmlPath))
                {
                    c.IncludeXmlComments(xmlPath);
                }
            });

            return services;
        }

        public static IServiceCollection AddCorsPolicy(this IServiceCollection services)
        {
            services.AddCors(options =>
            {
                options.AddPolicy("AllowAll", builder =>
                {
                    builder.AllowAnyOrigin()
                           .AllowAnyMethod()
                           .AllowAnyHeader();
                });

                options.AddPolicy("AllowSpecificOrigins", builder =>
                {
                    builder.WithOrigins("http://localhost:4200", "https://myapp.com")
                           .AllowAnyMethod()
                           .AllowAnyHeader()
                           .AllowCredentials();
                });
            });

            return services;
        }

        public static IServiceCollection AddMiddleware(this IServiceCollection services)
        {
            services.AddScoped<ExceptionMiddleware>();
            services.AddScoped<RequestLoggingMiddleware>();
            services.AddScoped<SecurityHeadersMiddleware>();
            services.AddScoped<JwtMiddleware>();

            return services;
        }
    }
}