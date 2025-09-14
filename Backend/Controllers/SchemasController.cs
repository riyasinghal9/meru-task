using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FileIngestionSystem.API.Data;
using FileIngestionSystem.API.DTOs;
using FileIngestionSystem.API.Models;
using FileIngestionSystem.API.Services;

namespace FileIngestionSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SchemasController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IValidationService _validationService;
        private readonly ILogger<SchemasController> _logger;

        public SchemasController(ApplicationDbContext context, IValidationService validationService, ILogger<SchemasController> logger)
        {
            _context = context;
            _validationService = validationService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<SchemaDto>>> GetSchemas()
        {
            try
            {
                var schemas = await _context.Schemas
                    .Include(s => s.Fields)
                    .Select(s => new SchemaDto
                    {
                        Id = s.Id,
                        Name = s.Name,
                        Description = s.Description,
                        CreatedAt = s.CreatedAt,
                        UpdatedAt = s.UpdatedAt,
                        Fields = s.Fields.Select(f => new SchemaFieldDto
                        {
                            Id = f.Id,
                            Name = f.Name,
                            Type = f.Type,
                            IsRequired = f.IsRequired,
                            Description = f.Description
                        }).ToList()
                    })
                    .ToListAsync();

                return Ok(schemas);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving schemas");
                return StatusCode(500, "An error occurred while retrieving schemas");
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<SchemaDto>> GetSchema(int id)
        {
            try
            {
                var schema = await _context.Schemas
                    .Include(s => s.Fields)
                    .FirstOrDefaultAsync(s => s.Id == id);

                if (schema == null)
                {
                    return NotFound();
                }

                var schemaDto = new SchemaDto
                {
                    Id = schema.Id,
                    Name = schema.Name,
                    Description = schema.Description,
                    CreatedAt = schema.CreatedAt,
                    UpdatedAt = schema.UpdatedAt,
                    Fields = schema.Fields.Select(f => new SchemaFieldDto
                    {
                        Id = f.Id,
                        Name = f.Name,
                        Type = f.Type,
                        IsRequired = f.IsRequired,
                        Description = f.Description
                    }).ToList()
                };

                return Ok(schemaDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving schema with ID: {Id}", id);
                return StatusCode(500, "An error occurred while retrieving the schema");
            }
        }

        [HttpPost]
        public async Task<ActionResult<SchemaDto>> CreateSchema(CreateSchemaDto createSchemaDto)
        {
            try
            {
                // Validate schema name
                if (!_validationService.IsValidSchemaName(createSchemaDto.Name))
                {
                    return BadRequest("Invalid schema name");
                }

                // Sanitize schema name and description
                var sanitizedName = _validationService.SanitizeString(createSchemaDto.Name);
                var sanitizedDescription = _validationService.SanitizeString(createSchemaDto.Description ?? string.Empty);

                // Validate schema name uniqueness
                if (await _context.Schemas.AnyAsync(s => s.Name == sanitizedName))
                {
                    return BadRequest("A schema with this name already exists");
                }

                // Validate fields
                foreach (var field in createSchemaDto.Fields)
                {
                    if (!_validationService.IsValidFieldName(field.Name))
                    {
                        return BadRequest($"Invalid field name: {field.Name}");
                    }
                }

                var schema = new Schema
                {
                    Name = sanitizedName,
                    Description = sanitizedDescription,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                _context.Schemas.Add(schema);
                await _context.SaveChangesAsync();

                // Add fields
                foreach (var fieldDto in createSchemaDto.Fields)
                {
                    var field = new SchemaField
                    {
                        Name = fieldDto.Name,
                        Type = fieldDto.Type,
                        IsRequired = fieldDto.IsRequired,
                        Description = fieldDto.Description,
                        SchemaId = schema.Id
                    };
                    _context.SchemaFields.Add(field);
                }

                await _context.SaveChangesAsync();

                // Return the created schema
                var createdSchema = await _context.Schemas
                    .Include(s => s.Fields)
                    .FirstAsync(s => s.Id == schema.Id);

                var schemaDto = new SchemaDto
                {
                    Id = createdSchema.Id,
                    Name = createdSchema.Name,
                    Description = createdSchema.Description,
                    CreatedAt = createdSchema.CreatedAt,
                    UpdatedAt = createdSchema.UpdatedAt,
                    Fields = createdSchema.Fields.Select(f => new SchemaFieldDto
                    {
                        Id = f.Id,
                        Name = f.Name,
                        Type = f.Type,
                        IsRequired = f.IsRequired,
                        Description = f.Description
                    }).ToList()
                };

                return CreatedAtAction(nameof(GetSchema), new { id = schema.Id }, schemaDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating schema");
                return StatusCode(500, "An error occurred while creating the schema");
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateSchema(int id, UpdateSchemaDto updateSchemaDto)
        {
            try
            {
                var schema = await _context.Schemas
                    .Include(s => s.Fields)
                    .FirstOrDefaultAsync(s => s.Id == id);

                if (schema == null)
                {
                    return NotFound();
                }

                // Validate schema name uniqueness (excluding current schema)
                if (await _context.Schemas.AnyAsync(s => s.Name == updateSchemaDto.Name && s.Id != id))
                {
                    return BadRequest("A schema with this name already exists");
                }

                // Update schema properties
                schema.Name = updateSchemaDto.Name;
                schema.Description = updateSchemaDto.Description;
                schema.UpdatedAt = DateTime.UtcNow;

                // Remove existing fields
                _context.SchemaFields.RemoveRange(schema.Fields);

                // Add new fields
                foreach (var fieldDto in updateSchemaDto.Fields)
                {
                    var field = new SchemaField
                    {
                        Name = fieldDto.Name,
                        Type = fieldDto.Type,
                        IsRequired = fieldDto.IsRequired,
                        Description = fieldDto.Description,
                        SchemaId = schema.Id
                    };
                    _context.SchemaFields.Add(field);
                }

                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating schema with ID: {Id}", id);
                return StatusCode(500, "An error occurred while updating the schema");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSchema(int id)
        {
            try
            {
                var schema = await _context.Schemas.FindAsync(id);
                if (schema == null)
                {
                    return NotFound();
                }

                // Check if schema is being used by any files
                var hasFiles = await _context.FileMetadata.AnyAsync(f => f.SchemaId == id);
                if (hasFiles)
                {
                    return BadRequest("Cannot delete schema that is being used by uploaded files");
                }

                _context.Schemas.Remove(schema);
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting schema with ID: {Id}", id);
                return StatusCode(500, "An error occurred while deleting the schema");
            }
        }
    }
}
