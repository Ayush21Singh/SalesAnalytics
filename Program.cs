using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using SalesAnalytics.BackgroundJobs;
using SalesAnalytics.Caching;
using SalesAnalytics.Middleware;
using SalesAnalytics.Repositories;
using SalesAnalytics.Services;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .WriteTo.Console()
    .WriteTo.File("Logs/app-.log", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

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

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddMemoryCache();



builder.Services.AddScoped<MySqlConnection>(_ =>
    new MySqlConnection(builder.Configuration.GetConnectionString("MySql"))
);
builder.Services.AddScoped<CsvBatchInserter>();
builder.Services.AddScoped<DataRefreshLogRepository>();
builder.Services.AddScoped<CsvDataLoaderService>();
builder.Services.AddScoped<RevenueRepository>();
builder.Services.AddScoped<RevenueService>();
builder.Services.AddScoped<CacheInvalidationService>();
builder.Services.AddHostedService<DataRefreshBackgroundService>();


builder.Services.AddHealthChecks();

var app = builder.Build();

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



app.Run();
