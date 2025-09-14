using FileIngestionSystem.Processor.Models;

namespace FileIngestionSystem.Processor.Services
{
    public interface IApiService
    {
        Task<List<FileMetadataDto>> GetPendingFilesAsync();
        Task UpdateFileStatusAsync(int fileId, FileStatusUpdateDto statusUpdate);
        Task<Stream> DownloadFileAsync(string storedFileName);
    }
}
