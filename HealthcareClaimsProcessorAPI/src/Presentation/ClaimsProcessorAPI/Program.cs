
using ClaimsProcessorAPI;
using Healthcare.Claims.Processor.IoC.Extensions;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<ApiBehaviorOptions>(options =>
{
    options.SuppressModelStateInvalidFilter = true;
});

builder.AddApiDependencies();

var app = builder.Build();

app.UseApiPipeline();

app.Run();