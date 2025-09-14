namespace FileIngestionSystem.API.Services
{
    public interface IValidationService
    {
        bool IsValidFileName(string fileName);
        bool IsValidFileSize(long fileSize);
        bool IsValidFileType(string contentType);
        string SanitizeFileName(string fileName);
        string SanitizeString(string input);
        bool IsValidSchemaName(string schemaName);
        bool IsValidFieldName(string fieldName);
    }
}
