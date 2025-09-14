using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using FileIngestionSystem.Processor.Services;

var builder = Host.CreateApplicationBuilder(args);

// Add services
builder.Services.AddHttpClient<IApiService, ApiService>();
builder.Services.AddScoped<IFileProcessorService, FileProcessorService>();
builder.Services.AddScoped<BackgroundProcessorService>();

// Add logging
builder.Services.AddLogging(logging =>
{
    logging.AddConsole();
    logging.SetMinimumLevel(LogLevel.Information);
});

var host = builder.Build();

// Get the background processor service and run it
var backgroundProcessor = host.Services.GetRequiredService<BackgroundProcessorService>();

try
{
    Console.WriteLine("File Ingestion Background Processor started...");
    Console.WriteLine("Press Ctrl+C to stop the processor.");
    
    await backgroundProcessor.StartAsync();
}
catch (Exception ex)
{
    var logger = host.Services.GetRequiredService<ILogger<Program>>();
    logger.LogError(ex, "An error occurred while running the background processor");
}
finally
{
    await backgroundProcessor.StopAsync();
}
