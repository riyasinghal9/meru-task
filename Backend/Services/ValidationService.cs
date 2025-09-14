using System.Text.RegularExpressions;

namespace FileIngestionSystem.API.Services
{
    public class ValidationService : IValidationService
    {
        private readonly ILogger<ValidationService> _logger;
        private readonly long _maxFileSize = 10 * 1024 * 1024; // 10MB
        private readonly string[] _allowedFileTypes = { "text/csv", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "application/json" };
        private readonly Regex _fileNameRegex = new Regex(@"^[a-zA-Z0-9._-]+$", RegexOptions.Compiled);
        private readonly Regex _schemaNameRegex = new Regex(@"^[a-zA-Z0-9\s_-]+$", RegexOptions.Compiled);
        private readonly Regex _fieldNameRegex = new Regex(@"^[a-zA-Z0-9_-]+$", RegexOptions.Compiled);

        public ValidationService(ILogger<ValidationService> logger)
        {
            _logger = logger;
        }

        public bool IsValidFileName(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
            {
                _logger.LogWarning("File name is null or empty");
                return false;
            }

            if (fileName.Length > 255)
            {
                _logger.LogWarning("File name too long: {FileName}", fileName);
                return false;
            }

            // Check for path traversal attempts
            if (fileName.Contains("..") || fileName.Contains("/") || fileName.Contains("\\"))
            {
                _logger.LogWarning("File name contains invalid characters: {FileName}", fileName);
                return false;
            }

            // Check for valid characters
            if (!_fileNameRegex.IsMatch(Path.GetFileNameWithoutExtension(fileName)))
            {
                _logger.LogWarning("File name contains invalid characters: {FileName}", fileName);
                return false;
            }

            return true;
        }

        public bool IsValidFileSize(long fileSize)
        {
            if (fileSize <= 0)
            {
                _logger.LogWarning("Invalid file size: {FileSize}", fileSize);
                return false;
            }

            if (fileSize > _maxFileSize)
            {
                _logger.LogWarning("File size exceeds maximum allowed size: {FileSize} > {MaxSize}", fileSize, _maxFileSize);
                return false;
            }

            return true;
        }

        public bool IsValidFileType(string contentType)
        {
            if (string.IsNullOrWhiteSpace(contentType))
            {
                _logger.LogWarning("Content type is null or empty");
                return false;
            }

            if (!_allowedFileTypes.Contains(contentType.ToLowerInvariant()))
            {
                _logger.LogWarning("Invalid content type: {ContentType}", contentType);
                return false;
            }

            return true;
        }

        public string SanitizeFileName(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                return string.Empty;

            // Remove path traversal attempts
            fileName = fileName.Replace("..", "").Replace("/", "").Replace("\\", "");
            
            // Remove invalid characters
            var invalidChars = Path.GetInvalidFileNameChars();
            foreach (var invalidChar in invalidChars)
            {
                fileName = fileName.Replace(invalidChar, '_');
            }

            // Limit length
            if (fileName.Length > 255)
            {
                var extension = Path.GetExtension(fileName);
                var nameWithoutExtension = Path.GetFileNameWithoutExtension(fileName);
                fileName = nameWithoutExtension.Substring(0, 255 - extension.Length) + extension;
            }

            return fileName;
        }

        public string SanitizeString(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return string.Empty;

            // Remove HTML tags
            input = Regex.Replace(input, "<.*?>", string.Empty);
            
            // Remove script tags and their content
            input = Regex.Replace(input, @"<script\b[^<]*(?:(?!<\/script>)<[^<]*)*<\/script>", string.Empty, RegexOptions.IgnoreCase);
            
            // Remove potentially dangerous characters
            input = input.Replace("<", "&lt;")
                        .Replace(">", "&gt;")
                        .Replace("\"", "&quot;")
                        .Replace("'", "&#x27;")
                        .Replace("&", "&amp;");

            return input.Trim();
        }

        public bool IsValidSchemaName(string schemaName)
        {
            if (string.IsNullOrWhiteSpace(schemaName))
            {
                _logger.LogWarning("Schema name is null or empty");
                return false;
            }

            if (schemaName.Length > 100)
            {
                _logger.LogWarning("Schema name too long: {SchemaName}", schemaName);
                return false;
            }

            if (!_schemaNameRegex.IsMatch(schemaName))
            {
                _logger.LogWarning("Schema name contains invalid characters: {SchemaName}", schemaName);
                return false;
            }

            return true;
        }

        public bool IsValidFieldName(string fieldName)
        {
            if (string.IsNullOrWhiteSpace(fieldName))
            {
                _logger.LogWarning("Field name is null or empty");
                return false;
            }

            if (fieldName.Length > 100)
            {
                _logger.LogWarning("Field name too long: {FieldName}", fieldName);
                return false;
            }

            if (!_fieldNameRegex.IsMatch(fieldName))
            {
                _logger.LogWarning("Field name contains invalid characters: {FieldName}", fieldName);
                return false;
            }

            return true;
        }
    }
}
