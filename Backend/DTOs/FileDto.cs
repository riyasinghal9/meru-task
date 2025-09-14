using FileIngestionSystem.API.Models;

namespace FileIngestionSystem.API.DTOs
{
    public class FileMetadataDto
    {
        public int Id { get; set; }
        public string OriginalFileName { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
        public long FileSize { get; set; }
        public FileStatus Status { get; set; }
        public string? ErrorMessage { get; set; }
        public DateTime UploadedAt { get; set; }
        public DateTime? ProcessingStartedAt { get; set; }
        public DateTime? ProcessingCompletedAt { get; set; }
        public int SchemaId { get; set; }
        public string SchemaName { get; set; } = string.Empty;
        public Dictionary<string, string>? FieldMappings { get; set; }
    }

    public class FileUploadDto
    {
        public int SchemaId { get; set; }
        public Dictionary<string, string> FieldMappings { get; set; } = new Dictionary<string, string>();
    }

    public class FileStatusUpdateDto
    {
        public FileStatus Status { get; set; }
        public string? ErrorMessage { get; set; }
    }
}
