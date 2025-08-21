using HealthyNorca.Data;
using HealthyNorca.Repositories;
using HealthyNorca.Services;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.OpenApi.Models;
using Newtonsoft.Json;
using Microsoft.Extensions.Logging;

namespace HealthyNorca
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }
        
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlite(Configuration.GetConnectionString("DefaultConnection")));

            // Configure EF Core logging
            services.AddLogging(builder =>
            {
                builder.AddConsole(); // Add console logger
                builder.AddFilter("Microsoft.EntityFrameworkCore", LogLevel.Information); // Set log level for EF Core
            });

            // Repositories
            services.AddScoped<IPersonnelRepository, PersonnelRepository>();
            services.AddScoped<ICheckpointRepository, CheckpointRepository>();
            services.AddScoped<IViolationRepository, ViolationRepository>();

            // Services
            services.AddScoped<IPersonnelService, PersonnelService>();
            services.AddScoped<ICheckpointService, CheckpointService>();

            services.AddControllers().AddNewtonsoftJson(options =>
            {
                options.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
            });
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "HealthyNorca API", Version = "v1" });
            });
        }
        
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                app.UseSwagger();
                app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "HealthyNorca v1"));
            }

            app.UseHttpsRedirection();
            app.UseRouting();
            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
    }
}
