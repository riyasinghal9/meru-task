using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FileIngestionSystem.API.Data;
using FileIngestionSystem.API.DTOs;
using FileIngestionSystem.API.Models;
using System.Text.Json;

namespace FileIngestionSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BackgroundJobsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<BackgroundJobsController> _logger;

        public BackgroundJobsController(ApplicationDbContext context, ILogger<BackgroundJobsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet("pending")]
        public async Task<ActionResult<IEnumerable<FileMetadataDto>>> GetPendingFiles()
        {
            try
            {
                var pendingFiles = await _context.FileMetadata
                    .Include(f => f.Schema)
                    .Where(f => f.Status == FileStatus.Pending)
                    .Select(f => new FileMetadataDto
                    {
                        Id = f.Id,
                        OriginalFileName = f.OriginalFileName,
                        ContentType = f.ContentType,
                        FileSize = f.FileSize,
                        Status = f.Status,
                        UploadedAt = f.UploadedAt,
                        SchemaId = f.SchemaId,
                        SchemaName = f.Schema.Name,
                        FieldMappings = f.FieldMappings != null 
                            ? JsonSerializer.Deserialize<Dictionary<string, string>>(f.FieldMappings, new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
                            : null
                    })
                    .ToListAsync();

                return Ok(pendingFiles);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving pending files");
                return StatusCode(500, "An error occurred while retrieving pending files");
            }
        }

        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateFileStatus(int id, FileStatusUpdateDto statusUpdate)
        {
            try
            {
                var file = await _context.FileMetadata.FindAsync(id);
                if (file == null)
                {
                    return NotFound();
                }

                file.Status = statusUpdate.Status;
                file.ErrorMessage = statusUpdate.ErrorMessage;

                switch (statusUpdate.Status)
                {
                    case FileStatus.Processing:
                        file.ProcessingStartedAt = DateTime.UtcNow;
                        break;
                    case FileStatus.Completed:
                    case FileStatus.Failed:
                        file.ProcessingCompletedAt = DateTime.UtcNow;
                        break;
                }

                await _context.SaveChangesAsync();

                _logger.LogInformation("File status updated: {FileId} -> {Status}", id, statusUpdate.Status);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating file status for ID: {Id}", id);
                return StatusCode(500, "An error occurred while updating file status");
            }
        }
    }
}
