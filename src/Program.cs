using HealthyNorca.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging; // Added this line
using System.Linq; // Added this line

namespace HealthyNorca
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var host = CreateHostBuilder(args).Build();

            using (var scope = host.Services.CreateScope())
            {
                var services = scope.ServiceProvider;
                var context = services.GetRequiredService<ApplicationDbContext>();
                context.Database.Migrate();

                // Add logging for database content
                var logger = services.GetRequiredService<ILogger<Program>>(); // Get logger
                try
                {
                    var employeeCount = context.Employees.Count();
                    logger.LogInformation($"Database contains {employeeCount} employees after migration.");
                }
                catch (Exception ex)
                {
                    logger.LogError(ex, "Error checking employee count after migration.");
                }
            }

            host.Run();
        }

        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    webBuilder.UseStartup<Startup>();
                });
    }
}
