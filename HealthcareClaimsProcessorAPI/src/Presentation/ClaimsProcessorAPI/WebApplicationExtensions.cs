using Serilog;

namespace ClaimsProcessorAPI
{
    public static class WebApplicationExtensions
    {
        public static WebApplication UseApiPipeline(this WebApplication app)
        {
            app.UseSerilogRequestLogging();

            app.UseSwagger();
            app.UseSwaggerUI(options =>
            {
                options.SwaggerEndpoint("/swagger/v1/swagger.json", "Claims Processor API v1");
            });

            app.MapControllers();

            return app;
        }
    }
}
