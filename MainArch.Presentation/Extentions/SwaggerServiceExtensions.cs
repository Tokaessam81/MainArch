using MainArch.Presentation.Filters;
using Microsoft.OpenApi.Models;

namespace MainArch.Presentation
{
    public static class SwaggerServiceExtensions
    {
        public static IServiceCollection AddSwaggerDocumentation(this IServiceCollection services)
        {
            services.AddSwaggerGen(c =>
            {

                c.SwaggerDoc("v1", new OpenApiInfo
                 {
                     Title = "MainArch",
                     Version = "1.0.0"
                 });
                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "Bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "Enter token"
                });
                c.OperationFilter<AuthorizeCheckOperationFilter>();
            });

            return services;
        }

        public static WebApplication UseSwaggerDocumentation(this WebApplication app)
        {
            app.UseStaticFiles();
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.DocExpansion(Swashbuckle.AspNetCore.SwaggerUI.DocExpansion.None);
                c.EnableFilter();
                c.DisplayRequestDuration();
                c.DefaultModelsExpandDepth(-1);
                c.EnablePersistAuthorization();
                c.ShowExtensions();



            });

            return app;
        }
    }
}