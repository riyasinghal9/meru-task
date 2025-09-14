using FileIngestionSystem.API.Interfaces;
using System.Security.Cryptography;
using System.Text;

namespace FileIngestionSystem.API.Services
{
    public class LocalFileStorageService : IFileStorageService
    {
        private readonly string _storagePath;
        private readonly ILogger<LocalFileStorageService> _logger;

        public LocalFileStorageService(IConfiguration configuration, ILogger<LocalFileStorageService> logger)
        {
            _storagePath = configuration["FileStorage:Path"] ?? Path.Combine(Directory.GetCurrentDirectory(), "FileStorage");
            _logger = logger;
            
            // Ensure storage directory exists
            if (!Directory.Exists(_storagePath))
            {
                Directory.CreateDirectory(_storagePath);
            }
        }

        public async Task<string> SaveFileAsync(IFormFile file)
        {
            try
            {
                // Generate unique filename to avoid conflicts
                var uniqueFileName = GenerateUniqueFileName(file.FileName);
                var filePath = Path.Combine(_storagePath, uniqueFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                _logger.LogInformation("File saved successfully: {FileName}", uniqueFileName);
                return uniqueFileName;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving file: {FileName}", file.FileName);
                throw;
            }
        }

        public Task<Stream> GetFileAsync(string fileName)
        {
            try
            {
                var filePath = Path.Combine(_storagePath, fileName);
                
                if (!File.Exists(filePath))
                {
                    throw new FileNotFoundException($"File not found: {fileName}");
                }

                return Task.FromResult<Stream>(new FileStream(filePath, FileMode.Open, FileAccess.Read));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving file: {FileName}", fileName);
                throw;
            }
        }

        public Task<bool> DeleteFileAsync(string fileName)
        {
            try
            {
                var filePath = Path.Combine(_storagePath, fileName);
                
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                    _logger.LogInformation("File deleted successfully: {FileName}", fileName);
                    return Task.FromResult(true);
                }

                return Task.FromResult(false);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting file: {FileName}", fileName);
                return Task.FromResult(false);
            }
        }

        public Task<bool> FileExistsAsync(string fileName)
        {
            try
            {
                var filePath = Path.Combine(_storagePath, fileName);
                return Task.FromResult(File.Exists(filePath));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking file existence: {FileName}", fileName);
                return Task.FromResult(false);
            }
        }

        private string GenerateUniqueFileName(string originalFileName)
        {
            var extension = Path.GetExtension(originalFileName);
            var nameWithoutExtension = Path.GetFileNameWithoutExtension(originalFileName);
            
            // Create a hash of the original filename + timestamp for uniqueness
            var timestamp = DateTime.UtcNow.ToString("yyyyMMddHHmmss");
            var hashInput = $"{originalFileName}_{timestamp}";
            
            using (var sha256 = SHA256.Create())
            {
                var hash = sha256.ComputeHash(Encoding.UTF8.GetBytes(hashInput));
                var hashString = Convert.ToHexString(hash)[..8]; // Take first 8 characters
                return $"{nameWithoutExtension}_{hashString}{extension}";
            }
        }
    }
}
