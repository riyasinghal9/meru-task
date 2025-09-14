using System.Text.Json;
using Microsoft.Extensions.Logging;
using CsvHelper;
using CsvHelper.Configuration;
using OfficeOpenXml;
using FileIngestionSystem.Processor.Models;

namespace FileIngestionSystem.Processor.Services
{
    public class FileProcessorService : IFileProcessorService
    {
        private readonly IApiService _apiService;
        private readonly ILogger<FileProcessorService> _logger;

        public FileProcessorService(IApiService apiService, ILogger<FileProcessorService> logger)
        {
            _apiService = apiService;
            _logger = logger;
            
            // Set EPPlus license context
            ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;
        }

        public async Task ProcessFileAsync(FileMetadataDto fileMetadata)
        {
            try
            {
                _logger.LogInformation("Starting to process file: {FileName}", fileMetadata.OriginalFileName);

                // Update status to Processing
                await _apiService.UpdateFileStatusAsync(fileMetadata.Id, new FileStatusUpdateDto
                {
                    Status = "Processing"
                });

                // Download the file
                using var fileStream = await _apiService.DownloadFileAsync(fileMetadata.StoredFileName);

                // Parse field mappings
                var fieldMappings = ParseFieldMappings(fileMetadata.FieldMappings);

                // Process based on file type
                var processedData = fileMetadata.ContentType.ToLower() switch
                {
                    "text/csv" => await ProcessCsvFileAsync(fileStream, fieldMappings),
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet" => await ProcessExcelFileAsync(fileStream, fieldMappings),
                    "application/json" => await ProcessJsonFileAsync(fileStream, fieldMappings),
                    _ => throw new NotSupportedException($"File type {fileMetadata.ContentType} is not supported")
                };

                // Here you would typically save the processed data to a database or output file
                // For now, we'll just log the processed data count
                _logger.LogInformation("Successfully processed {RecordCount} records from file: {FileName}", 
                    processedData.Count, fileMetadata.OriginalFileName);

                // Update status to Completed
                await _apiService.UpdateFileStatusAsync(fileMetadata.Id, new FileStatusUpdateDto
                {
                    Status = "Completed"
                });

                _logger.LogInformation("File processing completed successfully: {FileName}", fileMetadata.OriginalFileName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing file: {FileName}", fileMetadata.OriginalFileName);

                // Update status to Failed
                await _apiService.UpdateFileStatusAsync(fileMetadata.Id, new FileStatusUpdateDto
                {
                    Status = "Failed",
                    ErrorMessage = ex.Message
                });
            }
        }

        private Dictionary<string, string> ParseFieldMappings(string? fieldMappingsJson)
        {
            if (string.IsNullOrEmpty(fieldMappingsJson))
            {
                return new Dictionary<string, string>();
            }

            try
            {
                return JsonSerializer.Deserialize<Dictionary<string, string>>(fieldMappingsJson) 
                    ?? new Dictionary<string, string>();
            }
            catch (JsonException ex)
            {
                _logger.LogWarning(ex, "Failed to parse field mappings, using empty mappings");
                return new Dictionary<string, string>();
            }
        }

        private async Task<List<Dictionary<string, object>>> ProcessCsvFileAsync(Stream fileStream, Dictionary<string, string> fieldMappings)
        {
            var records = new List<Dictionary<string, object>>();

            using var reader = new StreamReader(fileStream);
            using var csv = new CsvReader(reader, new CsvConfiguration(System.Globalization.CultureInfo.InvariantCulture)
            {
                HasHeaderRecord = true,
                MissingFieldFound = null
            });

            await csv.ReadAsync();
            csv.ReadHeader();

            while (await csv.ReadAsync())
            {
                var record = new Dictionary<string, object>();
                
                foreach (var mapping in fieldMappings)
                {
                    var csvColumn = mapping.Key;
                    var schemaField = mapping.Value;

                    if (csv.TryGetField(csvColumn, out string? value))
                    {
                        record[schemaField] = value ?? string.Empty;
                    }
                }

                records.Add(record);
            }

            return records;
        }

        private async Task<List<Dictionary<string, object>>> ProcessExcelFileAsync(Stream fileStream, Dictionary<string, string> fieldMappings)
        {
            var records = new List<Dictionary<string, object>>();

            using var package = new ExcelPackage(fileStream);
            var worksheet = package.Workbook.Worksheets[0];

            var rowCount = worksheet.Dimension?.Rows ?? 0;
            var colCount = worksheet.Dimension?.Columns ?? 0;

            if (rowCount <= 1) return records; // No data rows

            // Get header row
            var headers = new Dictionary<int, string>();
            for (int col = 1; col <= colCount; col++)
            {
                var headerValue = worksheet.Cells[1, col].Value?.ToString();
                if (!string.IsNullOrEmpty(headerValue))
                {
                    headers[col] = headerValue;
                }
            }

            // Process data rows
            for (int row = 2; row <= rowCount; row++)
            {
                var record = new Dictionary<string, object>();

                foreach (var mapping in fieldMappings)
                {
                    var excelColumn = mapping.Key;
                    var schemaField = mapping.Value;

                    // Find the column index for this header
                    var columnIndex = headers.FirstOrDefault(h => h.Value.Equals(excelColumn, StringComparison.OrdinalIgnoreCase)).Key;
                    
                    if (columnIndex > 0)
                    {
                        var cellValue = worksheet.Cells[row, columnIndex].Value;
                        record[schemaField] = cellValue?.ToString() ?? string.Empty;
                    }
                }

                records.Add(record);
            }

            return records;
        }

        private async Task<List<Dictionary<string, object>>> ProcessJsonFileAsync(Stream fileStream, Dictionary<string, string> fieldMappings)
        {
            var records = new List<Dictionary<string, object>>();

            using var reader = new StreamReader(fileStream);
            var jsonContent = await reader.ReadToEndAsync();

            var jsonData = JsonSerializer.Deserialize<JsonElement>(jsonContent);

            if (jsonData.ValueKind == JsonValueKind.Array)
            {
                foreach (var item in jsonData.EnumerateArray())
                {
                    var record = new Dictionary<string, object>();

                    foreach (var mapping in fieldMappings)
                    {
                        var jsonProperty = mapping.Key;
                        var schemaField = mapping.Value;

                        if (item.TryGetProperty(jsonProperty, out var property))
                        {
                            record[schemaField] = property.ValueKind switch
                            {
                                JsonValueKind.String => property.GetString() ?? string.Empty,
                                JsonValueKind.Number => property.GetDecimal(),
                                JsonValueKind.True => true,
                                JsonValueKind.False => false,
                                _ => property.ToString()
                            };
                        }
                    }

                    records.Add(record);
                }
            }
            else if (jsonData.ValueKind == JsonValueKind.Object)
            {
                // Single object
                var record = new Dictionary<string, object>();

                foreach (var mapping in fieldMappings)
                {
                    var jsonProperty = mapping.Key;
                    var schemaField = mapping.Value;

                    if (jsonData.TryGetProperty(jsonProperty, out var property))
                    {
                        record[schemaField] = property.ValueKind switch
                        {
                            JsonValueKind.String => property.GetString() ?? string.Empty,
                            JsonValueKind.Number => property.GetDecimal(),
                            JsonValueKind.True => true,
                            JsonValueKind.False => false,
                            _ => property.ToString()
                        };
                    }
                }

                records.Add(record);
            }

            return records;
        }
    }
}
