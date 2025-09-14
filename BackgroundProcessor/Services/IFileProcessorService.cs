using FileIngestionSystem.Processor.Models;

namespace FileIngestionSystem.Processor.Services
{
    public interface IFileProcessorService
    {
        Task ProcessFileAsync(FileMetadataDto fileMetadata);
    }
}
