using LeaveManagement.API.Extensions;
using LeaveManagement.API.Filters;
using LeaveManagement.Domain.Entities;
using LeaveManagement.Domain.Enums;
using LeaveManagement.Infrastructure.Data;
using LeaveManagement.Infrastructure.Security.Interfaces;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace LeaveManagement.API
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            
            builder.Host.UseSerilog((context, config) =>
            {
                config.ReadFrom.Configuration(context.Configuration)
                      .Enrich.FromLogContext()
                      .Enrich.WithMachineName()
                      .Enrich.WithThreadId()
                      .WriteTo.Console(outputTemplate:
                          "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}")
                      .WriteTo.File(
                          path: "Logs/log-.txt",
                          rollingInterval: RollingInterval.Day,
                          retainedFileCountLimit: 30,
                          outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj}{NewLine}{Exception}")
                      .WriteTo.File(
                          path: "Logs/error-.txt",
                          restrictedToMinimumLevel: Serilog.Events.LogEventLevel.Error,
                          rollingInterval: RollingInterval.Day,
                          retainedFileCountLimit: 30);
            });

            
            builder.Services.AddControllers(options =>
            {
                options.Filters.Add<ValidateModelAttribute>();
            });

            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerWithJwt();
            builder.Services.AddApplicationServices(builder.Configuration);
            builder.Services.AddJwtAuthentication(builder.Configuration);
            builder.Services.AddCorsPolicy();
            builder.Services.AddMiddleware();

            var app = builder.Build();

           
            var logsDirectory = Path.Combine(Directory.GetCurrentDirectory(), "Logs");
            if (!Directory.Exists(logsDirectory))
            {
                Directory.CreateDirectory(logsDirectory);
            }

            
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI(c =>
                {
                    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Leave Management API V1");
                    c.RoutePrefix = "swagger"; 
                });

                
                Log.Information("Swagger UI available at: https://localhost:7281/swagger");
            }

            app.UseHttpsRedirection();
            app.UseCors("AllowAll");

           
            app.UseSecurityHeaders();
            app.UseRequestLogging();
            app.UseExceptionMiddleware();
            app.UseJwtMiddleware();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

           
            using (var scope = app.Services.CreateScope())
            {
                var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();

                await dbContext.Database.EnsureCreatedAsync();

               
                if (!await dbContext.Users.AnyAsync())
                {
                    var adminUser = new User
                    {
                        Email = "admin@clover.com",
                        PasswordHash = passwordHasher.HashPassword("Admin@123"),
                        FirstName = "Admin",
                        LastName = "User",
                        Role = UserRole.Admin,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    };

                    dbContext.Users.Add(adminUser);

                    
                    var employeeUser = new User
                    {
                        Email = "employee@clover.com",
                        PasswordHash = passwordHasher.HashPassword("Employee@123"),
                        FirstName = "Rahul",
                        LastName = "Bhosale",
                        Role = UserRole.Employee,
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    };

                    dbContext.Users.Add(employeeUser);

                    await dbContext.SaveChangesAsync();

                    Log.Information("Database seeded with admin and employee users");
                }
            }

            Log.Information("Application started successfully");

           
            foreach (var url in app.Urls)
            {
                Log.Information("Now listening on: {Url}", url);
            }

            await app.RunAsync();
        }
    }
}