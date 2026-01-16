using Healthcare.Claims.Processor.Infra.Swagger;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Serilog;


namespace Healthcare.Claims.Processor.IoC.Extensions
{
    public static class WebApplicationBuilderExtensions
    {
        public static WebApplicationBuilder AddApiDependencies(this WebApplicationBuilder builder)
        {
            // Serilog (console)
            builder.Host.UseSerilog((ctx, services, cfg) =>
            {
                cfg.MinimumLevel.Information()
                   .MinimumLevel.Override("Microsoft", Serilog.Events.LogEventLevel.Warning)
                   .MinimumLevel.Override("Microsoft.AspNetCore", Serilog.Events.LogEventLevel.Warning)
                   .Enrich.FromLogContext()
                   .WriteTo.Console();
            });


            builder.Services
                .AddControllers()
                .AddJsonOptions(o =>
                    o.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase);

            builder.Services.AddEndpointsApiExplorer();


            builder.Services.AddClaimsProcessor(builder.Configuration);


            builder.Services.AddSwaggerVersioning();

            return builder;
        }
    }
}
