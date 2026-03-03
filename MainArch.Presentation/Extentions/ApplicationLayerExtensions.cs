using AspNetCoreRateLimit;
using MainArch.Application.Common.Mapper;
using MainArch.Application.Interfaces;
using MainArch.Application.Services.Contract.PictureService;
using MainArch.Application.Services.Contract.Product;
using MainArch.Application.Services.ProductService;
using MainArch.Infrastructure.persistence;
using MainArch.Presentation.Helper.PictureService;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
namespace MainArch.Presentation
{
    public static class ApplicationLayerExtensions
    {
        public static IServiceCollection AddApplicationLayerServices(this IServiceCollection services)
        {

           
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            services.AddScoped<IPictureHandleService, PictureHandleService>();


            services.AddScoped<IProductService, ProductServices>();

            services.AddAutoMapper(cfg =>
            {
                cfg.ShouldMapMethod = methodInfo => false;
            }, AppDomain.CurrentDomain.GetAssemblies());

            services.AddAutoMapper(typeof(MappingProfile));
            services.Configure<DataProtectionTokenProviderOptions>(options =>
            {
                options.TokenLifespan = TimeSpan.FromHours(1);
            });
            services.AddCors(options =>
            {
                options.AddPolicy("AllowCors",
                    builder => builder
                        .AllowAnyOrigin()
                        .AllowAnyMethod()
                        .AllowAnyHeader());
            });

            #region Rate Limit
            services.AddMemoryCache();
            services.AddDistributedMemoryCache();
            services.AddSingleton<IIpPolicyStore, DistributedCacheIpPolicyStore>();
            services.AddSingleton<IRateLimitCounterStore, MemoryCacheRateLimitCounterStore>();
            services.AddSingleton<IRateLimitConfiguration, RateLimitConfiguration>();
            services.AddSingleton<IProcessingStrategy, AsyncKeyLockProcessingStrategy>();

            services.Configure<IpRateLimitOptions>(options =>
            {
                options.GeneralRules = new List<RateLimitRule>
                {
                    new RateLimitRule
                    {
                        Endpoint = "*",
                        Limit = 100,
                        Period = "1m"
                    }
                };
            });
            #endregion

            // SignalR
            services.AddSignalR();


            return services;
        }
    }
}
