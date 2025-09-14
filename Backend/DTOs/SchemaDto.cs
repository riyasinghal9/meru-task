using FileIngestionSystem.API.Models;

namespace FileIngestionSystem.API.DTOs
{
    public class SchemaDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public List<SchemaFieldDto> Fields { get; set; } = new List<SchemaFieldDto>();
    }

    public class SchemaFieldDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public FieldType Type { get; set; }
        public bool IsRequired { get; set; }
        public string? Description { get; set; }
    }

    public class CreateSchemaDto
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public List<CreateSchemaFieldDto> Fields { get; set; } = new List<CreateSchemaFieldDto>();
    }

    public class CreateSchemaFieldDto
    {
        public string Name { get; set; } = string.Empty;
        public FieldType Type { get; set; }
        public bool IsRequired { get; set; }
        public string? Description { get; set; }
    }

    public class UpdateSchemaDto
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public List<CreateSchemaFieldDto> Fields { get; set; } = new List<CreateSchemaFieldDto>();
    }
}
