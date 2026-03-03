using AspNetCoreRateLimit;
using MainArch.Domain.Entities;
using MainArch.Infrastructure.Data;
using MainArch.Presentation.MiddelWares;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace MainArch.Presentation
{
    public static class StartupConfig
    {
        public static void AddApplicationDependencies(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddSwaggerDocumentation();
            services.AddControllers();
            services.AddApplicationLayerServices();
            services.AddCustomValidationErrors();
            services.AddDatabase(configuration.GetConnectionString("DefaultConnection")!, configuration);
        }
        private static async Task<WebApplication> LoggerMiddleWare(this WebApplication app)
        {
            #region Update Database Automaticaly
            var scope = app.Services.CreateScope(); 

            try
            {
                var services = scope.ServiceProvider;
                var _dbcontext = services.GetRequiredService<AppDbContext>();
                var loggerFactory = services.GetRequiredService<ILoggerFactory>(); 
                try
                {
                    await _dbcontext.Database.MigrateAsync(); 
                }
                catch (Exception ex)
                {
                    var logger = loggerFactory.CreateLogger("Migration");
                    logger.LogError(ex, "An error occurred during migration!");
                }
            }
            finally
            {
                scope.Dispose(); 
            }
            #endregion
            return app;
        }
        public static async Task UseApplicationPipeline(this WebApplication app)
        {
            app.UseMiddleware<ExceptionMiddleware>();
            await app.LoggerMiddleWare(); 

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseCors("AllowCors");
            app.UseIpRateLimiting();


            app.UseAuthentication();
            app.UseAuthorization();
            app.UseSwaggerDocumentation();


            app.MapControllers();

        }
    }
}
