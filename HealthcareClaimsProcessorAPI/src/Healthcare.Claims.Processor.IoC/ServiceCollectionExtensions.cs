using Healthcare.Claims.Processor.Application.AntiCorruption;
using Healthcare.Claims.Processor.Application.Interfaces;
using Healthcare.Claims.Processor.Application.Services;
using Healthcare.Claims.Processor.Data.Context;
using Healthcare.Claims.Processor.Data.Entities;
using Healthcare.Claims.Processor.Data.Repositories;
using Healthcare.Claims.Processor.Domain.Entities;
using Healthcare.Claims.Processor.Domain.Interfaces;
using Mapster;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Healthcare.Claims.Processor.IoC
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddClaimsProcessor(
            this IServiceCollection services,
            IConfiguration configuration)
        {

            // DbContext (InMemory)
            services.AddDbContext<ClaimsDbContext>(options =>
                {
                    var dbName = configuration.GetValue<string>("Database:InMemoryName") ?? "ClaimsProcessorDb";
                    options.UseInMemoryDatabase(dbName);
                });


            // Mapster (ACL Data <-> Domain)
            var mapsterConfig = new TypeAdapterConfig();
            ClaimMapsterConfig.Register(mapsterConfig);
            ApiClaimMapsterConfig.Register(mapsterConfig);
            services.AddSingleton(mapsterConfig);
            services.AddScoped<IMapper, ServiceMapper>();


            // Repository
            services.AddScoped<IGenericRepository<Claim>>(sp =>
            {
                var dbContext = sp.GetRequiredService<ClaimsDbContext>();
                var cfg = sp.GetRequiredService<TypeAdapterConfig>();
                var logger = sp.GetRequiredService<ILogger<EfGenericRepository<Claim, ClaimEntity>>>();

                return new EfGenericRepository<Claim, ClaimEntity>(dbContext, cfg, logger);
            });


            // Application Services
            services.AddScoped<IClaimsValidationService, ClaimsValidationService>();

            return services;
        }
    }
}
