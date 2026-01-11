using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using SalesAnalytics.BackgroundJobs;
using SalesAnalytics.Caching;
using SalesAnalytics.Middleware;
using SalesAnalytics.Repositories;
using SalesAnalytics.Services;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

#region Logging

Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .WriteTo.Console()
    .WriteTo.File("Logs/app-.log", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();  

#endregion

#region Caching (Redis / In-Memory Toggle)

var redisEnabled = builder.Configuration.GetValue<bool>("Redis:Enabled");

if (redisEnabled)
{
    builder.Services.AddStackExchangeRedisCache(options =>
    {
        options.Configuration =
            builder.Configuration["Redis:ConnectionString"];
        options.InstanceName =
            builder.Configuration["Redis:InstanceName"];
    });
}
else
{
    builder.Services.AddDistributedMemoryCache();
}

#endregion

#region Controllers & Validation

builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = context =>
        {
            var errors = context.ModelState
                .Where(e => e.Value.Errors.Count > 0)
                .Select(e => new
                {
                    Field = e.Key,
                    Error = e.Value.Errors.First().ErrorMessage
                });

            return new BadRequestObjectResult(new
            {
                status = 400,
                errors
            });
        };
    });

#endregion

#region Swagger

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

#endregion

#region Database & Application Services

builder.Services.AddScoped<MySqlConnection>(_ =>
    new MySqlConnection(
        builder.Configuration.GetConnectionString("MySql"))
);

builder.Services.AddScoped<CsvBatchInserter>();
builder.Services.AddScoped<DataRefreshLogRepository>();
builder.Services.AddScoped<CsvDataLoaderService>();
builder.Services.AddScoped<RevenueRepository>();
builder.Services.AddScoped<RevenueService>();
builder.Services.AddScoped<CacheInvalidationService>();

#endregion

#region Background Jobs

builder.Services.AddHostedService<DataRefreshBackgroundService>();

#endregion

#region Health Checks

builder.Services.AddHealthChecks();

#endregion

var app = builder.Build();

#region Middleware Pipeline

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseSerilogRequestLogging();

app.UseMiddleware<GlobalExceptionMiddleware>();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();
app.MapHealthChecks("/health");

#endregion

app.Run();
