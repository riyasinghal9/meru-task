using System.ComponentModel.DataAnnotations;

namespace FileIngestionSystem.API.Models
{
    public enum FieldType
    {
        String,
        Number,
        Date
    }

    public class SchemaField
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;
        
        [Required]
        public FieldType Type { get; set; }
        
        public bool IsRequired { get; set; } = false;
        
        [StringLength(500)]
        public string? Description { get; set; }
        
        public int SchemaId { get; set; }
        
        // Navigation property
        public virtual Schema Schema { get; set; } = null!;
    }
}
