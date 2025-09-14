using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using FileIngestionSystem.Processor.Models;

namespace FileIngestionSystem.Processor.Services
{
    public class ApiService : IApiService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<ApiService> _logger;
        private readonly string _baseUrl;

        public ApiService(HttpClient httpClient, ILogger<ApiService> logger, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _logger = logger;
            _baseUrl = configuration["ApiBaseUrl"] ?? "https://localhost:7000";
        }

        public async Task<List<FileMetadataDto>> GetPendingFilesAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_baseUrl}/api/backgroundjobs/pending");
                response.EnsureSuccessStatusCode();

                var jsonContent = await response.Content.ReadAsStringAsync();
                var files = JsonSerializer.Deserialize<List<FileMetadataDto>>(jsonContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return files ?? new List<FileMetadataDto>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving pending files from API");
                return new List<FileMetadataDto>();
            }
        }

        public async Task UpdateFileStatusAsync(int fileId, FileStatusUpdateDto statusUpdate)
        {
            try
            {
                var json = JsonSerializer.Serialize(statusUpdate);
                var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");

                var response = await _httpClient.PutAsync($"{_baseUrl}/api/backgroundjobs/{fileId}/status", content);
                response.EnsureSuccessStatusCode();

                _logger.LogInformation("File status updated successfully: {FileId} -> {Status}", fileId, statusUpdate.Status);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating file status for ID: {FileId}", fileId);
                throw;
            }
        }

        public async Task<Stream> DownloadFileAsync(string storedFileName)
        {
            try
            {
                // For now, we'll assume the file is stored locally in the same directory structure
                // In a real implementation, this would call the API to download the file
                var filePath = Path.Combine("FileStorage", storedFileName);
                
                if (!File.Exists(filePath))
                {
                    throw new FileNotFoundException($"File not found: {storedFileName}");
                }

                return new FileStream(filePath, FileMode.Open, FileAccess.Read);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error downloading file: {FileName}", storedFileName);
                throw;
            }
        }
    }
}
