using System.Text.Json.Serialization;

namespace FileIngestionSystem.Processor.Models
{
    public class FileMetadataDto
    {
        public int Id { get; set; }
        public string OriginalFileName { get; set; } = string.Empty;
        public string StoredFileName { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
        public long FileSize { get; set; }
        public string Status { get; set; } = string.Empty;
        public string? ErrorMessage { get; set; }
        public DateTime UploadedAt { get; set; }
        public DateTime? ProcessingStartedAt { get; set; }
        public DateTime? ProcessingCompletedAt { get; set; }
        public int SchemaId { get; set; }
        public string SchemaName { get; set; } = string.Empty;
        public string? FieldMappings { get; set; }
    }

    public class FileStatusUpdateDto
    {
        [JsonPropertyName("status")]
        public string Status { get; set; } = string.Empty;
        
        [JsonPropertyName("errorMessage")]
        public string? ErrorMessage { get; set; }
    }
}
