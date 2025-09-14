using System.ComponentModel.DataAnnotations;

namespace FileIngestionSystem.API.Models
{
    public class Schema
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;
        
        [StringLength(500)]
        public string? Description { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        
        // Navigation property
        public virtual ICollection<SchemaField> Fields { get; set; } = new List<SchemaField>();
        public virtual ICollection<FileMetadata> Files { get; set; } = new List<FileMetadata>();
    }
}
