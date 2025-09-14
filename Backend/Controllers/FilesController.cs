using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FileIngestionSystem.API.Data;
using FileIngestionSystem.API.DTOs;
using FileIngestionSystem.API.Models;
using FileIngestionSystem.API.Interfaces;
using FileIngestionSystem.API.Services;
using System.Text.Json;

namespace FileIngestionSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FilesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IFileStorageService _fileStorageService;
        private readonly IValidationService _validationService;
        private readonly ILogger<FilesController> _logger;

        public FilesController(
            ApplicationDbContext context, 
            IFileStorageService fileStorageService,
            IValidationService validationService,
            ILogger<FilesController> logger)
        {
            _context = context;
            _fileStorageService = fileStorageService;
            _validationService = validationService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<FileMetadataDto>>> GetFiles([FromQuery] FileStatus? status = null)
        {
            try
            {
                var query = _context.FileMetadata
                    .Include(f => f.Schema)
                    .AsQueryable();

                if (status.HasValue)
                {
                    query = query.Where(f => f.Status == status.Value);
                }

                var files = await query
                    .Select(f => new FileMetadataDto
                    {
                        Id = f.Id,
                        OriginalFileName = f.OriginalFileName,
                        ContentType = f.ContentType,
                        FileSize = f.FileSize,
                        Status = f.Status,
                        ErrorMessage = f.ErrorMessage,
                        UploadedAt = f.UploadedAt,
                        ProcessingStartedAt = f.ProcessingStartedAt,
                        ProcessingCompletedAt = f.ProcessingCompletedAt,
                        SchemaId = f.SchemaId,
                        SchemaName = f.Schema.Name,
                        FieldMappings = f.FieldMappings != null 
                            ? JsonSerializer.Deserialize<Dictionary<string, string>>(f.FieldMappings, new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
                            : null
                    })
                    .OrderByDescending(f => f.UploadedAt)
                    .ToListAsync();

                return Ok(files);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving files");
                return StatusCode(500, "An error occurred while retrieving files");
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<FileMetadataDto>> GetFile(int id)
        {
            try
            {
                var file = await _context.FileMetadata
                    .Include(f => f.Schema)
                    .FirstOrDefaultAsync(f => f.Id == id);

                if (file == null)
                {
                    return NotFound();
                }

                var fileDto = new FileMetadataDto
                {
                    Id = file.Id,
                    OriginalFileName = file.OriginalFileName,
                    ContentType = file.ContentType,
                    FileSize = file.FileSize,
                    Status = file.Status,
                    ErrorMessage = file.ErrorMessage,
                    UploadedAt = file.UploadedAt,
                    ProcessingStartedAt = file.ProcessingStartedAt,
                    ProcessingCompletedAt = file.ProcessingCompletedAt,
                    SchemaId = file.SchemaId,
                    SchemaName = file.Schema.Name,
                    FieldMappings = file.FieldMappings != null 
                        ? JsonSerializer.Deserialize<Dictionary<string, string>>(file.FieldMappings, new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
                        : null
                };

                return Ok(fileDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving file with ID: {Id}", id);
                return StatusCode(500, "An error occurred while retrieving the file");
            }
        }

        [HttpPost("upload")]
        public async Task<ActionResult<FileMetadataDto>> UploadFile(
            IFormFile file, 
            [FromForm] int schemaId, 
            [FromForm] string fieldMappings)
        {
            try
            {
                // Validate file
                if (file == null || file.Length == 0)
                {
                    return BadRequest("No file uploaded");
                }

                // Validate file name
                if (!_validationService.IsValidFileName(file.FileName))
                {
                    return BadRequest("Invalid file name");
                }

                // Validate file type
                if (!_validationService.IsValidFileType(file.ContentType))
                {
                    return BadRequest("Only CSV, XLSX, and JSON files are allowed");
                }

                // Validate file size
                if (!_validationService.IsValidFileSize(file.Length))
                {
                    return BadRequest("File size cannot exceed 10MB");
                }

                // Validate schema exists
                var schema = await _context.Schemas.FindAsync(schemaId);
                if (schema == null)
                {
                    return BadRequest("Invalid schema ID");
                }

                // Parse field mappings
                Dictionary<string, string> mappings;
                try
                {
                    mappings = JsonSerializer.Deserialize<Dictionary<string, string>>(fieldMappings) 
                        ?? new Dictionary<string, string>();
                }
                catch (JsonException)
                {
                    return BadRequest("Invalid field mappings format");
                }

                // Save file to storage
                var storedFileName = await _fileStorageService.SaveFileAsync(file);

                // Create file metadata
                var fileMetadata = new FileMetadata
                {
                    OriginalFileName = file.FileName,
                    StoredFileName = storedFileName,
                    ContentType = file.ContentType,
                    FileSize = file.Length,
                    Status = FileStatus.Pending,
                    SchemaId = schemaId,
                    FieldMappings = JsonSerializer.Serialize(mappings),
                    UploadedAt = DateTime.UtcNow
                };

                _context.FileMetadata.Add(fileMetadata);
                await _context.SaveChangesAsync();

                var fileDto = new FileMetadataDto
                {
                    Id = fileMetadata.Id,
                    OriginalFileName = fileMetadata.OriginalFileName,
                    ContentType = fileMetadata.ContentType,
                    FileSize = fileMetadata.FileSize,
                    Status = fileMetadata.Status,
                    UploadedAt = fileMetadata.UploadedAt,
                    SchemaId = fileMetadata.SchemaId,
                    SchemaName = schema.Name,
                    FieldMappings = mappings
                };

                return CreatedAtAction(nameof(GetFile), new { id = fileMetadata.Id }, fileDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading file: {FileName}", file?.FileName);
                return StatusCode(500, "An error occurred while uploading the file");
            }
        }

        [HttpGet("{id}/download")]
        public async Task<IActionResult> DownloadFile(int id)
        {
            try
            {
                var file = await _context.FileMetadata.FindAsync(id);
                if (file == null)
                {
                    return NotFound();
                }

                var fileStream = await _fileStorageService.GetFileAsync(file.StoredFileName);
                return File(fileStream, file.ContentType, file.OriginalFileName);
            }
            catch (FileNotFoundException)
            {
                return NotFound("File not found in storage");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error downloading file with ID: {Id}", id);
                return StatusCode(500, "An error occurred while downloading the file");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteFile(int id)
        {
            try
            {
                var file = await _context.FileMetadata.FindAsync(id);
                if (file == null)
                {
                    return NotFound();
                }

                // Delete file from storage
                await _fileStorageService.DeleteFileAsync(file.StoredFileName);

                // Remove from database
                _context.FileMetadata.Remove(file);
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting file with ID: {Id}", id);
                return StatusCode(500, "An error occurred while deleting the file");
            }
        }
    }
}
