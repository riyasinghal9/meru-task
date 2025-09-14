using Microsoft.Extensions.Logging;
using FileIngestionSystem.Processor.Models;

namespace FileIngestionSystem.Processor.Services
{
    public class BackgroundProcessorService
    {
        private readonly IApiService _apiService;
        private readonly IFileProcessorService _fileProcessorService;
        private readonly ILogger<BackgroundProcessorService> _logger;
        private readonly CancellationTokenSource _cancellationTokenSource;
        private Task? _processingTask;

        public BackgroundProcessorService(
            IApiService apiService,
            IFileProcessorService fileProcessorService,
            ILogger<BackgroundProcessorService> logger)
        {
            _apiService = apiService;
            _fileProcessorService = fileProcessorService;
            _logger = logger;
            _cancellationTokenSource = new CancellationTokenSource();
        }

        public async Task StartAsync()
        {
            _logger.LogInformation("Background processor service started");

            _processingTask = Task.Run(async () =>
            {
                while (!_cancellationTokenSource.Token.IsCancellationRequested)
                {
                    try
                    {
                        await ProcessPendingFilesAsync();
                        
                        // Wait for 30 seconds before checking again
                        await Task.Delay(30000, _cancellationTokenSource.Token);
                    }
                    catch (OperationCanceledException)
                    {
                        // Expected when cancellation is requested
                        break;
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error in background processing loop");
                        
                        // Wait a bit longer on error before retrying
                        try
                        {
                            await Task.Delay(60000, _cancellationTokenSource.Token);
                        }
                        catch (OperationCanceledException)
                        {
                            break;
                        }
                    }
                }
            }, _cancellationTokenSource.Token);

            // Wait for the processing task to complete
            await _processingTask;
        }

        public async Task StopAsync()
        {
            _logger.LogInformation("Stopping background processor service...");
            
            _cancellationTokenSource.Cancel();
            
            if (_processingTask != null)
            {
                try
                {
                    await _processingTask;
                }
                catch (OperationCanceledException)
                {
                    // Expected when cancellation is requested
                }
            }
            
            _cancellationTokenSource.Dispose();
            _logger.LogInformation("Background processor service stopped");
        }

        private async Task ProcessPendingFilesAsync()
        {
            try
            {
                _logger.LogDebug("Checking for pending files...");
                
                var pendingFiles = await _apiService.GetPendingFilesAsync();
                
                if (pendingFiles.Count == 0)
                {
                    _logger.LogDebug("No pending files found");
                    return;
                }

                _logger.LogInformation("Found {Count} pending files to process", pendingFiles.Count);

                // Process files sequentially to avoid overwhelming the system
                foreach (var file in pendingFiles)
                {
                    if (_cancellationTokenSource.Token.IsCancellationRequested)
                    {
                        break;
                    }

                    try
                    {
                        _logger.LogInformation("Processing file: {FileName} (ID: {FileId})", 
                            file.OriginalFileName, file.Id);
                        
                        await _fileProcessorService.ProcessFileAsync(file);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error processing file: {FileName} (ID: {FileId})", 
                            file.OriginalFileName, file.Id);
                        
                        // Try to update the file status to failed
                        try
                        {
                            await _apiService.UpdateFileStatusAsync(file.Id, new FileStatusUpdateDto
                            {
                                Status = "Failed",
                                ErrorMessage = ex.Message
                            });
                        }
                        catch (Exception updateEx)
                        {
                            _logger.LogError(updateEx, "Failed to update file status to failed for file: {FileId}", file.Id);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in ProcessPendingFilesAsync");
                throw;
            }
        }
    }
}
