using System.ComponentModel.DataAnnotations;

namespace FileIngestionSystem.API.Models
{
    public enum FileStatus
    {
        Pending,
        Processing,
        Completed,
        Failed
    }

    public class FileMetadata
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(255)]
        public string OriginalFileName { get; set; } = string.Empty;
        
        [Required]
        [StringLength(500)]
        public string StoredFileName { get; set; } = string.Empty;
        
        [Required]
        [StringLength(50)]
        public string ContentType { get; set; } = string.Empty;
        
        public long FileSize { get; set; }
        
        public FileStatus Status { get; set; } = FileStatus.Pending;
        
        [StringLength(1000)]
        public string? ErrorMessage { get; set; }
        
        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime? ProcessingStartedAt { get; set; }
        
        public DateTime? ProcessingCompletedAt { get; set; }
        
        public int SchemaId { get; set; }
        
        // JSON string containing field mappings
        [StringLength(2000)]
        public string? FieldMappings { get; set; }
        
        // Navigation property
        public virtual Schema Schema { get; set; } = null!;
    }
}
